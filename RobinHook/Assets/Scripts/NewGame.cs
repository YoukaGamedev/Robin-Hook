using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGame : MonoBehaviour
{
    public void ResetGame()
    {
        PlayerPrefs.DeleteAll();

        SceneManager.LoadScene(0);
    }
}
