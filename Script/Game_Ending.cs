using UnityEngine;

public class Game_Ending: MonoBehaviour
{
    static public Game_Ending Instance;
    public GameObject GameOverUI;
    public GameObject GameClearUI;

    private void Awake()
    {
        if(Instance == null)
            Instance= this;
        else
            Destroy(gameObject);

    }
    public void GameOver()
    {
            Time.timeScale = 0f;
            GameOverUI.SetActive(true);
    }

    public void GameClear()
    {
            Time.timeScale = 0f;
            GameClearUI.SetActive(true);
    }
}
