using UnityEngine;
using UnityEngine.UI;

public class UICharacterChoose : MonoBehaviour
{
    public string skinName;
    public int levelNeeded = 0;
    public Sprite icon;
    public Image iconHolder;
    public GameObject selected, select;
    [Space]
    public GameObject locked;
    public GameObject unlocked;
    public Button button;

    private void Awake()
    {
        iconHolder.sprite = icon;
    }

    public void SetSkin()
    {
        PlayerPrefs.SetString("skin", skinName);

        SetTheme.instance.SetPlayerSkin();
        SetTheme.instance.UpdateButtons(skinName);
    }

    public void UpdateState(string currentSkin)
    {
        if (currentSkin == skinName)
        {
            select.SetActive(false);
            selected.SetActive(true);
        }
        else
        {
            select.SetActive(true);
            selected.SetActive(false);
        }

        int levelsCompleted = PlayerPrefs.GetInt("lastLevel", 1);
        if (levelsCompleted >= levelNeeded)
        {
            unlocked.SetActive(true);
            locked.SetActive(false);

            button.interactable = true;
        }
        else
        {
            unlocked.SetActive(false);
            locked.SetActive(true);

            button.interactable = false;
        }
    }
}
