using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using SolarSystem.Data;
using SolarSystem.Managers;

namespace SolarSystem.Quiz
{
    public class QuizManager : MonoBehaviour
    {
        public static QuizManager Instance { get; private set; }

        [Header("Question Database")]
        [SerializeField] private List<QuestionData> allQuestions;
        [SerializeField] private int questionsToPlay = 10;

        [Header("UI Text References")]
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text scoreText;

        [Header("UI Progress References")]
        [SerializeField] private Slider progressBar;

        [Header("UI Question Illustration")]
        [SerializeField] private Image questionImage;

        [Header("UI Options Buttons (Text-based)")]
        [SerializeField] private Button[] optionButtons;
        private TMP_Text[] optionButtonTexts;
        private Image[] optionButtonImages;

        [Header("Feedback Overlay")]
        [SerializeField] private GameObject feedbackOverlay;
        [SerializeField] private TMP_Text feedbackStatusText; // "BENAR!" or "KURANG TEPAT!"
        [SerializeField] private Image feedbackIcon;
        [SerializeField] private Sprite correctSprite;
        [SerializeField] private Sprite wrongSprite;
        [SerializeField] private float feedbackDuration = 1.5f;

        [Header("Button Colors for Feedback")]
        [SerializeField] private Color defaultBtnColor = Color.white;
        [SerializeField] private Color correctBtnColor = new Color(0.18f, 0.77f, 0.31f); // Green
        [SerializeField] private Color wrongBtnColor = new Color(0.92f, 0.25f, 0.25f);   // Red

        private List<QuestionData> activeQuestionDeck = new List<QuestionData>();
        private int currentQuestionIndex = 0;
        private int correctAnswersCount = 0;
        private bool canAnswer = false;

        public int FinalScorePercentage { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            CacheButtonComponents();
        }

        private void OnEnable()
        {
            StartQuiz();
        }

