using UnityEngine;
using System.Collections; 
using UnityEngine.UI;

public class PlayerHealthPoint : MonoBehaviour
{
    [Header("Health Settings")]
    public float hp = 3.0f;
    public float damage1 = 1.0f;

    [Header("Invincibility Settings")]
    public float invincibilityTime = 1.0f; // 피격 후 무적 시간(초)
    public float blinkInterval = 0.1f; // 무적 상태에서 깜빡이는 간격(초)
    public Sprite die;

    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    [Header("UI Elements")]
    public GameObject gameOverPanel; 
    
    [Header("Audio")]
    public new AudioSource audio;
    public AudioClip hit;
    public AudioClip cat;
    public AudioClip gameoverAudio;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameOverPanel.SetActive(false); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (hp > 0 && collision.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage();
        }
    }

    void TakeDamage()
    {
        hp -= damage1;
        Debug.Log("Player HealthPoint: " + hp);
        StartCoroutine(DamageSound());

        if (hp <= 0)
        {
            Die();
        }
        else
        {
            // 피격 후 잠시 무적 상태로 전환
            StartCoroutine(OnDamageRoutine());
        }
    }

    IEnumerator OnDamageRoutine()
    {
        isInvincible = true;

        float timer = 0f;
        while (timer < invincibilityTime)
        {
            SetAlpha(0.2f);
            yield return new WaitForSeconds(blinkInterval);

            SetAlpha(1.0f);
            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval * 2f;
        }

        SetAlpha(1.0f);
        isInvincible = false;
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    void Die()
    {
        hp = 0;
        if (audio && gameoverAudio) audio.PlayOneShot(gameoverAudio);

        Debug.Log("Game Over!");
        spriteRenderer.sprite = die;

        if (TryGetComponent(out PlayerMove mover)) mover.enabled = false;
        if (TryGetComponent(out Stage2PlayerMove second)) second.enabled = false;

        EnemySpawner[] spawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None);
        foreach (EnemySpawner spawner in spawners)
        {
            spawner.GameOver();
        }

        WaveMove[] waves = FindObjectsByType<WaveMove>(FindObjectsSortMode.None);
        foreach (WaveMove wave in waves)
        {
            wave.GameOver();
        }

        StartCoroutine(GameOverPanel());
    }

    IEnumerator GameOverPanel()
    {
        yield return new WaitForSeconds(2);
        gameOverPanel.SetActive(true);
    }

    IEnumerator DamageSound()
    {
        audio.PlayOneShot(hit);
        yield return new WaitForSeconds(0.05f);
        audio.PlayOneShot(cat);
    }
}
