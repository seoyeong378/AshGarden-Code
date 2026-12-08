using UnityEngine;

public class Player_Health : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    public float knockbackPower = 3f;
    private float maxHp = 150f;
    private float currentHp;
    Sound sound;
    Animator anim;
    bool Death= false;
    public float MaxHP { get { return maxHp; } }
    public float CurrentHP { get {return currentHp; } }


    void Awake()
    {
        currentHp = maxHp;
        rb = GetComponent<Rigidbody>();
        sound = GetComponentInParent<Sound>();
        anim = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDir)
    {

        if (Death)
        {
            // 캡슐 콜라이더 제거

            return;
        }



        currentHp -= damage;

        sound.Player_Damage();

        Debug.Log($"플레이어 공격! 남은 HP: {currentHp}");
        if (hitDir != Vector3.zero)
        { 
            rb.rotation = Quaternion.LookRotation(-hitDir);
            rb.AddForce(-hitDir * knockbackPower, ForceMode.Impulse);
        }

        if (currentHp <= 0f)
        {
            sound.Player_Die();
            Death= true;
            anim.SetBool("Death", Death);
            anim.CrossFade("Death", 0.05f, 0, 0f);
           
        }
    }

    public void StatUP(int Stat)
    {
        maxHp += Stat;
        //currentHp = Mathf.Min(currentHp, maxHp);
        currentHp = maxHp;


    }

    void Die()
    {
        Game_Ending.Instance.GameOver();
        Debug.Log("플레이어 사망");
        //Destroy(gameObject);
    }

    public void ResetHealth()
    {
        currentHp = maxHp;
        Death = false;
        anim.SetBool("Death", false);
        anim.CrossFade("Shooting", 0.05f, 0, 0f);
    }
}
