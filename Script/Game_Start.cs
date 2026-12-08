using UnityEngine;

public class Game_Start:MonoBehaviour
{
    public GameObject startUI;

    private void Awake()
    {
        Time.timeScale = 0f;
    }

    public void GameStart()
    {
        Time.timeScale = 1f;
        startUI.SetActive(false);
    }
}
