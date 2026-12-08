using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEditor.PlayerSettings;

public class Bunker_Health : MonoBehaviour
{
    float maxHp = 5000f;
    float currentHp;
    public bool Death { get; private set; }

    public float MaxHP { get { return maxHp; } }
    public float CurrentHP { get { return currentHp; } }

    [Header("Effect")]
    public GameObject EffectPrefab;
    public float EffectLife = 1f;

    void Awake()
    {
        Death = false;
        currentHp = maxHp;
    }

    public void TakeDamage(float damage)
    {
        if (Death)
        {
            // 캡슐 콜라이더 제거

            return;
        }

        currentHp -= damage;

        Debug.Log($"거점 피격! 남은 HP: {currentHp}");

        if (currentHp <= 0f)
        {
            ItemMgr.Instance.ResetItem();
            Death = true;
            EffectMgr.Instance.ExplosionEffect(gameObject.transform.position, EffectPrefab, EffectLife);
            Die();
        }
    }


    public void Die()
    {
   
        Debug.Log("거점 파괴");
        //Destroy(gameObject);
        gameObject.SetActive(false);
    }

    public void ResetHealth()
    {
        currentHp = maxHp;
        Death = false;
    }
}
