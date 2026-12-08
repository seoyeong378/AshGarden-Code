using UnityEngine;
using UnityEngine.UI;

public class UI_TimeGauge : MonoBehaviour
{
    public Image fillImage;

    void Update()
    {
        if (TimerMgr.Instance == null)
            return;

        fillImage.fillAmount = (float)TimerMgr.Instance.TimeRemaining/ TimerMgr.Instance.TotalTime;
    }

    
}
