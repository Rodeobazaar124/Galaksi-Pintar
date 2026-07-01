using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SolarSystem.UI;

namespace SolarSystem.Managers
{
    public class ContentNavigationManager : MonoBehaviour
    {
        [Header("Sub Panels")]
        [SerializeField] private PanelFadeEffect[] subPanels;
        [SerializeField] private string[] panelTitles = new string[]
        {
            "Definisi Tata Surya",
            "Anggota Tata Surya",
            "Planet Dalam",
            "Planet Luar",
            "Karakteristik Planet",
            "Fakta Menarik"
        };

        [Header("UI Controls")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button prevButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button narrationButton;

        [Header("Narration Audio Clips")]
        [Tooltip("Narration audio corresponding to each page.")]
        [SerializeField] private AudioClip[] narrationClips;

        private int currentIndex = 0;
        private bool isTransitioning = false;

        private void OnEnable()
        {
            // Reset to first panel when content section is opened
            currentIndex = 0;
            InitializeSubPanels();
        }

        private void Start()
        {
            // Set up button listeners
            if (prevButton != null) prevButton.onClick.AddListener(PreviousPage);
            if (nextButton != null) nextButton.onClick.AddListener(NextPage);
            if (narrationButton != null) narrationButton.onClick.AddListener(PlayCurrentNarration);
        }

        private void InitializeSubPanels()
        {
            for (int i = 0; i < subPanels.Length; i++)
            {
                if (subPanels[i] != null)
                {
                    subPanels[i].SetInstantActive(i == 0);
                }
            }
            UpdateUI();
            PlayCurrentNarration();
        }

        public void NextPage()
        {
            if (isTransitioning) return;
            if (currentIndex < subPanels.Length - 1)
            {
                TransitionToPage(currentIndex + 1);
            }
            else
            {
                // If we are at the last page, we can route the student to the Quiz panel
                if (NavigationManager.Instance != null)
                {
                    NavigationManager.Instance.GoToQuiz();
                }
            }
        }

        public void PreviousPage()
        {
            if (isTransitioning) return;
            if (currentIndex > 0)
            {
                TransitionToPage(currentIndex - 1);
            }
        }

        private void TransitionToPage(int targetIndex)
        {
            isTransitioning = true;

            if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSFX();

            PanelFadeEffect oldPanel = subPanels[currentIndex];
            PanelFadeEffect newPanel = subPanels[targetIndex];

            // Stop current narration
            if (AudioManager.Instance != null) AudioManager.Instance.StopNarration();

            oldPanel.Hide(() =>
            {
                currentIndex = targetIndex;
                UpdateUI();
                newPanel.Show(() =>
                {
                    isTransitioning = false;
                    PlayCurrentNarration();
                });
            });
        }

        private void UpdateUI()
        {
            // Update Title
            if (titleText != null && currentIndex < panelTitles.Length)
            {
                titleText.text = panelTitles[currentIndex];
            }

            // Update Navigation Button States
            if (prevButton != null)
            {
                prevButton.gameObject.SetActive(currentIndex > 0);
            }

            if (nextButton != null)
            {
                // Change button label if it's the last page to hint towards the Quiz
                TMP_Text nextBtnText = nextButton.GetComponentInChildren<TMP_Text>();
                if (nextBtnText != null)
                {
                    nextBtnText.text = (currentIndex == subPanels.Length - 1) ? "Mulai Evaluasi" : "Berikutnya";
                }
            }

            // Enable or disable narration button based on clip availability
            if (narrationButton != null)
            {
                bool hasClip = (narrationClips != null && currentIndex < narrationClips.Length && narrationClips[currentIndex] != null);
                narrationButton.gameObject.SetActive(hasClip);
            }
        }

        public void PlayCurrentNarration()
        {
            if (AudioManager.Instance == null) return;
            if (narrationClips != null && currentIndex < narrationClips.Length && narrationClips[currentIndex] != null)
            {
                AudioManager.Instance.PlayNarration(narrationClips[currentIndex]);
            }
        }
    }
}
