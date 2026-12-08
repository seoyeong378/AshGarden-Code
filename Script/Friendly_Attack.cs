using UnityEngine;

public class Friendly_Attack:MonoBehaviour
{
    public static Friendly_Attack Instance;
    public int Damage = 10;
    
    private void Awake()
    {
        Instance = this;
    }
    public void Fire(Bullet_Move _bm)
    {
        _bm.Init(Damage);
    }

    public void StatUP(int Stat)
    {
        Damage += Stat;
    }

}
