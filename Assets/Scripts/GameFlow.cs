using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameFlow
{
    public const string Menu = "MainmenuUI";
    public const string Intro = "cutscene Intro";
    public static readonly string[] Order = {
        Menu, Intro, "Tuto", "cutscene1", "Stage1", "cutscene2", "Stage2", "cutscene3"
    };

    public static string Next(string current)
    {
        int index = Array.IndexOf(Order, current);
        return Order[(index + 1) % Order.Length];
    }

    public static void Advance() => Load(Next(SceneManager.GetActiveScene().name));

    public static void Load(string scene)
    {
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError("Build Profiles에 등록되지 않은 씬: " + scene);
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Prepare;
        SceneManager.sceneLoaded += Prepare;
    }

    static void Prepare(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Tuto") new GameObject("Tutorial").AddComponent<Tutorial>();
    }
}