        private void CacheButtonComponents()
        {
            optionButtonTexts = new TMP_Text[optionButtons.Length];
            optionButtonImages = new Image[optionButtons.Length];

            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i] != null)
                {
                    optionButtonTexts[i] = optionButtons[i].GetComponentInChildren<TMP_Text>();
                    optionButtonImages[i] = optionButtons[i].GetComponent<Image>();
                    
                    int index = i; // Closure capture variable
                    optionButtons[i].onClick.AddListener(() => OnOptionSelected(index));
                }
            }
        }

        public void StartQuiz()
        {
            correctAnswersCount = 0;
            currentQuestionIndex = 0;
            FinalScorePercentage = 0;
            
            if (feedbackOverlay != null) feedbackOverlay.SetActive(false);

            // Select and shuffle questions
            PrepareQuestionDeck();

            if (activeQuestionDeck.Count > 0)
            {
                DisplayQuestion(0);
            }
            else
            {
                Debug.LogError("QuizManager: Tidak ada soal yang dimuat! Pastikan QuestionData ditambahkan di Inspector.");
            }
        }

        private void PrepareQuestionDeck()
        {
            activeQuestionDeck.Clear();
            if (allQuestions == null || allQuestions.Count == 0) return;

            // Create a temporary copy and shuffle it
            List<QuestionData> tempDeck = new List<QuestionData>(allQuestions);
            for (int i = tempDeck.Count - 1; i > 0; i--)
            {
                int r = Random.Range(0, i + 1);
                QuestionData tmp = tempDeck[i];
                tempDeck[i] = tempDeck[r];
                tempDeck[r] = tmp;
            }

            // Draw up to questionsToPlay
            int limit = Mathf.Min(tempDeck.Count, questionsToPlay);
            for (int i = 0; i < limit; i++)
            {
                activeQuestionDeck.Add(tempDeck[i]);
            }
        }

        private void DisplayQuestion(int index)
        {
            if (index < 0 || index >= activeQuestionDeck.Count) return;
            currentQuestionIndex = index;
            canAnswer = true;

            QuestionData question = activeQuestionDeck[index];

            // Reset button appearances
            foreach (var img in optionButtonImages)
            {
                if (img != null)
                {
                    img.color = defaultBtnColor;
                    img.transform.DOKill();
                    img.transform.localScale = Vector3.one;
                }
            }

            // Update Header & Progress UI
            if (progressText != null)
            {
                progressText.text = $"Soal {index + 1} dari {activeQuestionDeck.Count}";
            }

            if (progressBar != null)
            {
                progressBar.value = (float)index / activeQuestionDeck.Count;
            }

            if (scoreText != null)
            {
                scoreText.text = $"Skor: {CalculateCurrentScore()}";
            }

            // Update Question Title
            if (questionText != null)
            {
                questionText.text = question.questionText;
                
                // Polish text slide/fade entry animation
                questionText.transform.DOKill();
                questionText.transform.localPosition = new Vector3(-100f, questionText.transform.localPosition.y, 0);
                questionText.transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutQuad);
            }

            // Update Question Image
            if (questionImage != null)
            {
                if (question.questionSprite != null)
                {
                    questionImage.gameObject.SetActive(true);
                    questionImage.sprite = question.questionSprite;
                    
                    // Bounce entry animation
                    questionImage.transform.localScale = Vector3.zero;
                    questionImage.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack);
                }
                else
                {
                    questionImage.gameObject.SetActive(false);
                }
            }

            // Setup Options
            for (int i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i] == null) continue;

                // Handle Image Option vs. Text Option
                if (question.isImageSelection)
                {
                    // Image options selection mode
                    if (i < question.optionSprites.Length && question.optionSprites[i] != null)
                    {
                        optionButtons[i].gameObject.SetActive(true);
                        if (optionButtonTexts[i] != null) optionButtonTexts[i].text = ""; // Clear text
                        
                        // Set button sprite if desired, or assume we overlay it. 
                        // To keep it simple, we replace the button image sprite or assign the sprite directly.
                        // if (optionButtonImages[i] != null)
                        // {
                            optionButtonImages[i].sprite = question.optionSprites[i];
                        // }
                    }
                    else
                    {
                        optionButtons[i].gameObject.SetActive(false);
                    }
                }
                else
                {
                    // Text options selection mode
                    if (i < question.options.Length)
                    {
                        optionButtons[i].gameObject.SetActive(true);
                        
                        // Restore default blank UI sprite background for text buttons
                        if (optionButtonImages[i] != null)
                        {
                            optionButtonImages[i].sprite = null; // Standard default button sprite
                        }

                        if (optionButtonTexts[i] != null)
                        {
                            optionButtonTexts[i].text = question.options[i];
                        }
                    }
                    else
                    {
                        optionButtons[i].gameObject.SetActive(false);
                    }
                }

                // Add entry scale pop animation for buttons
                optionButtons[i].transform.localScale = Vector3.zero;
                optionButtons[i].transform.DOScale(Vector3.one, 0.3f).SetDelay(0.1f * i).SetEase(Ease.OutBack);
            }
        }

        private void OnOptionSelected(int optionIndex)
        {
            if (!canAnswer) return;
            canAnswer = false;

            QuestionData currentQuestion = activeQuestionDeck[currentQuestionIndex];
            bool isCorrect = (optionIndex == currentQuestion.correctOptionIndex);

            // Stop current narration/audio
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopNarration();
            }

            // Correct/Wrong visual feedback on buttons
            if (isCorrect)
            {
                correctAnswersCount++;
                if (optionButtonImages[optionIndex] != null)
                {
                    optionButtonImages[optionIndex].color = correctBtnColor;
                }
                if (AudioManager.Instance != null) AudioManager.Instance.PlayCorrectSFX();
            }
            else
            {
                // Highlight incorrect choice in red
                if (optionButtonImages[optionIndex] != null)
                {
                    optionButtonImages[optionIndex].color = wrongBtnColor;
                }
                // Show correct choice in green
                if (optionButtonImages[currentQuestion.correctOptionIndex] != null)
                {
                    optionButtonImages[currentQuestion.correctOptionIndex].color = correctBtnColor;
                }
                if (AudioManager.Instance != null) AudioManager.Instance.PlayWrongSFX();
            }

            // Shake wrong button, punch correct button
            Transform chosenBtn = optionButtons[optionIndex].transform;
            if (isCorrect)
            {
                chosenBtn.DOPunchScale(new Vector3(0.1f, 0.1f, 0f), 0.3f, 10, 1f);
            }
            else
            {
                chosenBtn.DOShakePosition(0.4f, new Vector3(10f, 0f, 0f), 10, 90, false, true);
            }

            // Show feedback overlay after brief button animation delay
            StartCoroutine(ShowFeedbackOverlayRoutine(isCorrect));
        }

        private IEnumerator ShowFeedbackOverlayRoutine(bool isCorrect)
        {
            yield return new WaitForSeconds(0.4f);

            if (feedbackOverlay != null)
            {
                feedbackOverlay.SetActive(true);
                
                // Animate overlay scale/fade
                feedbackOverlay.transform.localScale = Vector3.zero;
                feedbackOverlay.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack);

                if (feedbackStatusText != null)
                {
                    feedbackStatusText.text = isCorrect ? "BENAR!" : "KURANG TEPAT!";
                    feedbackStatusText.color = isCorrect ? correctBtnColor : wrongBtnColor;
                }

                if (feedbackIcon != null)
                {
                    feedbackIcon.sprite = isCorrect ? correctSprite : wrongSprite;
                    feedbackIcon.transform.localScale = Vector3.zero;
                    feedbackIcon.transform.DOScale(Vector3.one, 0.3f).SetDelay(0.1f).SetEase(Ease.OutBack);
                }
            }

            yield return new WaitForSeconds(feedbackDuration);

            // Hide overlay
            if (feedbackOverlay != null)
            {
                feedbackOverlay.transform.DOScale(Vector3.zero, 0.2f).OnComplete(() =>
                {
                    feedbackOverlay.SetActive(false);
                    ProceedToNextQuestion();
                });
            }
            else
            {
                ProceedToNextQuestion();
            }
        }

        private void ProceedToNextQuestion()
        {
            if (currentQuestionIndex < activeQuestionDeck.Count - 1)
            {
                DisplayQuestion(currentQuestionIndex + 1);
            }
            else
            {
                FinishQuiz();
            }
        }

        private void FinishQuiz()
        {
            // Calculate final percentage score
            FinalScorePercentage = Mathf.RoundToInt(((float)correctAnswersCount / activeQuestionDeck.Count) * 100f);

            // Update Progress Bar to full
            if (progressBar != null)
            {
                progressBar.value = 1f;
            }

            // Navigate to Result Panel
            if (NavigationManager.Instance != null)
            {
                NavigationManager.Instance.GoToResult();
            }
        }

        private int CalculateCurrentScore()
        {
            if (activeQuestionDeck.Count == 0) return 0;
            return Mathf.RoundToInt(((float)correctAnswersCount / activeQuestionDeck.Count) * 100f);
        }
    }
}
