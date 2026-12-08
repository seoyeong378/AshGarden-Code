using UnityEngine;
using UnityEngine.SceneManagement;

public class System_SceneMgr : MonoBehaviour
{

    public void LoadGameScene()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void LoadMainScene()
    {
        SceneManager.LoadScene("Main");
    }

    public void LoadSelectScene()
    {
        SceneManager.LoadScene("Select");
    }

    public void LoadPVEScene()
    {
        SceneManager.LoadScene("PVE");
    }

}