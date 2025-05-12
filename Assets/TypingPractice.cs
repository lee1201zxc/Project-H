using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class TypingPractice : MonoBehaviour
{
    public TextMeshProUGUI targetText;      // Sentence to type
    public TextMeshProUGUI userInputText;   // User's current input
    public TextMeshProUGUI feedbackText;    // Feedback (correct/wrong)

    private string currentSentence = "";
    private string currentInput = "";

    private int hackSuccessCount = 0;
    private const int hackSuccessTarget = 5;

    public AudioClip keySound;
    public AudioClip alertSound;
    public AudioClip successSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        feedbackText.gameObject.SetActive(false);
        LoadNextSentence();
    }

    void Update()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b')
            {
                if (currentInput.Length > 0)
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            else if (c == '\n' || c == '\r')
            {
                CheckAnswer();
            }
            else
            {
                currentInput += c;
                userInputText.text = currentInput;

                if (audioSource != null && keySound != null)
                    audioSource.PlayOneShot(keySound);
            }

            userInputText.text = currentInput;
        }
    }

    void CheckAnswer()
    {
        bool isSuccess = (currentInput == currentSentence);

        if (isSuccess)
        {
            hackSuccessCount++;
            if (audioSource != null && successSound != null)
                audioSource.PlayOneShot(successSound);
        }
        else
        {
            if (hackSuccessCount > 0)
                hackSuccessCount--;

            if (audioSource != null && alertSound != null)
                audioSource.PlayOneShot(alertSound);
        }

        string resultText = isSuccess
            ? (hackSuccessCount >= hackSuccessTarget ? "Hacking Success!" : $"Success! ({hackSuccessCount}/{hackSuccessTarget})")
            : $"Error! ({hackSuccessCount}/{hackSuccessTarget})";

        Color resultColor = isSuccess ? Color.green : Color.red;
        int blinkCount = isSuccess ? 4 : 16;

        StartCoroutine(ShowFeedback(resultText, resultColor, isSuccess && hackSuccessCount >= hackSuccessTarget, blinkCount));
    }

    IEnumerator ShowFeedback(string message, Color color, bool isFinal, int blinkCount)
    {
        // UI ¼û±è
        targetText.gameObject.SetActive(false);
        userInputText.gameObject.SetActive(false);

        feedbackText.text = message;
        feedbackText.color = color;
        feedbackText.gameObject.SetActive(true);

        for (int i = 0; i < blinkCount; i++)
        {
            feedbackText.enabled = !feedbackText.enabled;
            yield return new WaitForSeconds(0.25f);
        }

        // ±ôºýÀÓ Á¾·á ÈÄ »óÅÂ ÃÊ±âÈ­
        feedbackText.enabled = true;
        feedbackText.gameObject.SetActive(false);

        // UI ´Ù½Ã Ç¥½Ã
        targetText.gameObject.SetActive(true);
        userInputText.gameObject.SetActive(true);

        if (!isFinal)
            LoadNextSentence();
        else
            SceneManager.LoadScene("Victory"); 
    }

    void LoadNextSentence()
    {
        currentSentence = GenerateRandomSentence();
        targetText.text = currentSentence;
        currentInput = "";
        userInputText.text = "";
    }

    string GenerateRandomSentence()
    {
        const string chars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789.,!?;:-()[]{}";
        int length = Random.Range(20, 30);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < length; i++)
        {
            sb.Append(chars[Random.Range(0, chars.Length)]);
        }
        return sb.ToString();
    }
}
