using System;
using Lab02;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab04
{
    public class WeaponHolder : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera _aimCamera;
        [SerializeField] private WeaponView[] _weapons;
        [SerializeField] private LayerMask _aimMask = ~0;
        [SerializeField] private float _maxAimDistance = 120f;

        public event Action<WeaponSO, int> onWeaponChanged;

        private int _currentIndex;
        private float _nextFireTime;
        private bool _isControlEnabled = true;

        public WeaponSO CurrentWeapon =>
            (_weapons != null && _weapons.Length > 0) ? _weapons[_currentIndex].WeaponData : null;

        private void Start()
        {
            if (_aimCamera == null) _aimCamera = Camera.main;
            SelectWeapon(0);
        }

        private void Update()
        {
            if (!_isControlEnabled || _weapons == null || _weapons.Length == 0) return;

            HandleSwitchInput();
            HandleFireInput();
        }

        public void SetControlEnabled(bool isEnabled)
        {
            _isControlEnabled = isEnabled;
        }

        private void HandleSwitchInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame) SelectWeapon(0);
                else if (keyboard.digit2Key.wasPressedThisFrame) SelectWeapon(1);
                else if (keyboard.digit3Key.wasPressedThisFrame) SelectWeapon(2);
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                float scrollY = mouse.scroll.ReadValue().y;
                if (scrollY > 0.1f)
                {
                    SelectWeapon((_currentIndex + 1) % _weapons.Length);
                }
                else if (scrollY < -0.1f)
                {
                    SelectWeapon((_currentIndex - 1 + _weapons.Length) % _weapons.Length);
                }
            }
        }

        public void SelectWeapon(int index)
        {
            if (_weapons == null || index < 0 || index >= _weapons.Length) return;

            _currentIndex = index;
            for (int i = 0; i < _weapons.Length; i++)
            {
                if (_weapons[i] != null)
                {
                    _weapons[i].SetSelected(i == _currentIndex);
                }
            }

            onWeaponChanged?.Invoke(CurrentWeapon, _currentIndex);
        }

        private void HandleFireInput()
        {
            Mouse mouse = Mouse.current;
            WeaponView activeView = _weapons[_currentIndex];
            if (mouse == null || activeView == null || activeView.WeaponData == null) return;

            WeaponSO data = activeView.WeaponData;
            bool isFireRequested = data.IsAutomatic
                ? mouse.leftButton.isPressed
                : mouse.leftButton.wasPressedThisFrame;

            if (!isFireRequested || Time.time < _nextFireTime) return;

            _nextFireTime = Time.time + 1f / Mathf.Max(data.FireRate, 0.1f);
            Fire(activeView, data);
        }

        private void Fire(WeaponView activeView, WeaponSO data)
        {
            if (BulletPool.Instance == null || data.BulletPrefab == null || activeView.Muzzle == null) return;

            Vector3 spawnPos = activeView.Muzzle.position;
            Vector3 targetPoint = GetCrosshairTargetPoint();
            Vector3 shootDir = (targetPoint - spawnPos).normalized;

            BulletProjectile bullet = BulletPool.Instance.Spawn(data.BulletPrefab);
            if (bullet != null)
            {
                bullet.Launch(spawnPos, shootDir, data);
            }

            activeView.PlayFireFeedback();

            if (data.FireClip != null)
            {
                AudioManager.Instance?.PlaySfx(data.FireClip, 0.75f);
            }
        }

        private Vector3 GetCrosshairTargetPoint()
        {
            Ray ray = _aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, _maxAimDistance, _aimMask, QueryTriggerInteraction.Ignore))
            {
                return hit.point;
            }

            return ray.GetPoint(_maxAimDistance);
        }
    }
}