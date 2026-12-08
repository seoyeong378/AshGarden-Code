using UnityEngine;

public class EffectMgr: MonoBehaviour
{
    static public EffectMgr Instance;
    Sound sound;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
       
        sound = GetComponentInParent<Sound>();
       
    }

    public void ExplosionEffect(Vector3 pos, GameObject EffectPrefab, float EffectLife)
    {
        if (!EffectPrefab)
            return;

        sound.Etc_Explosion();
        Quaternion rot = Quaternion.identity;
        var fx = Instantiate(EffectPrefab, pos, rot);
        Destroy(fx, EffectLife);
    }


}
