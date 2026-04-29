using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Жизни")]
    [SerializeField] private int maxLives = 4;
    [SerializeField] private Image[] lifeIcons;

    [Header("Пауза после смерти")]
    [SerializeField] private float deathPauseDuration = 2f;

    [Header("Звуки")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioSource musicSource;

    [Header("Анимация персонажа")]
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private Color blinkColor = Color.red;

    [Header("Ссылки")]
    [SerializeField] private PacManMovement playerMovement;
    [SerializeField] private Ghost[] allGhosts;

    private int currentLives;
    private bool isDead = false;
    private Vector2 startPosition;
    private Color originalColor;

    void Start()
    {
        currentLives = maxLives;
        startPosition = transform.position;
        originalColor = playerSprite.color;

        if (playerMovement == null)
            playerMovement = GetComponent<PacManMovement>();

        if (allGhosts == null || allGhosts.Length == 0)
            allGhosts = FindObjectsOfType<Ghost>();
    }

    public void TakeDamage()
    {
        if (isDead || this == null) return;

        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        isDead = true;
        currentLives--;

        // 1. СБРАСЫВАЕМ ДВИЖЕНИЕ ИГРОКА (главное!)
        playerMovement?.StopMovement();

        // 2. ПАУЗА
        Time.timeScale = 0f;

        if (musicSource != null)
            musicSource.Pause();

        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);

        // Анимации
        StartCoroutine(AnimatePlayerDeath());

        if (currentLives >= 0 && currentLives < lifeIcons.Length && lifeIcons[currentLives] != null)
        {
            StartCoroutine(AnimateLifeIcon(lifeIcons[currentLives]));
        }

        yield return new WaitForSecondsRealtime(deathPauseDuration);

        if (this == null) yield break;

        // 3. Телепорт ВСЕХ
        TeleportEveryone();

        // Скрываем иконку
        if (currentLives >= 0 && currentLives < lifeIcons.Length && lifeIcons[currentLives] != null)
        {
            lifeIcons[currentLives].gameObject.SetActive(false);
        }

        // 4. Возврат к геймплею
        Time.timeScale = 1f;
        if (musicSource != null)
            musicSource.Play();

        isDead = false;

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    IEnumerator AnimatePlayerDeath()
    {
        float elapsed = 0f;
        while (elapsed < deathPauseDuration && this != null && playerSprite != null)
        {
            if (playerSprite != null)
                playerSprite.color = (playerSprite.color == originalColor) ? blinkColor : originalColor;

            yield return new WaitForSecondsRealtime(blinkInterval);
            elapsed += blinkInterval;
        }

        if (playerSprite != null)
            playerSprite.color = originalColor;
    }

    IEnumerator AnimateLifeIcon(Image icon)
    {
        if (icon == null) yield break;

        float elapsed = 0f;
        Color original = icon.color;
        Color transparent = new Color(original.r, original.g, original.b, 0.3f);

        while (elapsed < deathPauseDuration && icon != null)
        {
            icon.color = (icon.color.a > 0.5f) ? transparent : original;
            yield return new WaitForSecondsRealtime(blinkInterval);
            elapsed += blinkInterval;
        }

        if (icon != null)
            icon.color = original;
    }

    void TeleportEveryone()
    {
        if (this == null) return;

        // Телепорт игрока
        transform.position = startPosition;

        // Полный сброс движения ещё раз (на всякий случай)
        playerMovement?.ResetToStart(startPosition);

        // Телепорт призраков
        foreach (var ghost in allGhosts)
        {
            if (ghost != null)
                ghost.ResetToStart();
        }
    }

    void GameOver()
    {
        if (this == null) return;

        Debug.Log("💀 GAME OVER");
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}