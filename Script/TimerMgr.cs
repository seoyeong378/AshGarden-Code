using UnityEngine;

public class TimerMgr : MonoBehaviour
{
    public static TimerMgr Instance;

    public float totalTime;   //제한시간
    float timeRemaining;
    bool isplaying = true;
    UI_Time UITime;

    public float TimeRemaining
    {
        get { return timeRemaining; }
    }

    public float TotalTime
    {
        get { return totalTime; }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else 
            Destroy(gameObject);

            UITime = FindAnyObjectByType<UI_Time>();
    }

    void Start()
    {
        timeRemaining = totalTime;
        if (UITime != null)
            UITime.UpdateTime(timeRemaining);
    }

    void Update()
    {
        if (!isplaying)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isplaying = false;
            OnTimeOver();
        }

        if (UITime != null)
            UITime.UpdateTime(timeRemaining);
    }

    void OnTimeOver()
    {
        Debug.Log("시간 종료!");
        int ItemTargetNumber = ItemMgr.Instance.Get_TatgetItemNumber;
        int CurrentItemNumber = ItemMgr.Instance.Get_CurrentItem;

        if (ItemTargetNumber == 0)
            return;

        if (CurrentItemNumber >= ItemTargetNumber)
            Game_Ending.Instance.GameClear();
        else
            Game_Ending.Instance.GameOver();
        
    }


    public void ResetTimer()
    {
        timeRemaining = totalTime;
        isplaying = true;

        if (UITime != null)
        {
            UITime.UpdateTime(timeRemaining);
        }
    }

}
