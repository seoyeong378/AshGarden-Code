using UnityEngine;

public class Zombie_AttackEvent : MonoBehaviour
{
    public Zombie_AttackHitbox hitbox;
    public Zombie_Health health;

    public void EnableHitbox()
    {
        Debug.Log("Hitbox ON");
        if (hitbox != null) hitbox.EnableHitbox();
        else Debug.LogError("hitbox 참조가 비었음!");
    }

    public void DisableHitbox()
    {
        Debug.Log("Hitbox OFF");
        if (hitbox != null) hitbox.DisableHitbox();
        else Debug.LogError("hitbox 참조가 비었음!");
    }

    public void Anim_Die()
    {
        if (health != null) health.Die();
        else Debug.LogError("health 참조가 비었음!");
    }
}
