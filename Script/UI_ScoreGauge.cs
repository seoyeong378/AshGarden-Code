using UnityEngine;
using UnityEngine.UI;

public class UI_ScoreGauge : MonoBehaviour
{
    public Image fillImage;
    public int maxScore = 100;
    void Update()
    {
        if (UI_Score.Instance == null) 
            return;

        fillImage.fillAmount =  (float)UI_Score.Instance.CurrentScore / maxScore;
    }
}
