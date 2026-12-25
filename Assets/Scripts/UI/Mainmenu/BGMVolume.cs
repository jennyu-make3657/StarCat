using UnityEngine;
using UnityEngine.UI;

public class BGMVolume : MonoBehaviour
{
    public Image[] volumenemo;
    public Color fillColor = Color.black;
    public Color emptyColor = Color.white;
    public int currentVolume = 6;

    public GameObject volumepanel;
    public Toggle BGMtoggle;

    public void RestoreAudio(int volume, bool musicEnabled)
    {
        currentVolume = volume;
        if (BGMtoggle) BGMtoggle.SetIsOnWithoutNotify(musicEnabled);
        if (volumepanel) volumepanel.SetActive(musicEnabled);
        VolumeNemo();
    }

    public void SetVolume(int volume)
    {
        SettingManager.Instance.SaveAudio(volume, SettingManager.Instance.MusicEnabled);
    }

    private void VolumeNemo()
    {
        for (int i = 0; i < volumenemo.Length; i++)
        {
            if (i < currentVolume)
            {
                volumenemo[i].color = fillColor;
            }
            else
            {
                volumenemo[i].color = emptyColor;
            }
        }
    }

    public void ToggleVolume()
    {
        SettingManager.Instance.SaveAudio(currentVolume, BGMtoggle.isOn);
    }
}
