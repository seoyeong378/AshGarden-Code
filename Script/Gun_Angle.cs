using UnityEngine;

public class Gun_Angle:MonoBehaviour
{
    public Transform gunPivot;   // 총 각도 조절용
    public Vector3 normalAngle;  // 평소 각도
    public Vector3 shootAngle;   // 총쏘는 자세 각도

    Animator anim;

    private void Start()
    {
        anim = GetComponentInParent<Animator>();
    }

    private void Update()
    {
        bool bShoot =anim.GetCurrentAnimatorStateInfo(1).IsName("Shoot");

        if (bShoot)
        {
            gunPivot.localRotation = Quaternion.Euler(shootAngle);
        }
        else
        {
            gunPivot.localRotation = Quaternion.Euler(normalAngle);
        }
    }


}
