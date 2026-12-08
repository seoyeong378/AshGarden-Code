using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UI_Stat: MonoBehaviour
{
    
    // 5개의 버튼 중 1개를 눌러 스코어를 지급하면 스탯의 레벨이 오른다.
    // 레벨마다 기능(체력의 max값 등)이 달라진다.
    // 레벨이 오를 때마다 지급해야 할 스코어 또한 오른다.


    public static UI_Stat Instance;
    [Header("Stats")]
    readonly int Stat_PlayerAttack=30;
    readonly int Stat_playerHealth = 30;
    readonly int Stat_Team = 1;
    readonly int Stat_TeamAttack = 30;
    readonly int Stat_TeamHealth = 30;

    public enum STATS { ATTACK, HP, TEAM, TEAM_ATTACK, TEAM_HP, END }
    Dictionary<STATS, int> StatLevel = new Dictionary<STATS, int>();
    Player_Attack PlayerAttack;
    Player_Health Player;
    Friendly_Spawn Team;
    UI_ScoreConsumption ScoreConsumption;

    Sound sound;

    public int AttackLevel { get { return StatLevel[STATS.ATTACK]; } }
    public int HPLevel { get { return StatLevel[STATS.HP]; } }
    public int TeamLevel { get { return StatLevel[STATS.TEAM]; } }

    public int TeamAttackLevel { get { return StatLevel[STATS.TEAM_ATTACK]; } }
    public int TeamHPLevel { get { return StatLevel[STATS.TEAM_HP]; } }

    public void ResetLevel()
    {
        for(int i =0; i < (int)STATS.END; ++i )
        {
            StatLevel[(STATS)i] = 0;
        }
    }    

    private void Awake()
    {
        if (Instance == null) 
            Instance = this;
        else { Destroy(gameObject); return; }

    }
    private void Start()
    {

        for (int i = 0; i < (int)STATS.END; ++i)
        {
            StatLevel[(STATS)i] = 0;
        }

        if (PlayerAttack == null)
            PlayerAttack = FindAnyObjectByType<Player_Attack>();

        if (Player == null)
            Player = FindAnyObjectByType<Player_Health>();

        if (Team == null)
            Team= FindAnyObjectByType<Friendly_Spawn>();

        if (ScoreConsumption == null)
            ScoreConsumption = FindAnyObjectByType<UI_ScoreConsumption>();

    }

    void Stat_UP(STATS targetStat)
    {
        if (Player == null)
        {
            Debug.LogError("UI_Stat이 Player_Health를 못 찾았습니다.");
            return;
        }

        int nextLevel = StatLevel[targetStat] + 1;
        if (nextLevel > 10)
        {
            Debug.Log($"{targetStat} 이미 최대 레벨입니다!");
            sound = GetComponent<Sound>();
            sound.Player_SkillDown();
            return;
        }

        int Cost = ScoreConsumption.Get_CurrentCost;
        if (ScoreMgr.Instance.Get_Score < Cost
            )
        {
            Debug.Log("점수가 부족합니다!");
            sound = GetComponent<Sound>();
            sound.Player_SkillDown();
            
            return;
        }

        ScoreMgr.Instance.RemoveScore(Cost);

        switch (targetStat)
        {
            case STATS.ATTACK:
                PlayerAttack.StatUP(Stat_PlayerAttack);
                break;

            case STATS.HP:
                Player.StatUP(Stat_playerHealth);
                break;

            case STATS.TEAM:
                Team.StatUP(Stat_Team);
                break;

            case STATS.TEAM_ATTACK:
                var allAttacks = Object.FindObjectsByType<Friendly_Attack>(FindObjectsSortMode.None);
                foreach (var atk in allAttacks)
                    atk.StatUP(Stat_TeamAttack);
                break;

            case STATS.TEAM_HP:
                    var allHealth = Object.FindObjectsByType<Friendly_Health>(FindObjectsSortMode.None);
                foreach (var hp in allHealth)
                    hp.StatUP(Stat_TeamHealth);
                break;
        }
        StatLevel[targetStat] = nextLevel;
        sound = GetComponent<Sound>();
        sound.Player_SkillUp();


    }

   
    public void UpgradeAttack() => Stat_UP(STATS.ATTACK);
    public void UpgradeHP() => Stat_UP(STATS.HP);
    public void UpgradeTeam() => Stat_UP(STATS.TEAM);
    public void UpgradeTeamAttack() => Stat_UP(STATS.TEAM_ATTACK);
    public void UpgradeTeamHP() => Stat_UP(STATS.TEAM_HP);
}

