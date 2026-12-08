using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{
    [Header("Bullet")]
    public Transform muzzle;
    public float m_fSpeed = 0.2f;
    public SimplePool bulletPool;

    [Header("Character")]
    public bool m_bShooting;
    Coroutine fireRoutine;

    Player_Attack PlayerAttack;
    Friendly_Attack FriendlyAttack;

   
    public enum ATTACKER_TYPE { PLAYER, FRIENDLY }
    public ATTACKER_TYPE AttackerType;


    public void Awake()
    {
        PlayerAttack = GetComponent<Player_Attack>();
        FriendlyAttack = GetComponent<Friendly_Attack>();
    }

    void Start()
    {
        if (bulletPool == null)
        {
            bulletPool = FindAnyObjectByType<SimplePool>();

        }
    }

    public bool Set_Shooting
    { 
        set{
                m_bShooting = value;

            if (m_bShooting)
            {
                StartShooting();

                if (gameObject.CompareTag("Player"))
                {
                    Sound sound;
                    sound = GetComponent<Sound>();
                    sound.Player_Shooting();
                }
                else if (gameObject.CompareTag("Friendly"))
                {
                    Sound sound;
                    sound = GetComponentInParent<Sound>();
                    sound.Friendly_Shooting();
                }

            }

            else
            {
                StopShooting();
            }
           } 
    }


   

    void StartShooting()
    {
        if (fireRoutine == null)
            fireRoutine = StartCoroutine(ShootingLoop());
    }

    void StopShooting()
    {
        if (fireRoutine != null)
        {
            StopCoroutine(fireRoutine);
            fireRoutine = null;
        }
    }

    public IEnumerator ShootingLoop()
    {
        if (muzzle == null)
        {
            Debug.LogError("muzzle(총구 Transform)이 비어있음!");
            yield break;
        }
        if (bulletPool == null)
        {
            Debug.LogError("bulletPool이 비어있음!");
            yield break;
        }

        while (true)
        {
            var bulletObj = bulletPool.Get(muzzle.position, muzzle.rotation);
            if (bulletObj == null)
            {
                Debug.LogError("bulletPool.Get()이 null을 반환함!");
                yield break;
            }

            var bm = bulletObj.GetComponent<Bullet_Move>();
            if (bm != null)
            {
                bm.Attacker = gameObject;
                bm.pool = bulletPool;
                if(AttackerType == ATTACKER_TYPE.PLAYER)
                     PlayerAttack.Fire(bm);
                else if (AttackerType == ATTACKER_TYPE.FRIENDLY)
                    FriendlyAttack.Fire(bm);
            }
            else
            {
                Debug.LogError("Bullet prefab에 Bullet_Move가 없음!");
            }

            yield return new WaitForSeconds(m_fSpeed);
        }
    }


}