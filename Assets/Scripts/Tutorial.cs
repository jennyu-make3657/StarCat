using UnityEngine;
using K = KeyUI.KeyType;

public class Tutorial : MonoBehaviour
{
    void Update()
    {
        if (KeyManager.Pressed(K.Confirm) || KeyManager.Pressed(K.SpecialAction) ||
            KeyManager.Pressed(K.SkipPause)) GameFlow.Advance();
    }

    void OnGUI()
    {
        StarPanel.Draw("별고양이   /   조작 방법",
            $"방향키 또는 {KeyManager.Label(K.Up)} {KeyManager.Label(K.Left)} {KeyManager.Label(K.Down)} {KeyManager.Label(K.Right)} 로 이동\n탄환을 피해 3분 동안 살아남으세요.\n두 번째 맵에서는 떨어지는 열매도 받아 주세요.\n{KeyManager.Label(K.SkipPause)}  일시정지",
            "시작   ·   " + KeyManager.Label(K.Confirm), GameFlow.Advance);
    }
}

public static class StarPanel
{
    static Font font;
    public static Font MenuFont
    {
        get
        {
            if (!font) font = Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Arial"}, 32);
            return font;
        }
    }
    public static void Draw(string title, string body, string primary, System.Action next,
        string secondary = null, System.Action back = null)
    {

        float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        var matrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(Screen.width/2f, Screen.height/2f,0), Quaternion.identity, Vector3.one * scale);
        var style = new GUIStyle(GUI.skin.label) { font = MenuFont, alignment = TextAnchor.MiddleCenter, fontSize = 26 };
        var button = new GUIStyle(GUI.skin.button) { font = MenuFont, fontSize = 18 };
        var color = GUI.color;
        GUI.color = new Color(.06f,.09f,.18f,.94f);
        GUI.DrawTexture(new Rect(-300,-157,600,314), Texture2D.whiteTexture);
        GUI.color = new Color(1,.87f,.57f);
        GUI.Label(new Rect(-290,-137,580,46), title, style);
        GUI.color = Color.white;
        style.fontSize = 19;
        GUI.Label(new Rect(-295,-90,590,150), body, style);
        if (GUI.Button(new Rect(back == null ? -125 : -250,78,240,50), primary, button)) next();
        if (back != null && GUI.Button(new Rect(10,78,240,50), secondary, button)) back();
        GUI.color = color;
        GUI.matrix = matrix;
    }
}
