using UnityEngine.UI;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public Sprite soundOn;
    public Sprite soundOff;
    public GameObject pausePanel;
    public GameObject gamePanel;
    public GameObject themesPanel;
    public Text currentLevel;
    public Text nextLevel;

    [Header("Character Unlock")]
    public GameObject unlockPanel;
    public bool showAnimation = false;

    private void Start()
    {
        int currentLevelID = GameManager.instance.level;

        currentLevel.text = currentLevelID.ToString();
        nextLevel.text = (currentLevelID + 1).ToString();

        if (showAnimation)
            unlockPanel.SetActive(true);

        Pause();
    }

    public void Pause()
    {
        pausePanel.SetActive(true);

        Time.timeScale = 0;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);

        Time.timeScale = 1;
    }

    public void OpenThemes ()
    {
        pausePanel.SetActive(false);
        gamePanel.SetActive(false);
        themesPanel.SetActive(true);
    }

    public void CloseThemes ()
    {
        pausePanel.SetActive(true);
        gamePanel.SetActive(true);
        themesPanel.SetActive(false);
    }

    public void SetSound ()
    {
        if (PlayerPrefs.GetString("sound", "true") == "true")
        {
            PlayerPrefs.SetString("sound", "false");
            //soundButton.image.sprite = soundOff;
        }
        else
        {
            PlayerPrefs.SetString("sound", "true");
            //soundButton.image.sprite = soundOn;
        }
    }
}
