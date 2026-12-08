using UnityEngine;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
public class Friendly_Health:MonoBehaviour
{
    [SerializeField] 
    public float knockbackPower = 3f;
    private float maxHp = 200f;

    private float currentHp;
    public bool Death { get; private set; }
    public float MaxHP { get { return maxHp; } }
    public float CurrentHP { get { return currentHp; } }
    Friendly_Move FriendlyMove;
    Animator anim;
    Friendly_Spawn friendly_Spawn;
    Sound sound;
    bool bSound;
    void Awake()
    {
        Death = false;
        currentHp = maxHp;
        anim = GetComponentInChildren<Animator>();
        FriendlyMove = GetComponent<Friendly_Move>();
        friendly_Spawn = GetComponent<Friendly_Spawn>();
        sound = GetComponentInParent<Sound>();
    }

    public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDir, GameObject Attacker)
    {
        if (Death)
        {
            // 캡슐 콜라이더 제거

            return;
        }

        currentHp -= damage;

        Debug.Log($"아군 공격! 남은 HP: {currentHp}");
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
                if (!bSound)
                {
                    sound.Friendly_Die();
                    bSound = true;
                }
                anim.SetBool("Death", true);
                anim.CrossFade("Death", 0.05f, 0, 0f);
               
            }
        }
        Vector3 offset = Random.insideUnitSphere * 5.0f;
        offset.y = 0;

        if (Attacker != null && FriendlyMove != null)
        {
            //이동
            FriendlyMove.AttackZombie(Attacker, offset);

        }
    }

    public void StatUP(int Stat)
    {
        maxHp += Stat;
       // currentHp = Mathf.Min(currentHp, maxHp);
        currentHp = maxHp;
    }

    void Die()
    {
        Debug.Log("아군 사망");
        Destroy(gameObject);
    }
}
