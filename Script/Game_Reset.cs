using UnityEngine;

public class GameReset : MonoBehaviour
{
    public GameObject Player;
    public GameObject Bunker;
    private Bunker_Health BukerHealth;
    public GameObject gameOverUI;

    public GameObject Zomble2;
    public GameObject Zomble3;
    Zombie_Spawn ZombleSpawn;
    Zombie_Spawn ZombleSpawn2;
    Zombie_Spawn ZombleSpawn3;


    private void Start()
    {
        BukerHealth = Bunker.GetComponent<Bunker_Health>();
        ZombleSpawn = Player.GetComponent<Zombie_Spawn>();
        ZombleSpawn2 = Zomble2.GetComponent<Zombie_Spawn>();
        ZombleSpawn3 = Zomble3.GetComponent<Zombie_Spawn>();
 
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        gameOverUI.SetActive(false);

        // 플레이어 체력 초기화
        Player_Health ph = Player.GetComponent<Player_Health>();
        ph.ResetHealth();


        //거점 복구 및 체력 초기화
        Bunker.gameObject.SetActive(true);
        BukerHealth.ResetHealth();

        //물자 초기화
        ItemMgr.Instance.ResetItem();

        //스킬 초기화
        Friendly_Move[] Friendly = FindObjectsByType<Friendly_Move>(FindObjectsSortMode.None);
        foreach (Friendly_Move f in Friendly)
        {
            Destroy(f.gameObject);
        }
        UI_Stat.Instance.ResetLevel();

        // 좀비 삭제
        Zombie_Move[] zombies = FindObjectsByType<Zombie_Move>(FindObjectsSortMode.None);

        foreach (Zombie_Move z in zombies)
        {
            Destroy(z.gameObject);
        }
        ZombleSpawn.ResetSpawn();
        ZombleSpawn2.ResetSpawn();
        ZombleSpawn3.ResetSpawn();


        // 점수 초기화
        ScoreMgr.Instance.RemoveScore(100000);
        
        // 타이머 초기화
        TimerMgr.Instance.ResetTimer();

    }

  
}
