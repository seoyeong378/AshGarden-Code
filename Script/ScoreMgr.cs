using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;

//Á¡¼ö °è»ê
public class ScoreMgr : MonoBehaviour 
{
    public static ScoreMgr Instance; //½Ì±ÛÅæ

    private int m_iScore;
  
    public int Get_Score {  get { return m_iScore; } }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);

        }

        else
        {
            Destroy(gameObject);
        }

    }

    public void AddScore(int value)
    {
        m_iScore += value;
        UI_Score.Instance.UpdateScore(m_iScore);
    }

    public void RemoveScore(int value)
    {
        m_iScore -= value;

        if (m_iScore < 0)
            m_iScore = 0;

        if (UI_Score.Instance != null)
            UI_Score.Instance.UpdateScore(m_iScore);
    }


}


