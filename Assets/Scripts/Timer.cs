using UnityEngine;
using K = KeyUI.KeyType;

public class Timer : MonoBehaviour
{
    public GameObject clearPanel, pausePrefab;
    public float currentTime;
    public new AudioSource audio;
    public AudioClip clearAudio;
    public bool Finished { get; private set; }
    bool won;
    PlayerHealthPoint player;
    pause pauseMenu;
    float readyAt;

    void Start()
    {
        Time.timeScale = 1f;
        StageProgress.Begin(gameObject.scene.name);
        player = FindFirstObjectByType<PlayerHealthPoint>();
        clearPanel.SetActive(false);
        pauseMenu = FindFirstObjectByType<pause>();
        if (!pauseMenu && pausePrefab) pauseMenu = Instantiate(pausePrefab).GetComponent<pause>();
    }

    void Update()
    {
        if (Finished)
        {
            if (Time.unscaledTime < readyAt) return;
            if (!won && player && player.gameOverPanel && !player.gameOverPanel.activeSelf)
                player.gameOverPanel.SetActive(true);
            if (KeyManager.Pressed(K.SkipPause)) Home();
            else if (won && (KeyManager.Pressed(K.Confirm) || KeyManager.Pressed(K.SpecialAction))) GameFlow.Advance();
            return;
        }
        if (player && player.hp <= 0) { Finish(false); return; }
        if (Time.timeScale == 0) return;
        currentTime += Time.deltaTime;
        if (currentTime >= 180f) Finish(true);
    }

    void Finish(bool success)
    {
        Finished = true;
        won = success;
        if (pauseMenu)
        {
            pauseMenu.Continue();
            pauseMenu.enabled = false;
        }
        if (won)
        {
            StageProgress.Complete(gameObject.scene.name);
            clearPanel.SetActive(true);
            if (audio && clearAudio) audio.PlayOneShot(clearAudio);
        }
        readyAt = Time.unscaledTime + (won ? .4f : 1.1f);
        Time.timeScale = 0f;
    }

    static void Home() => GameFlow.Load(GameFlow.Menu);

    void OnGUI()
    {
        if (!Finished || Time.unscaledTime < readyAt) return;
        string menu = "메인 메뉴   ·   " + KeyManager.Label(K.SkipPause);
        if (!won)
        {
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            var rect = new Rect(Screen.width / 2f - 120 * scale, Screen.height - 80 * scale, 240 * scale, 50 * scale);
            var style = new GUIStyle(GUI.skin.button) { font = StarPanel.MenuFont, fontSize = Mathf.RoundToInt(18 * scale) };
            if (GUI.Button(rect, menu, style)) Home();
            return;
        }
        bool last = gameObject.scene.name == "Stage2";
        StarPanel.Draw(last ? "게임 클리어" : "스테이지 1 클리어",
            last ? "완주 기록을 저장했어요." : "스테이지 2가 열렸어요. 진행 상황을 저장했어요.",
            (last ? "엔딩 보기" : "다음으로") + "   ·   " + KeyManager.Label(K.Confirm),
            GameFlow.Advance, menu, Home);
    }
}
