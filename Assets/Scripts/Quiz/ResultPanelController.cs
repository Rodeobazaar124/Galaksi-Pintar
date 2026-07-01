using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using SolarSystem.Managers;

namespace SolarSystem.Quiz
{
    public class ResultPanelController : MonoBehaviour
    {
        [Header("UI Text References")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text categoryText;
        [SerializeField] private TMP_Text feedbackDescText;

        [Header("UI Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button homeButton;

        [Header("Polishing Elements")]
        [SerializeField] private RectTransform scoreCircle;
        [SerializeField] private Color colorSangatBaik = new Color(0.18f, 0.77f, 0.31f); // Green
        [SerializeField] private Color colorBaik = new Color(0.11f, 0.64f, 0.85f);       // Blue
        [SerializeField] private Color colorCukup = new Color(0.95f, 0.61f, 0.07f);      // Orange
        [SerializeField] private Color colorKurang = new Color(0.92f, 0.25f, 0.25f);     // Red

        private void Start()
        {
            if (retryButton != null) retryButton.onClick.AddListener(OnRetryClicked);
            if (homeButton != null) homeButton.onClick.AddListener(OnHomeClicked);
        }

        private void OnEnable()
        {
            DisplayResults();
        }

        private void DisplayResults()
        {
            if (QuizManager.Instance == null) return;

            int score = QuizManager.Instance.FinalScorePercentage;

            // Animate Score Count Up
            AnimateScore(score);

            // Determine Grade Category
            string category;
            string feedbackDesc;
            Color categoryColor;

            if (score >= 90)
            {
                category = "Sangat Baik";
                feedbackDesc = "Hebat! Kamu memahami materi Tata Surya dengan sangat luar biasa!";
                categoryColor = colorSangatBaik;
            }
            else if (score >= 80)
            {
                category = "Baik";
                feedbackDesc = "Bagus sekali! Kamu sudah memahami sebagian besar materi Tata Surya!";
                categoryColor = colorBaik;
            }
            else if (score >= 70)
            {
                category = "Cukup";
                feedbackDesc = "Cukup bagus! Ulangi belajar lagi untuk menyempurnakan nilaimu!";
                categoryColor = colorCukup;
            }
            else
            {
                category = "Perlu Belajar Lagi";
                feedbackDesc = "Jangan berkecil hati! Ayo baca lagi materi Tata Surya dan coba lagi!";
                categoryColor = colorKurang;
            }

            if (categoryText != null)
            {
                categoryText.text = category;
                categoryText.color = categoryColor;
                
                // Add scale pop to category text
                categoryText.transform.DOKill();
                categoryText.transform.localScale = Vector3.zero;
                categoryText.transform.DOScale(Vector3.one, 0.5f).SetDelay(0.4f).SetEase(Ease.OutBack);
            }

            if (feedbackDescText != null)
            {
                feedbackDescText.text = feedbackDesc;
            }

            // Punch effect on score circle
            if (scoreCircle != null)
            {
                scoreCircle.DOKill();
                scoreCircle.localScale = Vector3.zero;
                scoreCircle.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
            }
        }

        private void AnimateScore(int targetScore)
        {
            if (scoreText == null) return;

            int currentScore = 0;
            scoreText.text = "0";

            // DOTween custom animation to interpolate integers
            DOTween.To(() => currentScore, x => currentScore = x, targetScore, 1f)
                .SetEase(Ease.OutQuad)
                .OnUpdate(() =>
                {
                    scoreText.text = currentScore.ToString();
                });
        }

        private void OnRetryClicked()
        {
            if (NavigationManager.Instance != null)
            {
                // Go to quiz panel (which will automatically trigger OnEnable -> StartQuiz)
                NavigationManager.Instance.GoToQuiz();
            }
        }

        private void OnHomeClicked()
        {
            if (NavigationManager.Instance != null)
            {
                NavigationManager.Instance.GoToHome();
            }
        }
    }
}
