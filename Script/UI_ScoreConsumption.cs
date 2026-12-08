using TMPro;
using UnityEngine;

public class UI_ScoreConsumption : MonoBehaviour
{
    public TMP_Text ScoreConsumptionText;
    private int CurrentCost=0;
    private int BaseCost = 1000;

    public UI_Stat.STATS STATS;

    public int Get_CurrentCost
    {
        get { return CurrentCost; }
    }

    void Update()
    {
        
        
        if (STATS == UI_Stat.STATS.ATTACK)
        {
            CurrentCost = BaseCost * (UI_Stat.Instance.AttackLevel + 1);
        

        }
        else if (STATS == UI_Stat.STATS.HP)
        {
            CurrentCost = BaseCost * (UI_Stat.Instance.HPLevel+ 1);
        
        }
        else if (STATS == UI_Stat.STATS.TEAM)
        {
            CurrentCost = BaseCost * (UI_Stat.Instance.TeamLevel + 1);
         

        }
        else if (STATS == UI_Stat.STATS.TEAM_ATTACK)
        {
            CurrentCost = BaseCost * (UI_Stat.Instance.TeamAttackLevel + 1);
         
        }
        else if (STATS == UI_Stat.STATS.TEAM_HP)
        {
            CurrentCost = BaseCost * (UI_Stat.Instance.TeamHPLevel + 1);
           
        }

        if (CurrentCost >= 10000)
        {
            ScoreConsumptionText.text = $"최대레벨";
        }
        else
        {
            ScoreConsumptionText.text = $"{CurrentCost}P";
        }



    }

    
}
