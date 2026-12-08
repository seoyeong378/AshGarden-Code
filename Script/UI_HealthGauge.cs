using UnityEngine;
using UnityEngine.UI;

public class UI_HealthGauge : MonoBehaviour
{
    public Player_Health target;
    public Zombie_Health Zombietarget;
    public Bunker_Health BunkerTarget;
    public Friendly_Health FriendlyTarget;
    public Image fillImage;
    

    void Update()
    {
        if (target)
        {
            fillImage.fillAmount = (float)target.CurrentHP / target.MaxHP;
        }

        else if (Zombietarget)
        {
            fillImage.fillAmount = (float)Zombietarget.CurrentHP / Zombietarget.MaxHP;
        }

        else if (BunkerTarget) 
        {
            fillImage.fillAmount = (float)BunkerTarget.CurrentHP / BunkerTarget.MaxHP;
        }

        else if (FriendlyTarget)
        {
            fillImage.fillAmount = (float)FriendlyTarget.CurrentHP / FriendlyTarget.MaxHP;
        }
    }


}