using UnityEngine;
using System.Collections;
public class Zombie_Item: MonoBehaviour
{
    [Header("Drop Spawn")]
    GameObject Item;
    private int m_iRadom;
    public GameObject m_ItemObject;
    private float m_fItemLifeTime = 20f;

    [Header("Drop Effect")]
    public GameObject DropEffectPrefab;
    public float DropEffectLife = 1f;

    private Zombie_Move m_ZombieMove;

    Sound sound;
    private void Awake()
    {
        sound = GetComponentInParent<Sound>();
    }
    private void Start()
    {
        m_iRadom = Random.Range(1, 10);
        m_ZombieMove = GetComponentInParent<Zombie_Move>();
    }


    public void Zombie_ItemDrop()
    {

        if (m_iRadom >= 5)
            return;

        if (!m_ZombieMove)
        {
            return;
        }

        var ItemPos = m_ZombieMove.transform.position;
        SpawnDropEffect(ItemPos);

        if (sound != null)
        sound.Zombie_Item(ItemPos);
        Item = Instantiate(m_ItemObject, ItemPos, Quaternion.identity);
       
        Destroy(Item, m_fItemLifeTime);
        //Debug.Log("좀비가 아이템을 드랍했습니다!");

       

    }

   public void SpawnDropEffect(Vector3 pos)
    {

        if (!DropEffectPrefab)
            return;

        Quaternion rot = Quaternion.identity;
        var fx = Instantiate(DropEffectPrefab, pos, rot);
        Destroy(fx, DropEffectLife);
    }
}
