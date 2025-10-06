using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [HideInInspector]
    public int level;
    [HideInInspector]
    public float levelDistance;

    public BoxCollider2D deathZone;

    public GameObject playerInput;
    public ParticleSystem confetti;

    private Transform winBoundary;
    private Transform player;
    private UIScore UIScore;
    public List<Transform> enemies = new List<Transform>();
    [Header("Background")]
    public Sprite[] backgrounds;
    public SpriteRenderer bg;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != this)
            Destroy(this);

        int r = UnityEngine.Random.Range(0, backgrounds.Length);
        bg.sprite = backgrounds[r];

        level = Convert.ToInt32(SceneManager.GetActiveScene().name);
        winBoundary = GameObject.FindGameObjectWithTag("Finish").transform;
        player = FindObjectOfType<Player>().transform;
        UIScore = FindObjectOfType<UIScore>();
        deathZone.size = new Vector2(winBoundary.position.x + 20, 46);
        deathZone.offset = new Vector2((winBoundary.position.x + 20) / 2 - 5, 8);

        levelDistance = winBoundary.position.x;

        Advertisements.Instance.Initialize();
    }

    private void Update()
    {
        SendInfoToUI();
    }

    private void SendInfoToUI()
    {
        float complete = player.position.x / levelDistance;
        UIScore.SetSlider(complete);
    }

    public void PlayerWon()
    {
        PlayerPrefs.SetInt("lastLevel", level + 1);
        playerInput.SetActive(false);

        Advertisements.Instance.ShowInterstitial();

        StartCoroutine(WonActions());

        confetti.Play();
    }

    public void PlayerLost()
    {
        player.gameObject.GetComponent<Collider2D>().enabled = false;
        LevelLoader.instance.LoadLevel(level);
        ScoreManagerGINVO.Instance.SubmitPlayerScore(level);
    }

    IEnumerator WonActions()
    {
        yield return new WaitForSeconds(3);

        LevelLoader.instance.LoadLevel(level);
    }

    public Transform ClosestEnemy(Vector2 arrowPos)
    {
        float minDist = Mathf.Infinity;
        Transform closest = null;

        if (enemies == null)
            return null;

        foreach(Transform enemy in enemies)
        {
            if (enemies != null)
            {
                float currentDist = Vector2.Distance(arrowPos, enemy.position);
                if (currentDist < minDist)
                {
                    minDist = currentDist;
                    closest = enemy;
                }
            }
        }

        enemies.Remove(closest);
        return closest;
    }

    // public void SkipLevel()
    // {
    //     Advertisements.Instance.ShowRewardedVideo(SkipAfterAds);
    // }

    // private void SkipAfterAds(bool completed)
    // {
    //     PlayerPrefs.SetInt("lastLevel", level + 1);
    //     playerInput.SetActive(false);

    //     LevelLoader.instance.LoadLevel(level);
    // }
}
