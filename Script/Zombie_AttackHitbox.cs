using UnityEngine;

public class Zombie_AttackHitbox : MonoBehaviour
{
    public float damage = 10f;
    public float cooldown = 1f;  // 연타 방지

    float nextTime;
    Transform zombieRoot;

    public Collider col;

    Sound Sound;
    void Awake()
    {
        zombieRoot = transform.root;
        col = GetComponentInChildren<BoxCollider>();
        col.enabled = false;

        Sound = GetComponentInParent<Sound>();
    }

    public void EnableHitbox() => col.enabled = true;
    public void DisableHitbox() => col.enabled = false;


    void OnTriggerStay(Collider other)
    {
        if (Time.time < nextTime)
            return;

        //Debug.Log("[HITBOX] touching: " + other.name);
        Sound.Zombie_Attack();

        var player = other.GetComponentInParent<Player_Health>();
        if (player != null)
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);

            Vector3 hitDir = (other.transform.position - zombieRoot.position);
            hitDir.y = 0f;
            hitDir = hitDir.sqrMagnitude > 0.0001f ? hitDir.normalized : Vector3.forward;

            player.TakeDamage(damage, hitPoint, hitDir);

            nextTime = Time.time + cooldown;
        }

        var Bunker = other.GetComponentInParent<Bunker_Health>();
        if(Bunker != null)
        {
            Bunker.TakeDamage(damage);
            nextTime = Time.time + cooldown;
        }

        var Friendly = other.GetComponentInParent<Friendly_Health>();
        if (Friendly != null)
        {
            Vector3 hitPoint = other.ClosestPoint(transform.position);

            Vector3 hitDir = (other.transform.position - zombieRoot.position);
            hitDir.y = 0f;
            hitDir = hitDir.sqrMagnitude > 0.0001f ? hitDir.normalized : Vector3.forward;
            Friendly.TakeDamage(damage, hitPoint, hitDir, gameObject);

            nextTime = Time.time + cooldown;
        }

    }

}
