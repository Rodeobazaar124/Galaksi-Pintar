using UnityEngine;

namespace SolarSystem.Data
{
    [CreateAssetMenu(fileName = "NewQuestionData", menuName = "Solar System/Question Data", order = 2)]
    public class QuestionData : ScriptableObject
    {
        [Header("Question Content")]
        [TextArea(2, 5)]
        public string questionText;
        
        [Tooltip("Optional illustration for the question.")]
        public Sprite questionSprite;

        [Header("Answers")]
        [Tooltip("Text options. Leave empty if using Image Selection.")]
        public string[] options;

        [Tooltip("Image options. Leave empty if using standard Multiple Choice text options.")]
        public Sprite[] optionSprites;

        [Tooltip("0-based index of the correct option.")]
        public int correctOptionIndex;

        [Tooltip("Set to true if options are images instead of text.")]
        public bool isImageSelection;
    }
}
