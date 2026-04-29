using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Звук")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Данные")]
    [SerializeField] private int score = 0;
    public int Score => score;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // НЕ используем DontDestroyOnLoad, чтобы не тащить старые ссылки
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScoreDisplay();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScoreDisplay();
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null && sfxSource.gameObject != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    void UpdateScoreDisplay()
    {
        // Ищем текст динамически, если ссылка умерла
        if (scoreText == null || scoreText.gameObject == null)
        {
            var textObj = GameObject.Find("ScoreText"); // или по тегу
            if (textObj != null)
                scoreText = textObj.GetComponent<TextMeshProUGUI>();
        }

        if (scoreText != null)
            scoreText.text = score.ToString();
    }
}