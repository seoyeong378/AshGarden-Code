using System.Collections.Generic;
using UnityEngine;

public class SimplePool : MonoBehaviour
{
    public GameObject prefab;
    public int prewarmCount = 100;

    Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
      
        for (int i = 0; i < prewarmCount; i++)
        {
            var obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get(Vector3 pos, Quaternion rot)
    {
        GameObject obj = (pool.Count > 0) ? pool.Dequeue() : Instantiate(prefab, transform);
        obj.transform.SetPositionAndRotation(pos, rot);
        obj.SetActive(true);
        return obj;
    }

    public void Release(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        pool.Enqueue(obj);
    }

}