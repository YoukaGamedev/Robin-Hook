using UnityEngine;
using UnityEngine.UI;

public class UIBackgroundChoose : MonoBehaviour
{
    public Color activeColor;
    public Color unactiveColor;

    public Sprite[] backgrounds;
    public Button[] buttons;
    public SpriteRenderer bg;

    private void Start()
    {
        SetBackground(PlayerPrefs.GetString("background", "back1"));
    }

    public void SetBackground(string name)
    {
        foreach (Sprite background in backgrounds)
        {
            if (background.name == name)
            {
                bg.sprite = background;
                PlayerPrefs.SetString("background", name);
            }
        }

        SetButtons(name);
    }

    private void SetButtons(string back)
    {
        foreach (Button button in buttons)
        {
            if (button.gameObject.name == back)
                button.gameObject.GetComponent<Image>().color = activeColor;
            else
                button.gameObject.GetComponent<Image>().color = unactiveColor;
        }
    }
}
