using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using SolarSystem.Data;
using SolarSystem.Managers;

namespace SolarSystem.UI
{
    public class PlanetDetailDisplay : MonoBehaviour
    {
        [Header("UI Text References")]
        [SerializeField] private TMP_Text planetNameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text diameterText;
        [SerializeField] private TMP_Text moonsText;
        [SerializeField] private TMP_Text funFactsText;

        [Header("UI Image Reference")]
        [SerializeField] private Image planetImage;

        [Header("UI Playback Controls")]
        [SerializeField] private Button playNarrationButton;

        [Header("Animation Anchors")]
        [SerializeField] private RectTransform detailsContainer;
        [SerializeField] private float animationDuration = 0.4f;

        private PlanetData currentPlanet;


        private void Start()
        {
            if (playNarrationButton != null)
            {
                playNarrationButton.onClick.AddListener(PlayPlanetNarration);
            }
        }

        /// <summary>
        /// Populates UI fields with the selected planet's data and performs entry animations.
        /// </summary>
        public void DisplayPlanet(PlanetData planet)
        {
            if (planet == null) return;
            currentPlanet = planet;

            // Stop any existing narration
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopNarration();
            }

            // Populate text elements
            if (planetNameText != null) planetNameText.text = planet.planetName;
            if (descriptionText != null) descriptionText.text = planet.description;
            if (distanceText != null) distanceText.text = $"{planet.distanceFromSun}";
            if (diameterText != null) diameterText.text = $"{planet.diameter}";
            if (moonsText != null) moonsText.text = $"{planet.moonsCount} Satelit";

            // Format fun facts as bullet points
            if (funFactsText != null)
            {
                string formattedFacts = "";
                foreach (string fact in planet.funFacts)
                {
                    formattedFacts += $"• {fact}\n\n";
                }
                funFactsText.text = formattedFacts.TrimEnd();
            }

            // Set sprite
            // if (planetImage != null)
            // {
                planetImage.sprite = planet.planetSprite;
                planetImage.gameObject.SetActive(planet.planetSprite != null);
            // }

            // Enable or disable narration button based on clip availability
            if (playNarrationButton != null)
            {
                playNarrationButton.gameObject.SetActive(planet.narrationClip != null);
            }

            // Trigger animations
            AnimateArrival();
        }

        private void AnimateArrival()
        {
            // Bounce/Spin in the planet image
            // if (  != null)
            // {
                planetImage.transform.DOKill();
                planetImage.transform.localScale = Vector3.zero;
                planetImage.transform.localRotation = Quaternion.Euler(0, 0, -45f);

                planetImage.transform.DOScale(Vector3.one, animationDuration)
                    .SetEase(Ease.OutBack);
                planetImage.transform.DOLocalRotate(Vector3.zero, animationDuration)
                    .SetEase(Ease.OutQuad);
            // }

            // Punch scale effect on details panel for tactile response
            if (detailsContainer != null)
            {
                detailsContainer.DOKill();
                detailsContainer.localScale = Vector3.one;
                detailsContainer.DOPunchScale(new Vector3(0.02f, 0.02f, 0f), animationDuration, 5, 0.5f);
            }
        }

        public void PlayPlanetNarration()
        {
            if (currentPlanet != null && currentPlanet.narrationClip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayNarration(currentPlanet.narrationClip);
            }
        }
    }
}
