using UnityEngine;

public class BGMBGM : MonoBehaviour
{
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        int savedVolume = PlayerPrefs.GetInt("BGMVolume", 6);

        audioSource.volume = savedVolume / 10f;
    }
}