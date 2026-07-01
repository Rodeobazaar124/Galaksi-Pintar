using UnityEngine;
using DG.Tweening;

namespace SolarSystem.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PanelFadeEffect : MonoBehaviour
    {
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;

        [Header("Animation Settings")]
        [SerializeField] private float defaultDuration = 0.3f;
        [SerializeField] private bool scaleAnimation = true;
        [SerializeField] private float startScale = 0.95f;
        [SerializeField] private Ease showEase = Ease.OutBack;
        [SerializeField] private Ease hideEase = Ease.InQuad;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            rectTransform = GetComponent<RectTransform>();
        }

        /// <summary>
        /// Instantly hides the panel (alpha = 0, interactable/blocksRaycasts = false, GameObject active/inactive).
        /// </summary>
        public void SetInstantActive(bool active)
        {
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            
            canvasGroup.alpha = active ? 1f : 0f;
            canvasGroup.interactable = active;
            canvasGroup.blocksRaycasts = active;
            
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            if (scaleAnimation && rectTransform != null)
            {
                rectTransform.localScale = active ? Vector3.one : Vector3.one * startScale;
            }

            gameObject.SetActive(active);
        }

        /// <summary>
        /// Animates showing the panel using DOTween.
        /// </summary>
        public void Show(System.Action onComplete = null)
        {
            gameObject.SetActive(true);
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;

            // Kill any active tweens on this panel
            canvasGroup.DOKill();
            
            canvasGroup.DOFade(1f, defaultDuration).SetEase(Ease.OutQuad);

            if (scaleAnimation && rectTransform != null)
            {
                rectTransform.DOKill();
                rectTransform.localScale = Vector3.one * startScale;
                rectTransform.DOScale(Vector3.one, defaultDuration)
                    .SetEase(showEase)
                    .OnComplete(() => onComplete?.Invoke());
            }
            else
            {
                DOVirtual.DelayedCall(defaultDuration, () => onComplete?.Invoke());
            }
        }

        /// <summary>
        /// Animates hiding the panel using DOTween.
        /// </summary>
        public void Hide(System.Action onComplete = null)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            canvasGroup.DOKill();
            canvasGroup.DOFade(0f, defaultDuration).SetEase(Ease.InQuad);

            if (scaleAnimation && rectTransform != null)
            {
                rectTransform.DOKill();
                rectTransform.DOScale(Vector3.one * startScale, defaultDuration)
                    .SetEase(hideEase)
                    .OnComplete(() =>
                    {
                        gameObject.SetActive(false);
                        onComplete?.Invoke();
                    });
            }
            else
            {
                DOVirtual.DelayedCall(defaultDuration, () =>
                {
                    gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
            }
        }
    }
}
