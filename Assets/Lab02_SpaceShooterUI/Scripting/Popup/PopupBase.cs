using System;
using DG.Tweening;
using UnityEngine;

namespace Lab02
{
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup _BackdropGroup;
        [SerializeField] protected RectTransform _WindowPanel;
        [SerializeField] protected float _OpenDuration = 0.28f;
        [SerializeField] protected float _CloseDuration = 0.2f;

        protected virtual void OnDestroy()
        {
            KillTweens();
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            EnsureReferences();
            KillTweens();

            if (_BackdropGroup != null)
            {
                _BackdropGroup.alpha = 0f;
                _BackdropGroup.interactable = true;
                _BackdropGroup.blocksRaycasts = true;
                _BackdropGroup.DOFade(1f, _OpenDuration)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }

            if (_WindowPanel != null)
            {
                _WindowPanel.localScale = Vector3.one * 0.75f;
                _WindowPanel.DOScale(Vector3.one, _OpenDuration)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }
        }

        public virtual void Hide(Action onHidden = null)
        {
            EnsureReferences();
            KillTweens();

            if (!gameObject.activeSelf)
            {
                onHidden?.Invoke();
                return;
            }

            if (_BackdropGroup != null)
            {
                _BackdropGroup.interactable = false;
                _BackdropGroup.blocksRaycasts = false;
                _BackdropGroup.DOFade(0f, _CloseDuration)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }

            if (_WindowPanel != null)
            {
                _WindowPanel.DOScale(Vector3.one * 0.8f, _CloseDuration)
                    .SetEase(Ease.InBack)
                    .SetUpdate(true)
                    .SetLink(gameObject)
                    .OnComplete(() =>
                    {
                        gameObject.SetActive(false);
                        onHidden?.Invoke();
                    });
            }
            else
            {
                gameObject.SetActive(false);
                onHidden?.Invoke();
            }
        }

        private void EnsureReferences()
        {
            if (_BackdropGroup == null)
            {
                _BackdropGroup = GetComponent<CanvasGroup>();
            }
        }

        private void KillTweens()
        {
            if (_BackdropGroup != null) _BackdropGroup.DOKill();
            if (_WindowPanel != null) _WindowPanel.DOKill();
        }
    }
}