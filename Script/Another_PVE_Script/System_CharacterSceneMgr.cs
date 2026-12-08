using UnityEngine;
using UnityEngine.SceneManagement;

public class System_CharacterSceneMgr: Character
{
    // 캐릭터클래스를 배틀클래스에서 쓸수있도록 연결하는 용도임
    public static System_CharacterSceneMgr Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
