using UnityEngine.UI;
using UnityEngine;

public class UIScore : MonoBehaviour
{
    public Slider score;

    public void SetSlider(float complete)
    {
        score.normalizedValue = complete;
    }
}
