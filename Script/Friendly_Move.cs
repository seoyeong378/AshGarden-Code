using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;
public class Friendly_Move : MonoBehaviour
{
    [Header("Move")]
    public Transform trans;  //스폰에서 목표 넣어줌
    public Vector3 offset;
    NavMeshAgent agent;
    Animator anim;
    Friendly_Health _Friendly_Health;

    bool walkRandomizedOnce = false;
    bool movingNow;
    GameObject[] monsters;

   [Header("Shooting")]
    Shooting Shooting;
    public float stopShootRange = 10f;
    public float MoveRange = 15f;

    [Header("Aim")]
    public Transform muzzle;
    public float turnSpeed = 12f;

    Vector3 AttackerPos;
    bool m_bAttacker = false; 

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        Shooting = gameObject.GetComponent<Shooting>();
        _Friendly_Health = GetComponent<Friendly_Health>();
        anim.speed = Random.Range(0.9f, 1.1f);
    }

    void Update()
    {
        if (_Friendly_Health != null && _Friendly_Health.Death)
        {
            agent.isStopped = true;
            agent.ResetPath();
            return;
        }

        if (agent == null)
            return;


        if(m_bAttacker)
        {
            agent.SetDestination(AttackerPos);
            agent.avoidancePriority = Random.Range(50, 80);
            agent.isStopped = false;
            agent.updateRotation = true;
        }


        if (trans == null)
        {
            //거리 내에 있는 좀비를 검색하여 가까운 좀비를 타겟팅하기?
            monsters = GameObject.FindGameObjectsWithTag("Monster");
            if (monsters.Length == 0)
                return;
            GameObject TargetZombie = CloseZombie();

            if (TargetZombie != null)
            {
                offset = Random.insideUnitSphere * 5.5f;
                offset.y = 0;
                trans = TargetZombie.transform;
                Vector3 targetPos = trans.position + offset;
                agent.SetDestination(targetPos);
                agent.avoidancePriority = Random.Range(50, 80);
                agent.isStopped = false;
                agent.updateRotation = true;

            }
        }

        float sqrDist;
        {
            Vector3 d = (trans.position + offset) - transform.position;
            d.y = 0f;
            sqrDist = d.sqrMagnitude; //거리의 제곱
        }
        bool inStop = sqrDist <= stopShootRange * stopShootRange;

        if (inStop)
        {
            //범위 내라면 이동X
            agent.isStopped = true;
            Target();
            anim.SetBool("m_bMoving", false);
            Shooting.Set_Shooting = true;
        }
        else
        {

            // 이동 및 애니메이션 
            Vector3 targetPos = trans.position + offset;
            agent.isStopped = false;
            agent.SetDestination(targetPos);

            float speed = agent.velocity.magnitude;
            movingNow = speed > 0.1f;

            if (!walkRandomizedOnce && movingNow)
            {
                Sound sound;
                sound = GetComponentInParent<Sound>();
                //sound.Friendly_Work();
                sound.Friendly_Shooting();
                anim.SetTrigger("Shoot");

                Shooting.Set_Shooting = true;
                walkRandomizedOnce = true;
            }
            if (!movingNow)
            {
                Target();
                Shooting.Set_Shooting = true;
                walkRandomizedOnce = false;

            }

            anim.SetBool("m_bMoving", movingNow);
        }

    }

    void Target()
    {
        if (trans == null)
            return;

        Vector3 dir = trans.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) 
            return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
    }

    GameObject CloseZombie()
    {
        GameObject closest = null;
        float minSqrDistance = float.MaxValue;

        foreach (GameObject m in monsters)
        {
            Vector3 diff = m.transform.position - transform.position;
            diff.y = 0f;

            float ZombiesqrDist = diff.sqrMagnitude; //거리재기

            if (ZombiesqrDist < minSqrDistance)
            {
                minSqrDistance = ZombiesqrDist;
                closest = m;
            }
        }
        return closest;
    }

    public void AttackZombie(GameObject _Attacker,Vector3 _Offset)
    {
        AttackerPos = _Attacker.transform.position + _Offset;
        m_bAttacker = true;
    }

}