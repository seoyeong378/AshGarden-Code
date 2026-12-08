using TMPro;
using UnityEngine;
using System.Collections;

// UI를 보여준다.
public class UI_Score:MonoBehaviour
{
    public static UI_Score Instance;
    public TMP_Text scoreText;
    private int currentScore;
    Coroutine scoreRoutine;

    public int CurrentScore
    {
        get { return currentScore; }
    }
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(gameObject);
    }

    private void Start()
    {
        if (ScoreMgr.Instance != null)
            UpdateScore(ScoreMgr.Instance.Get_Score);
    }

    public void UpdateScore(int targetScore)
    {
        if (scoreRoutine != null)
            StopCoroutine(scoreRoutine);

        scoreRoutine = StartCoroutine(AnimateScore(targetScore));
    }

    IEnumerator AnimateScore(int targetScore)
    {
        while (currentScore < targetScore)
        {
            currentScore += Mathf.Max(1, (targetScore - currentScore) / 10);
            scoreText.text = $"{currentScore}POINT";
            yield return new WaitForSeconds(0.02f);
        }

        currentScore = targetScore;
        if (currentScore < 0)
            currentScore = 0;
        scoreText.text = $"{currentScore}POINT";
    }

  
}
