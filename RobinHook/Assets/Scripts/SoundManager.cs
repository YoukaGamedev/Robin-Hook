using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource player;

    private void Awake()
    {
        UpdateSounds();
    }

    public void UpdateSounds()
    {
        if (PlayerPrefs.GetString("sound", "true") == "true")
            player.volume = 1;
        else
            player.volume = 0;
    }
}
