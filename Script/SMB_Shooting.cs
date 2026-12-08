using UnityEngine;

public class SMB_Shooting : StateMachineBehaviour
{
    public float BulletInterval = 2.5f; // 연사 간격(초)
    private float timer;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer = 0f;

        // Shooting 스테이트에 들어오자마자 1발 쏘고 싶으면:
        var shooter = animator.GetComponent<Shooting>();
        if (shooter != null)
            shooter.ShootingLoop();
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;

        if (timer >= BulletInterval)
        {
            timer -= BulletInterval;

            var shooter = animator.GetComponent<Shooting>();
            if (shooter != null)
                shooter.ShootingLoop();
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
    }
}