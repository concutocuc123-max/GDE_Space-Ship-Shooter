using System;
using System.Collections;
using Lab02;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lab03
{
    [RequireComponent(typeof(PlayerMover), typeof(PlayerStats))]
    public class TeleportBeam : MonoBehaviour
    {
        [Header("Raycast & Energy")]
        [SerializeField] private Transform _beamOrigin;
        [SerializeField] private float _maxDistance = 18f;
        [SerializeField] private float _energyCost = 20f;
        [SerializeField] private float _landingHalfHeight = 0.9f;
        [SerializeField] private bool _isIgnoringCurrentCloud = true;
        [SerializeField] private LayerMask _cloudMask;

        [Header("Beam Visual & Audio")]
        [SerializeField] private LineRenderer _beamLine;
        [SerializeField] private float _beamDisplayTime = 0.18f;
        [SerializeField] private AudioClip _teleportClip;
        [SerializeField] private AudioClip _noEnergyClip;

        private PlayerMover _playerMover;
        private PlayerStats _playerStats;
        private Camera _mainCamera;
        private Coroutine _beamRoutine;

        private void Awake()
        {
            _playerMover = GetComponent<PlayerMover>();
            _playerStats = GetComponent<PlayerStats>();
            _mainCamera = Camera.main;

            if (_beamLine != null)
            {
                _beamLine.positionCount = 2;
                _beamLine.enabled = false;
            }
        }

        private void Update()
        {
            if (CloudGameManager.Instance != null && (!CloudGameManager.Instance.IsPlaying || CloudGameManager.Instance.IsPaused))
                return;

            if (_playerStats != null && _playerStats.IsDead) return;

            if (TryGetTeleportInput(out bool isMouseAim))
            {
                TryFireTeleportBeam(isMouseAim);
            }
        }

        private bool TryGetTeleportInput(out bool isMouseAim)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                isMouseAim = false;
                return true;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    isMouseAim = false;
                    return false;
                }

                isMouseAim = true;
                return true;
            }

            isMouseAim = false;
            return false;
        }

        private void TryFireTeleportBeam(bool isMouseAim)
        {
            if (_playerMover == null || _playerStats == null) return;

            if (!_playerStats.HasEnoughEnergy(_energyCost))
            {
                if (_noEnergyClip != null) AudioManager.Instance?.PlaySfx(_noEnergyClip, 0.7f);
                return;
            }

            Vector3 origin = _beamOrigin != null ? _beamOrigin.position : transform.position + Vector3.up * 0.8f;
            origin.z = transform.position.z;

            Vector3 direction = GetAimDirection(origin, isMouseAim);
            Debug.DrawRay(origin, direction * _maxDistance, Color.cyan, _beamDisplayTime);

            Vector3 endPoint = origin + direction * _maxDistance;
            CloudPlatform currentCloud = _isIgnoringCurrentCloud ? GetCurrentCloud() : null;

            RaycastHit[] hits = Physics.RaycastAll(origin, direction, _maxDistance, _cloudMask, QueryTriggerInteraction.Ignore);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                CloudPlatform cloud = hit.collider.GetComponentInParent<CloudPlatform>();
                if (cloud == null) continue;
                if (currentCloud != null && cloud == currentCloud) continue;

                endPoint = hit.point;
                if (_playerStats.TryConsumeEnergy(_energyCost))
                {
                    Vector3 landingPos = cloud.GetTeleportLandingPosition(hit.point, _landingHalfHeight);
                    _playerMover.TeleportTo(landingPos);

                    if (_teleportClip != null)
                    {
                        AudioManager.Instance?.PlaySfx(_teleportClip, 0.9f);
                    }
                }
                break;
            }

            ShowBeam(origin, endPoint);
        }

        private CloudPlatform GetCurrentCloud()
        {
            Vector3 probeOrigin = transform.position + Vector3.up * 0.25f;
            if (Physics.Raycast(probeOrigin, Vector3.down, out RaycastHit groundHit, 0.8f, _cloudMask, QueryTriggerInteraction.Ignore))
            {
                return groundHit.collider.GetComponentInParent<CloudPlatform>();
            }
            return null;
        }

        private Vector3 GetAimDirection(Vector3 origin, bool isMouseAim)
        {
            if (isMouseAim)
            {
                if (_mainCamera == null) _mainCamera = Camera.main;

                Mouse mouse = Mouse.current;
                if (_mainCamera != null && mouse != null)
                {
                    Ray mouseRay = _mainCamera.ScreenPointToRay(mouse.position.ReadValue());
                    Plane playPlane = new Plane(Vector3.forward, new Vector3(0f, 0f, transform.position.z));

                    if (playPlane.Raycast(mouseRay, out float enterDistance))
                    {
                        Vector3 aimPoint = mouseRay.GetPoint(enterDistance);
                        Vector3 delta = aimPoint - origin;
                        delta.z = 0f;
                        if (delta.sqrMagnitude > 0.01f)
                        {
                            return delta.normalized;
                        }
                    }
                }
            }

            int facing = _playerMover != null ? _playerMover.FacingDirection : 1;
            return Vector3.right * facing;
        }

        private void ShowBeam(Vector3 startPos, Vector3 endPos)
        {
            if (_beamLine == null) return;

            if (_beamRoutine != null) StopCoroutine(_beamRoutine);
            _beamRoutine = StartCoroutine(BeamDisplayCoroutine(startPos, endPos));
        }

        private IEnumerator BeamDisplayCoroutine(Vector3 startPos, Vector3 endPos)
        {
            _beamLine.enabled = true;
            _beamLine.SetPosition(0, startPos);
            _beamLine.SetPosition(1, endPos);

            yield return new WaitForSeconds(_beamDisplayTime);

            _beamLine.enabled = false;
        }
    }
}