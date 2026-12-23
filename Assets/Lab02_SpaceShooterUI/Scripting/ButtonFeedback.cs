using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lab02
{
    public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private float _pressedScale = 0.92f;
        [SerializeField] private float _animDuration = 0.1f;
        [SerializeField] private bool _isPlayingClickSfx = true;

        private Button _button;
        private Vector3 _defaultScale;
        private bool _isPressed;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _defaultScale = transform.localScale;
        }

        private void OnDisable()
        {
            _isPressed = false;
            transform.DOKill();
            transform.localScale = _defaultScale;
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!CanInteract()) return;

            _isPressed = true;
            transform.DOKill();
            transform.DOScale(_defaultScale * _pressedScale, _animDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isPressed) return;
            _isPressed = false;

            transform.DOKill();
            transform.DOScale(_defaultScale, _animDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isPlayingClickSfx || !CanInteract()) return;

            AudioManager.Instance?.PlayButtonClick();
        }

        private bool CanInteract()
        {
            return _button == null || _button.interactable;
        }
    }
}