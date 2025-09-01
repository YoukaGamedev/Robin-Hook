using UnityEngine;
using System;
using UnityEngine.UI;

public class Locker : MonoBehaviour
{
    public GameObject[] lockers;

    private void Awake()
    {
        UpdateLockers();
    }

    public void UpdateLockers ()
    {
        int levelsCompleted = PlayerPrefs.GetInt("lastLevel", 1);

        foreach (GameObject locker in lockers)
        {
            if (Convert.ToInt32(locker.name) <= levelsCompleted) // the name of the object is the nubers of completed levels to unclock it
            {
                locker.GetComponent<Image>().color = Color.clear;
                locker.GetComponent<Image>().raycastTarget = false;
            }
        }
    }
}
