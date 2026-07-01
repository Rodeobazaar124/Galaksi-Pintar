using UnityEngine;
using UnityEngine.UI;
using SolarSystem.Data;

namespace SolarSystem.UI
{
    public class PlanetSelectionUI : MonoBehaviour
    {
        [Header("Data References")]
        [SerializeField] private PlanetData[] planets;

        [Header("UI References")]
        [SerializeField] private Button[] planetButtons;
        [SerializeField] private PlanetDetailDisplay detailDisplay;

        private void Start()
        {
            ValidateAndSetupButtons();
        }

        private void OnEnable()
        {
            // By default, select and show the first planet (Mercury) when the panel is opened
            if (planets != null && planets.Length > 0 && detailDisplay != null)
            {
                SelectPlanet(0);
            }
        }

        private void ValidateAndSetupButtons()
        {
            if (planets.Length != planetButtons.Length)
            {
                Debug.LogWarning("PlanetSelectionUI: Jumlah PlanetData dan Buttons tidak sama! Pastikan keduanya berjumlah 8.");
            }

            int count = Mathf.Min(planets.Length, planetButtons.Length);
            for (int i = 0; i < count; i++)
            {
                int index = i; // Closure capture variable
                if (planetButtons[i] != null)
                {
                    planetButtons[i].onClick.AddListener(() => SelectPlanet(index));
                }
            }
        }

        private void SelectPlanet(int index)
        {
            if (index >= 0 && index < planets.Length && planets[index] != null)
            {
                if (detailDisplay != null)
                {
                    detailDisplay.DisplayPlanet(planets[index]);
                }

                // Add button click sound feedback
                if (Managers.AudioManager.Instance != null)
                {
                    Managers.AudioManager.Instance.PlayClickSFX();
                }
            }
        }
    }
}
