using UnityEngine;
using UnityEngine.InputSystem;
using System;
using ActionKey = KeyUI.KeyType;

public class KeyManager : MonoBehaviour
{
    static readonly string[] Names = { "UP","DOWN","LEFT","RIGHT","SPECIALACTION","CONFIRM","SKIPPAUSE" };
    static readonly Key[] Defaults = { Key.W, Key.S, Key.A, Key.D, Key.Space, Key.Enter, Key.Escape };
    static readonly Key[] Keys = (Key[])Defaults.Clone();

    public void RefreshLabels(GameObject panel)
    {
        if (!panel) return;
        foreach (var ui in panel.GetComponentsInChildren<KeyUI>(true)) ui.RefreshKeyUI();
    }

    public static void Load()
    {
        for (int i = 0; i < Keys.Length; i++)
        {
            string saved = PlayerPrefs.GetString(Names[i], Defaults[i].ToString());
            if (saved == "Return") saved = "Enter";
            if (!Enum.TryParse(saved, out Key key) || key == Key.None || !Enum.IsDefined(typeof(Key), key))
                key = Defaults[i];
            Keys[i] = key;
        }
        ApplyMovement();
    }

    static void ApplyMovement()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        var move = InputSystem.actions.FindAction("Player/Move", true);
        for (int k = 0; k < 4; k++)
        {
            for (int i = 0; i < move.bindings.Count; i++)
            {
                var binding = move.bindings[i];
                if (!string.Equals(binding.name, Names[k], StringComparison.OrdinalIgnoreCase)
                    || !binding.path.StartsWith("<Keyboard>/") || binding.path.EndsWith("Arrow")) continue;
                move.ApplyBindingOverride(i, "<Keyboard>/" + keyboard[Keys[k]].name);
                break;
            }
        }
    }

    public static bool Held(ActionKey action) =>
        Keyboard.current != null && Keyboard.current[Keys[(int)action]].isPressed;

    public static bool Pressed(ActionKey action) =>
        Keyboard.current != null && Keyboard.current[Keys[(int)action]].wasPressedThisFrame;

    public static string Label(ActionKey action) => Keys[(int)action].ToString().ToUpperInvariant();

    public static bool Assign(ActionKey action, Key key)
    {
        int slot = (int)action;
        int other = Array.IndexOf(Keys, key);
        if ((other >= 0 && other != slot) || key == Key.UpArrow || key == Key.DownArrow
            || key == Key.LeftArrow || key == Key.RightArrow) return false;
        Keys[slot] = key;
        PlayerPrefs.SetString(Names[slot], key.ToString());
        PlayerPrefs.Save();
        ApplyMovement();
        return true;
    }

    public static void ResetKeys()
    {
        foreach (string name in Names) PlayerPrefs.DeleteKey(name);
        PlayerPrefs.Save();
        Load();
    }
}

