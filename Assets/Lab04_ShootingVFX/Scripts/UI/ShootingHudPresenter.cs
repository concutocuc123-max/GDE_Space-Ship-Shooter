using TMPro;
using UnityEngine;

namespace Lab04
{
    public class ShootingHudPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private WeaponHolder _weaponHolder;
        [SerializeField] private LevelManager _levelManager;

        [Header("UI Elements")]
        [SerializeField] private TMP_Text _weaponTxt;
        [SerializeField] private TMP_Text _targetsTxt;
        [SerializeField] private TMP_Text _portalStatusTxt;

        private void OnEnable()
        {
            if (_weaponHolder != null)
            {
                _weaponHolder.onWeaponChanged += OnWeaponChangedEvent;
            }

            if (_levelManager != null)
            {
                _levelManager.onTargetsChanged += OnTargetsChangedEvent;
                _levelManager.onPortalOpened += OnPortalOpenedEvent;
            }
        }

        private void Start()
        {
            if (_weaponHolder != null && _weaponHolder.CurrentWeapon != null)
            {
                OnWeaponChangedEvent(_weaponHolder.CurrentWeapon, 0);
            }

            if (_levelManager != null)
            {
                OnTargetsChangedEvent(_levelManager.DestroyedCount, _levelManager.TotalTargets);
            }

            if (_portalStatusTxt != null)
            {
                _portalStatusTxt.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (_weaponHolder != null)
            {
                _weaponHolder.onWeaponChanged -= OnWeaponChangedEvent;
            }

            if (_levelManager != null)
            {
                _levelManager.onTargetsChanged -= OnTargetsChangedEvent;
                _levelManager.onPortalOpened -= OnPortalOpenedEvent;
            }
        }

        private void OnWeaponChangedEvent(WeaponSO weapon, int index)
        {
            if (_weaponTxt == null || weapon == null) return;
            _weaponTxt.text = $"[{index + 1}] {weapon.WeaponName}";
        }

        private void OnTargetsChangedEvent(int destroyed, int total)
        {
            if (_targetsTxt == null) return;
            _targetsTxt.text = $"Targets: {destroyed} / {total}";
        }

        private void OnPortalOpenedEvent(bool isOpened)
        {
            if (_portalStatusTxt == null) return;
            _portalStatusTxt.gameObject.SetActive(isOpened);
            _portalStatusTxt.text = "PORTAL OPENED!";
        }
    }
}