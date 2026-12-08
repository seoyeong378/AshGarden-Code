

using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class Friendly_Spawn : MonoBehaviour
{
    [Header("Friendly")]
    public GameObject Friendly;

    [System.Serializable]
    public class FriendlyEntry
    {
        public GameObject Friendlyprefab;
        public int weight = 1; // 등장 가중치
    }

    public FriendlyEntry[] FriendlyTable;
    GameObject[] Zombies;

    [Header("Setting")]
    public Transform SpawnObject;


    public void StatUP(int Stat)
    {

      

        for(int i=0; i<Stat; ++i)
        {
            // 스폰장소 주변 위치에 출현
            Vector3 offset = Random.insideUnitSphere * 10.0f;
            offset.y = 0;
            Vector3 spawnPos = SpawnObject.position + offset;

            if (!NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                Debug.LogWarning("스폰 위치 근처에 NavMesh가 없어서 스킵합니다!");
                continue;
            }
                spawnPos = hit.position;

            var prefab = PickFriendly();
            if (prefab == null)
                continue;


            var FriendlyObject = Instantiate(prefab, spawnPos, SpawnObject.rotation);
            var sound = FriendlyObject.GetComponent<Sound>();
            sound.Friendly_Spawn();

             var FS= FriendlyObject.GetComponent<Shooting>();
            if(FS != null)
               FS.bulletPool = FindAnyObjectByType<SimplePool>();

            var FriendlyMove = FriendlyObject.GetComponent<Friendly_Move>();
            if (FriendlyMove != null)
            {
                Zombies = GameObject.FindGameObjectsWithTag("Monster");
                if (Zombies.Length == 0)
                    return;
                GameObject TargetZombie = CloseZombie();

                if (TargetZombie != null)
                {
                    
                    Vector3 followOffset = Random.insideUnitSphere * 10f;
                    followOffset.y = 0;
                    FriendlyMove.trans = TargetZombie.transform;
                    FriendlyMove.offset = followOffset;
                }
            }

            var agent = FriendlyObject.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.Warp(spawnPos);
                agent.avoidancePriority = Random.Range(30, 70);
                agent.isStopped = false;
                //agent.ResetPath();
            }
        }
    }

    private GameObject PickFriendly()
    {
        if (FriendlyTable == null || FriendlyTable.Length == 0)
            return Friendly;

        int totalWeight = 0;
        foreach (var entry in FriendlyTable)
        {
            if (entry == null || entry.Friendlyprefab == null)
                continue;

            totalWeight += Mathf.Max(0, entry.weight);
        }

        if (totalWeight <= 0)
            return Friendly;


        int r = Random.Range(0, totalWeight);


        foreach (var entry in FriendlyTable)
        {
            if (entry == null || entry.Friendlyprefab == null)
                continue;

            int w = Mathf.Max(0, entry.weight);
            r -= w;

            if (r < 0)
                return entry.Friendlyprefab;
        }
        return FriendlyTable[0].Friendlyprefab != null ? FriendlyTable[0].Friendlyprefab : Friendly;

    }

    GameObject CloseZombie()
    {
        GameObject closest = null;
        float minSqrDistance = float.MaxValue;

        foreach (GameObject m in Zombies)
        {
            Vector3 diff = m.transform.position - transform.position;
            diff.y = 0f;

            float ZombiesqrDist = diff.sqrMagnitude; //거리재기

            if (ZombiesqrDist < minSqrDistance)
            {
                minSqrDistance = ZombiesqrDist;
                closest = m;
            }
        }
        return closest;
    }
}