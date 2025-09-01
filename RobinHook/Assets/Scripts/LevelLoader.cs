using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader instance;
    public Animator transition;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
            Destroy(this);
    }

    private void Start()
    {
        if (GameManager.instance.level != PlayerPrefs.GetInt("lastLevel", 1))
            SceneManager.LoadScene(PlayerPrefs.GetInt("lastLevel", 1).ToString());
    }

    public void Reload ()
    {
        int currentLevel = GameManager.instance.level;

        StartCoroutine(Load(currentLevel.ToString()));
    }

    public void LoadLevel(int lvlID)
    {
        StartCoroutine(Load(lvlID.ToString()));
    }

    IEnumerator Load(string name)
    {
        transition.SetTrigger("transition");

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(name);
    }
}
