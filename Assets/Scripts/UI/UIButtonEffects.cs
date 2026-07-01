using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace SolarSystem.UI
{
    public class UIButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Hover Settings")]
        [SerializeField] private float hoverScale = 1.05f;
        [SerializeField] private float hoverDuration = 0.15f;
        [SerializeField] private Ease hoverEase = Ease.OutBack;

        [Header("Click Settings")]
        [SerializeField] private float clickScale = 0.95f;
        [SerializeField] private float clickDuration = 0.1f;
        [SerializeField] private Ease clickEase = Ease.OutQuad;

        private Vector3 originalScale;

        private void Awake()
        {
            originalScale = transform.localScale;
        }

        private void OnEnable()
        {
            if (originalScale == Vector3.zero)
                originalScale = transform.localScale;
        }
        private void OnDisable()
        {
            // Reset scale if the button gets disabled mid-tween
            transform.DOKill();
            // transform.localScale = originalScale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(originalScale * hoverScale, hoverDuration).SetEase(hoverEase);

            // Optionally play soft hover sound
            // AudioManager.Instance.PlaySFX(AudioManager.Instance.hoverSFX);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(originalScale, hoverDuration).SetEase(Ease.OutQuad);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(originalScale * clickScale, clickDuration).SetEase(clickEase);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOKill();
            // Bounce back up to hover scale or original scale depending on cursor position
            float target = RectTransformUtility.RectangleContainsScreenPoint(
                GetComponent<RectTransform>(),
                eventData.position,
                eventData.pressEventCamera) ? hoverScale : 1f;

            transform.DOScale(originalScale * target, hoverDuration).SetEase(Ease.OutBack);
        }
    }
}
