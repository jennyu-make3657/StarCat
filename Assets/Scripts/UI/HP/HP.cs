using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour
{
    public Image damageImage;
    public float damageEffectTime = 0.5f;
    private Coroutine damageEffectCoroutine;

    [Header("스테이지 번호")]
    public int stagenumber = 1;

    [Header("HP")]
    public int maxHP = 3;
    public int currentHP;

    [Header("하트 이미지")]
    public Image[] hearts;

    [Header("각 스테이지 하트 이미지")]
    public Sprite[] heartsprites;

    [Header("회색 하트")]
    public Sprite[] grayheartsprites;

    [Header("하트 흔들리는거")]
    public float shakesecond = 0.4f;
    public float shake = 12f;

    [Header("HP 효과음")]
    public AudioSource audioSource;
    public AudioClip damageSound;

    private Sprite currentheart;

    private bool Damage = false; //지금 흔들리고 있는지 확인

    private PlayerHealthPoint playerHealth;

    void Start()
    {
        //  실제 플레이어의 초기 체력을 가져온다.
        playerHealth = FindFirstObjectByType<PlayerHealthPoint>();

        if (playerHealth != null)
        {
            maxHP = Mathf.CeilToInt(playerHealth.hp);
        }

        //  현재 스테이지에 맞는 하트 사용
        string sceneName =
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        if (sceneName == "Stage1") stagenumber = 1;
        if (sceneName == "Stage2") stagenumber = 2;

        SetStageHeart(); //스테이지 번호 보고 사용할 하트 정하기

        currentHP = maxHP;

        UpdateHeart();

        if (damageImage != null)
        {
            Color effectColor = damageImage.color;
            effectColor.a = 0f;
            damageImage.color = effectColor;

            damageImage.raycastTarget = false;
        }
    }

    void Update()
    {
        //  실제 게임에서는 플레이어 체력과 UI를 연동한다.
        if (playerHealth != null)
        {
            int actualHP = Mathf.Clamp(
                Mathf.CeilToInt(playerHealth.hp), 0, maxHP);

            if (!Damage)
            {
                if (actualHP < currentHP)
                {
                    TakeDamage(currentHP - actualHP);
                }
                else if (actualHP > currentHP)
                {
                    currentHP = actualHP;
                    UpdateHeart();
                }
            }

            return;
        }

        //테스트하려고 해둔것!!
        //숫자 1을 누르면 HP 1 감소
        //  실제 플레이어가 없는 테스트 씬에서만 작동한다.
        if (UnityEngine.InputSystem.Keyboard.current?.digit1Key.wasPressedThisFrame == true)
        {
            TakeDamage(1);
        }

        //숫자 2를 누르면 HP 2 감소
        if (UnityEngine.InputSystem.Keyboard.current?.digit2Key.wasPressedThisFrame == true)
        {
            TakeDamage(2);
        }
    }

    void SetStageHeart()
    {
        //  배열 범위를 벗어나는 오류 방지
        if (heartsprites == null || heartsprites.Length == 0)
            return;

        int stageIndex = Mathf.Clamp(
            stagenumber - 1, 0, heartsprites.Length - 1);

        currentheart = heartsprites[stageIndex];
    }

    public void TakeDamage(int damage)
    {
        if (Damage)
        {
            return;
        }

        if (currentHP <= 0)
        {
            return;
        }

        int previousHP = currentHP;

        currentHP = currentHP - damage;

        if (currentHP < 0)
        {
            currentHP = 0;
        }

        //  실제 게임에서 피격 효과음 중복 재생 방지
        if (playerHealth == null &&
            audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }

        ShowDamageEffect();

        StartCoroutine(DamageHeartRoutine(previousHP, currentHP));
    }

    void ShowDamageEffect()
    {
        if (damageImage == null)
            return;

        if (damageEffectCoroutine != null)
        {
            StopCoroutine(damageEffectCoroutine);
        }

        damageEffectCoroutine = StartCoroutine(DamageEffectRoutine());
    }

    IEnumerator DamageEffectRoutine()
    {
        if (damageImage == null)
        {
            yield break;
        }

        Color effectColor = damageImage.color;

        effectColor.a = 1f;
        damageImage.color = effectColor;

        float elapsedTime = 0f;

        while (elapsedTime < damageEffectTime)
        {
            elapsedTime += Time.unscaledDeltaTime;

            effectColor.a = 1f - (elapsedTime / damageEffectTime);
            damageImage.color = effectColor;

            yield return null;
        }

        effectColor.a = 0f;
        damageImage.color = effectColor;

        damageEffectCoroutine = null;
    }

    IEnumerator DamageHeartRoutine(int previousHP, int newHP) //흔들고 회색하트로 바꾸기
    {
        Damage = true;

        for (int heartNumber = previousHP; heartNumber > newHP; heartNumber--)
        {
            int heartIndex = heartNumber - 1;

            if (heartIndex >= 0 && heartIndex < hearts.Length &&
                hearts[heartIndex] != null)
            {
                yield return StartCoroutine(ShakeHeart(hearts[heartIndex]));

                if (grayheartsprites != null &&
                    heartIndex < grayheartsprites.Length)
                {
                    hearts[heartIndex].sprite = grayheartsprites[heartIndex];
                }
            }
        }

        Damage = false;

        if (currentHP <= 0 && playerHealth == null)
        {
            GameOver();
        }
    }

    IEnumerator ShakeHeart(Image heart)
    {
        RectTransform heartRect = heart.rectTransform; //원래 하트 위치정보 가져오기

        Vector2 originalPosition = heartRect.anchoredPosition;

        float elapsedTime = 0f; //몇 초 흔들리는지 저장해줌

        while (elapsedTime < shakesecond)
        {
            float randomX = Random.Range(-shake, shake);
            float randomY = Random.Range(-shake, shake);

            heartRect.anchoredPosition =
                originalPosition + new Vector2(randomX, randomY);

            elapsedTime += Time.unscaledDeltaTime;

            yield return null;
        }

        heartRect.anchoredPosition = originalPosition;
    }

    void UpdateHeart() //현재 HP 맞게 하트 설정하기
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
                continue;

            hearts[i].enabled = i < maxHP;

            if (i >= maxHP)
                continue;

            if (i < currentHP)
            {
                if (currentheart != null)
                    hearts[i].sprite = currentheart;
            }
            else
            {
                if (grayheartsprites != null &&
                    i < grayheartsprites.Length)
                {
                    hearts[i].sprite = grayheartsprites[i];
                }
            }
        }
    }

    void GameOver()
    {
        Debug.Log("끝끝 죽음!!");
    }
}