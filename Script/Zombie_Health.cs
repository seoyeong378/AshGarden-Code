using Unity.VisualScripting;
using UnityEngine;


public class Zombie_Health : MonoBehaviour
{
    public int Score;

    public float maxHp = 100f;
    float currentHp;
    public bool Death { get; private set; }
    Animator anim;

    public float MaxHP { get { return maxHp; } }
    public float CurrentHP { get { return currentHp; } }
    Zombie_Move ZombieMove;
    Zombie_Spawn zombie_Spawn;

    Sound sound;
    bool bSound= false;
    void Awake()
    {
        Death = false;
        currentHp = maxHp;
        anim = GetComponentInChildren<Animator>();
        ZombieMove = GetComponent<Zombie_Move>();
        zombie_Spawn= FindAnyObjectByType<Zombie_Spawn>();
        sound = GetComponentInParent<Sound>();
    }
  

    public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDir, GameObject Attacker)
    {
        if(Death)
        {
            // 캡슐 콜라이더 제거
            return;
        }

        sound.Zombie_Damage();
        currentHp -= damage;

        //Debug.Log($"좀비 피격! 남은 HP: {currentHp}");


        if (hitDir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(-hitDir);
            transform.position += -hitDir * 0.05f; 
        }

        if (currentHp <= 0f)
        {
            Death = true;
            
            if (anim != null)
            {
                if(!bSound)
                {
                   sound.Zombie_Death();
                   bSound = true; 
                }

                anim.SetBool("Death", true);
                anim.CrossFade("Zombie_Death", 0.05f, 0, 0f);
            }
        }

        var targetTr = Attacker != null ? Attacker.transform : null;
        if (targetTr != null && ZombieMove != null)
        {
            ZombieMove.trans = targetTr;
        }


    }

    public void Die()
    {
        GetComponent<Zombie_Item>()?.Zombie_ItemDrop();
        ScoreMgr.Instance.AddScore(Score);
        Debug.Log("좀비 사망");
        zombie_Spawn.Current_ZomibeLimit_Decrease();
        Destroy(gameObject);
    }
}