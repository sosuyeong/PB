using System.Collections;
using TMPro;
using UnityEngine;

public class GM : MonoBehaviour
{
    public static GM instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public int score;
    public int timer;
    
    public GameObject gameOverUI;
    public TMP_Text scoreText;

    private void Start()
    {
        score = 0;
        StartCoroutine(routine: StartTimer());
    }

    public void AddScore(int i)
    {
        score += i;
    }

    public void GameOver()
    {
        scoreText.text = score.ToString();
        gameOverUI.SetActive(true);
    }

    private IEnumerator StartTimer()
    {
        timer = 0;
        while (true)
        {
            yield return new WaitForSeconds(1);
            timer++;
        }
    }
}
