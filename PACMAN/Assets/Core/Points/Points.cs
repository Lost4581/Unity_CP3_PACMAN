using UnityEngine;

public class Points : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private AudioClip collectSound;

    public int ScoreValue => scoreValue;

    public void Collect()
    {
        ScoreManager.Instance?.PlaySound(collectSound);

        ScoreManager.Instance?.AddScore(scoreValue);

        Destroy(gameObject);
    }
}