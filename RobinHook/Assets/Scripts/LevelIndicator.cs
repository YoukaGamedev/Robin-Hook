using UnityEngine.UI;
using UnityEngine;

public class LevelIndicator : MonoBehaviour
{
    public string preText, afterText;
    private Text levelText;

    private void Awake()
    {
        if (levelText == null)
            levelText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        if (levelText == null)
            levelText = GetComponent<Text>();

        levelText.text = preText + PlayerPrefs.GetInt("lastLevel", 1) + afterText;
    }
}
