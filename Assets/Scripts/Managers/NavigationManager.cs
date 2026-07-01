using System.Collections.Generic;
using UnityEngine;
using SolarSystem.UI;

namespace SolarSystem.Managers
{
    public class NavigationManager : MonoBehaviour
    {
        public static NavigationManager Instance { get; private set; }

        [Header("Main Panels")]
        [SerializeField] private PanelFadeEffect homePanel;
        [SerializeField] private PanelFadeEffect learningObjectivesPanel;
        [SerializeField] private PanelFadeEffect contentPanel;
        [SerializeField] private PanelFadeEffect quizPanel;
        [SerializeField] private PanelFadeEffect resultPanel;
        [SerializeField] private PanelFadeEffect developerPanel;

        [Header("Settings Overlay")]
        [SerializeField] private PanelFadeEffect settingsOverlay;

        private PanelFadeEffect currentActivePanel;
        private Stack<PanelFadeEffect> navigationHistory = new Stack<PanelFadeEffect>();
        private bool isTransitioning = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            InitializePanels();
        }

        private void InitializePanels()
        {
            // Instantly hide all panels and overlay
            homePanel.SetInstantActive(false);
            learningObjectivesPanel.SetInstantActive(false);
            contentPanel.SetInstantActive(false);
            quizPanel.SetInstantActive(false);
            resultPanel.SetInstantActive(false);
            developerPanel.SetInstantActive(false);
            if (settingsOverlay != null) settingsOverlay.SetInstantActive(false);

            // Show home panel instantly
            currentActivePanel = homePanel;
            homePanel.SetInstantActive(true);
            // navigationHistory.Clear();
        }

        /// <summary>
        /// Transitions from current active panel to the target panel.
        /// </summary>
        public void TransitionTo(PanelFadeEffect targetPanel, bool addToHistory = true)
        {
            if (isTransitioning || targetPanel == currentActivePanel) return;
            isTransitioning = true;

            // Play button click audio as feedback
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayClickSFX();
            }

            PanelFadeEffect oldPanel = currentActivePanel;

            if (addToHistory && oldPanel != null)
            {
                navigationHistory.Push(oldPanel);
            }

            if (oldPanel != null)
            {
                oldPanel.Hide(() =>
                {
                    currentActivePanel = targetPanel;
                    targetPanel.Show(() => isTransitioning = false);
                });
            }
            else
            {
                currentActivePanel = targetPanel;
                targetPanel.Show(() => isTransitioning = false);
            }
        }

        /// <summary>
        /// Navigates back to the previous panel in history.
        /// </summary>
        public void GoBack()
        {
            if (isTransitioning) return;
            if (navigationHistory.Count > 0)
            {
                PanelFadeEffect previousPanel = navigationHistory.Pop();
                TransitionTo(previousPanel, false);
            }
            else
            {
                // If no history, default back to Home
                TransitionTo(homePanel, false);
            }
        }

        // Convenience navigation helpers for buttons
        public void GoToHome() => TransitionTo(homePanel);
        public void GoToLearningObjectives() => TransitionTo(learningObjectivesPanel);
        public void GoToContent() => TransitionTo(contentPanel);
        public void GoToQuiz() => TransitionTo(quizPanel);
        public void GoToResult() => TransitionTo(resultPanel);
        public void GoToDev() => TransitionTo(developerPanel);

        public void OpenSettings()
        {
            if (settingsOverlay != null && !settingsOverlay.gameObject.activeSelf)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSFX();
                settingsOverlay.Show();
            }
        }

        public void CloseSettings()
        {
            if (settingsOverlay != null && settingsOverlay.gameObject.activeSelf)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClickSFX();
                settingsOverlay.Hide();
            }
        }
    }
}
