using UnityEngine;
using TMPro;
using System.Collections;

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

        StartCoroutine(ShowFeedback(resultText, resultColor, isSuccess && hackSuccessCount >= hackSuccessTarget));
    }

    IEnumerator ShowFeedback(string message, Color color, bool isFinal)
    {
        // UI 숨김
        targetText.gameObject.SetActive(false);
        userInputText.gameObject.SetActive(false);

        feedbackText.text = message;
        feedbackText.color = color;
        feedbackText.gameObject.SetActive(true);

        
        for (int i = 0; i < 16; i++) //4초간 알림
        {
            feedbackText.enabled = !feedbackText.enabled;
            yield return new WaitForSeconds(0.25f);
        }

        // 깜빡임 종료 후 상태 초기화
        feedbackText.enabled = true;
        feedbackText.gameObject.SetActive(false);

        // UI 다시 표시
        targetText.gameObject.SetActive(true);
        userInputText.gameObject.SetActive(true);

        if (!isFinal)
            LoadNextSentence();
        else
            Debug.Log("최종 성공 상태입니다. 종료 처리 추가 가능.");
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
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,!?;:-()[]{}";
        int length = Random.Range(30, 50);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < length; i++)
        {
            sb.Append(chars[Random.Range(0, chars.Length)]);
        }
        return sb.ToString();
    }
}
