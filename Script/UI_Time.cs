using TMPro;
using UnityEngine;

public class UI_Time : MonoBehaviour
{
    public TMP_Text timerText;

    public void UpdateTime(float time)
    {


        int Minutes = Mathf.FloorToInt(time / 60f);
        int Seconds = Mathf.FloorToInt(time % 60f);

        timerText.text = $"{Minutes:00}:{Seconds:00}";
    }
}