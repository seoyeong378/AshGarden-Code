


using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class UI_Level:MonoBehaviour
{
    public int Stat;
    public TMP_Text LevelText;
    void Update()
    {
        if(Stat == (int)UI_Stat.STATS.ATTACK)
        {
             LevelText.text = $"LV.{UI_Stat.Instance.AttackLevel}";
        }
        else if (Stat == (int)UI_Stat.STATS.HP)
        {
            LevelText.text = $"LV.{UI_Stat.Instance.HPLevel}";
        }
        else if (Stat == (int)UI_Stat.STATS.TEAM)
        {
            LevelText.text = $"LV.{UI_Stat.Instance.TeamLevel}";
        }
        else if (Stat == (int)UI_Stat.STATS.TEAM_ATTACK)
        {
            LevelText.text = $"LV.{UI_Stat.Instance.TeamAttackLevel}";
        }
        else if (Stat == (int)UI_Stat.STATS.TEAM_HP)
        {
            LevelText.text = $"LV.{UI_Stat.Instance.TeamHPLevel}";
        }
    }
}
