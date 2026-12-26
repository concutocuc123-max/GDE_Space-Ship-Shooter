using DG.Tweening;
using UnityEngine;

namespace Lab04
{
    public class WeaponView : MonoBehaviour
    {
        [SerializeField] private WeaponSO _weaponData;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private ParticleSystem _muzzleFlash;
        [SerializeField] private float _recoilDistance = 0.06f;
        [SerializeField] private float _recoilDuration = 0.08f;

        private Vector3 _initialLocalPosition;
        private Tween _recoilTween;

        public WeaponSO WeaponData => _weaponData;
        public Transform Muzzle => _muzzle;

        private void Awake()
        {
            _initialLocalPosition = transform.localPosition;
        }

        private void OnDestroy()
        {
            _recoilTween?.Kill();
        }

        public void SetSelected(bool isSelected)
        {
            gameObject.SetActive(isSelected);
            if (!isSelected)
            {
                _recoilTween?.Kill();
                transform.localPosition = _initialLocalPosition;
            }
        }

        public void PlayFireFeedback()
        {
            if (_muzzleFlash != null)
            {
                _muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _muzzleFlash.Play(true);
            }

            _recoilTween?.Kill();
            transform.localPosition = _initialLocalPosition - Vector3.forward * _recoilDistance;
            _recoilTween = transform.DOLocalMove(_initialLocalPosition, _recoilDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject);
        }
    }
}