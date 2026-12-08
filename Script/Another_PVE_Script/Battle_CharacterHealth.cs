using UnityEngine;

public class Battle_CharacterHealth: MonoBehaviour
{

    [Header("HP")]
    public int m_imaxHp = 100;
    public int m_icurrentHp = 100;
    
    Sound sound;
    Animator anim;
    bool Death= false;
    public float MaxHP { get { return m_imaxHp; } }
    public float CurrentHP { get {return m_icurrentHp; } }


    void Awake()
    {
        m_icurrentHp = m_imaxHp;
        sound = GetComponentInParent<Sound>();
        anim = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(int damage)
    {

        if (Death)
        {
            return;
        }

        m_icurrentHp -= damage;

        if (m_icurrentHp <= 0f)
        {
            sound.Player_Die();
            Death= true;
            anim.SetBool("Death", Death);
            anim.CrossFade("Death", 0.05f, 0, 0f);
        }
    }

    public void HP_Recovery(int Stat)
    {
        m_icurrentHp += Stat;
    }

    void Die()
    {
        Debug.Log("Ä³¸¯ÅÍ »ç¸Á");
        Destroy(gameObject);
    }

    public void ResetHealth()
    {
        m_icurrentHp = m_imaxHp;
        Death = false;
        anim.SetBool("Death", false);
        anim.CrossFade("Shooting", 0.05f, 0, 0f);
    }


}
