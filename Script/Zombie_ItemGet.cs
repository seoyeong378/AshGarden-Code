using UnityEngine;
using static UnityEditor.Progress;

public class Zombie_ItemGet:MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ItemMgr.Instance.AddItem(1);
            Sound sound;
            sound = other.GetComponent<Sound>();
            sound.Player_ItemGet();
            Debug.Log("æ∆¿Ã≈€ 1∞≥ »πµÊ!");
            Destroy(gameObject);
        }
    }
}
