using UnityEngine;
using UnityEngine.AI;

public class Zombie_Move : MonoBehaviour
{
    public Transform trans;          // 스폰에서 넣어줄 목표(플레이어 or 벙커)
    NavMeshAgent agent;
    Animator anim;
    Zombie_Health _Zombie_Health;

    bool walkRandomizedOnce = false;

    Sound sound;
    

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        _Zombie_Health = GetComponent<Zombie_Health>();
        anim.speed = Random.Range(0.9f, 1.1f);
        agent.speed = Random.Range(1f, 1.5f);
        sound = GetComponentInParent<Sound>();
    }

    void Update()
    {

        if (_Zombie_Health != null && _Zombie_Health.Death)
        {
            agent.isStopped = true;
            agent.ResetPath();
            return;
        }

        if (trans == null || agent == null) 
            return;

        agent.SetDestination(trans.position);

        float speed = agent.velocity.magnitude;
        bool movingNow = speed >= 0.1f;

        if (!walkRandomizedOnce && movingNow)
        {
            sound.Zombie_Work();
            anim.Play("Walk", 0, Random.value);
            walkRandomizedOnce = true;
        }
        if (!movingNow) 
            walkRandomizedOnce = false;

        anim.SetBool("m_bMoving", movingNow);
    }
}