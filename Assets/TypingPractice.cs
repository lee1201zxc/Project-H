using UnityEngine;
using TMPro;

public class TypingPractice : MonoBehaviour
{
    public TextMeshProUGUI targetText;      // Sentence to type
    public TextMeshProUGUI userInputText;   // User's current input
    public TextMeshProUGUI feedbackText;    // Feedback (correct/wrong)

    private string[] sentenceList = {
        "The quick brown fox jumps over the lazy dog.",
        "Typing is a useful skill for everyone.",
        "Practice makes perfect.",
        "Stay focused and don't give up.",
        "Unity makes game development fun!"
    };

    private string currentSentence = "";
    private string currentInput = "";

    void Start()
    {
        LoadNextSentence();
    }

    void Update()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b') // Backspace
            {
                if (currentInput.Length > 0)
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            else if (c == '\n' || c == '\r') // Enter
            {
                CheckAnswer();
            }
            else
            {
                currentInput += c;
            }

            userInputText.text = currentInput;
        }
    }

    void CheckAnswer()
    {
        if (currentInput == currentSentence)
        {
            feedbackText.text = "Correct!";
            Invoke("LoadNextSentence", 1f); // Wait 1 second before loading new sentence
        }
        else
        {
            feedbackText.text = "Try again.";
        }
    }

    void LoadNextSentence()
    {
        currentSentence = sentenceList[Random.Range(0, sentenceList.Length)];
        targetText.text = currentSentence;
        currentInput = "";
        userInputText.text = "";
        feedbackText.text = "";
    }
}