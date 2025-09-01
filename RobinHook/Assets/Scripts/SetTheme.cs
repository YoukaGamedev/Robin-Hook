using UnityEngine;

public class SetTheme : MonoBehaviour
{
    public static SetTheme instance;

    public Player player;
    public GameObject[] sets; // skins

    public UICharacterChoose[] listOfButtons;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
            Destroy(gameObject);

        string currentSkin = PlayerPrefs.GetString("skin", "Orange");
        UpdateButtons(currentSkin);

        SetPlayerSkin();
    }

    public void UpdateButtons(string currentSkin)
    {
        foreach (UICharacterChoose button in listOfButtons)
            button.UpdateState(currentSkin);
    }

    public void SetPlayerSkin()
    {
        if (player.animator != null)
            Destroy(player.animator.gameObject);

        string skinName = PlayerPrefs.GetString("skin", "Orange");

        Animator newAnim;

        foreach (GameObject skin in sets)
        {
            if (skin.name == skinName)
            {
                newAnim = Instantiate(skin, player.transform).GetComponent<Animator>();
                player.animator = newAnim;
                return;
            }
        }

        newAnim = Instantiate(sets[0], player.transform).GetComponent<Animator>();
        player.animator = newAnim;
    }
}
