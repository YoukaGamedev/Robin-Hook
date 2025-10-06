using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public Sprite soundOn;
    public Sprite soundOff;
    public GameObject pausePanel;   // digunakan sebagai main menu
    public GameObject gamePanel;
    public GameObject themesPanel;
    public TMP_Text currentLevel;
    public TMP_Text nextLevel;

    [Header("Character Unlock")]
    public GameObject unlockPanel;
    public bool showAnimation = false;

    private void Start()
    {
        // Coba ambil level dari GameManager (opsional, tidak wajib untuk main menu)
        if (GameManager.instance != null)
        {
            int currentLevelID = GameManager.instance.level;
            if (currentLevel != null)
                currentLevel.text = currentLevelID.ToString();
            if (nextLevel != null)
                nextLevel.text = (currentLevelID + 1).ToString();
        }

        // Matikan semua panel selain pause (main menu)
        if (gamePanel != null) gamePanel.SetActive(false);
        if (themesPanel != null) themesPanel.SetActive(false);
        if (unlockPanel != null) unlockPanel.SetActive(false);

        // Tampilkan pause panel sebagai main menu
        Pause();
    }

    public void Pause()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);
        Time.timeScale = 0; // hentikan waktu
    }

    public void Resume()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gamePanel != null)
            gamePanel.SetActive(true);
        Time.timeScale = 1; // lanjutkan waktu
    }

    public void OpenThemes()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gamePanel != null)
            gamePanel.SetActive(false);
        if (themesPanel != null)
            themesPanel.SetActive(true);
    }

    public void CloseThemes()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);
        if (gamePanel != null)
            gamePanel.SetActive(true);
        if (themesPanel != null)
            themesPanel.SetActive(false);
    }

    public void SetSound()
    {
        string current = PlayerPrefs.GetString("sound", "true");
        PlayerPrefs.SetString("sound", current == "true" ? "false" : "true");
    }
}
