using UnityEngine;

public class Player_Attack: MonoBehaviour
{
    public static Player_Attack Instance;
    public int Damage=10;
    Bullet_Move Bullet;
    private void Awake()
    {
        Instance = this;
    }

    public void Fire(Bullet_Move _bm)
    {
        _bm.Init(Damage);
    }


    public void StatUP(int value)
    {
        Damage += value;
    }
}
