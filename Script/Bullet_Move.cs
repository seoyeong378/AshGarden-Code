using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static Bullet_Move;

public class Bullet_Move : MonoBehaviour
{
    public float m_fSpeed = 20f;
    public float lifeTime = 3f;

    [Header("Hit Effect")]
    public GameObject hitEffectPrefab;
    public float hitEffectLife = 1f;

    Coroutine lifeRoutine;
    public SimplePool pool;

    Transform tr;
    Rigidbody rb;
    public GameObject Attacker; //플레이어나 아군
    int Damage;
    public void Init( int _Damage)
    {
        Damage = _Damage;
    }


    void Awake()
    {
        tr = transform;
        rb = GetComponent<Rigidbody>();
 
    }

    void OnEnable()
    {
        if (lifeRoutine != null) 
            StopCoroutine(lifeRoutine);
        lifeRoutine = StartCoroutine(LifeTimer());
    }

    void FixedUpdate()
    {
        if (rb != null)
            rb.MovePosition(rb.position + tr.forward * m_fSpeed * Time.fixedDeltaTime);
        else
            tr.Translate(Vector3.forward * m_fSpeed * Time.fixedDeltaTime);
    }

    IEnumerator LifeTimer()
    {
        yield return new WaitForSeconds(lifeTime);
        ReturnToPool();
    }

    void OnTriggerEnter(Collider other)
    {
      
        // 자기 자신 / 다른 총알 무시
        if (other.gameObject.layer == LayerMask.NameToLayer("Bullet"))
            return;

        // 플레이어 무시
        if (other.CompareTag("Player"))
            return;

        var zombie = other.GetComponentInParent<Zombie_Health>();

        if (zombie != null)
        {
            Vector3 hitPoint = other.ClosestPoint(tr.position);
            Vector3 hitDir = tr.forward;
            zombie.TakeDamage(Damage, hitPoint, hitDir, Attacker);


            if (!zombie.Death)
            {
                SpawnHitEffect(hitPoint, hitDir);
                ReturnToPool();
                return;

            }
        }

        if (other.CompareTag("Terrain"))
        {
            Vector3 hitPoint = other.ClosestPoint(tr.position);
            Vector3 hitDir = tr.forward;

            SpawnHitEffect(hitPoint, hitDir);
            ReturnToPool();
        }
    }

    void SpawnHitEffect(Vector3 pos, Vector3 dir)
    {
        if (!hitEffectPrefab) 
            return;

        Quaternion rot = (dir.sqrMagnitude > 0.0001f) ? Quaternion.LookRotation(dir) : Quaternion.identity;
        var fx = Instantiate(hitEffectPrefab, pos, rot);
        Destroy(fx, hitEffectLife);
    }

    void ReturnToPool()
    {
        if (lifeRoutine != null) StopCoroutine(lifeRoutine);

        if (pool != null) pool.Release(gameObject);
        else gameObject.SetActive(false);
    }
}