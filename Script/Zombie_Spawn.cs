using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class Zombie_Spawn : MonoBehaviour
{
    [Header("Zombie")]
    public GameObject Zombie;

    [System.Serializable]
    public class ZombieEntry
    {
        public GameObject Zombieprefab;
        public int weight = 1;
    }

    public ZombieEntry[] ZombieTable;

    [Header("Setting")]
    public int m_ZombieNumber = 3;
    public float m_fSpawnSpeed = 60f;
    public float m_fSpawnInterval = 2f;
    public Transform SpawnObject;

    Coroutine SpawnRoutine;

    private int ZombieLimit = 50;
    private int current_ZombieLimit = 0;

    public void Current_ZomibeLimit_Decrease()
    {
        current_ZombieLimit--;

        if (current_ZombieLimit < 0)
            current_ZombieLimit = 0;
    }

    private void Update()
    {
        if (SpawnObject == null || TimerMgr.Instance == null)
            return;

        bool canSpawn = TimerMgr.Instance.TimeRemaining > 0f;

        if (canSpawn)
        {
            if (SpawnRoutine == null)
            {
                SpawnRoutine = StartCoroutine(ZombieLoop());
            }
        }
        else
        {
            StopSpawn();
        }
    }

    public void StopSpawn()
    {
        if (SpawnRoutine != null)
        {
            StopCoroutine(SpawnRoutine);
            SpawnRoutine = null;
        }
    }

    public void ResetSpawn()
    {
        StopSpawn();
        current_ZombieLimit = 0;
    }

    IEnumerator ZombieLoop()
    {
        while (true)
        {
            for (int i = 0; i < m_ZombieNumber; ++i)
            {
                if (current_ZombieLimit >= ZombieLimit)
                    break;

                Vector3 offset = Random.insideUnitSphere * 10.0f;
                offset.y = 0f;
                Vector3 spawnPos = SpawnObject.position + offset;

                if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                    spawnPos = hit.position;

                var prefab = PickZombie();
                if (prefab == null)
                    continue;

                var zombieObject = Instantiate(prefab, spawnPos, SpawnObject.rotation);
                current_ZombieLimit++;

                var sound = zombieObject.GetComponent<Sound>();
                if (sound != null)
                    sound.Zombie_Spawn();

                var zombieMove = zombieObject.GetComponent<Zombie_Move>();
                if (zombieMove != null)
                {
                    bool choice = Random.value < 0.5f;
                    GameObject targetObj = choice
                        ? GameObject.FindGameObjectWithTag("Player")
                        : GameObject.FindGameObjectWithTag("BunkerTarget");

                    if (targetObj != null)
                        zombieMove.trans = targetObj.transform;
                }

                var agent = zombieObject.GetComponent<NavMeshAgent>();

                if (agent == null)
                {
                    Destroy(zombieObject);
                    continue;
                }

                if (!agent.isOnNavMesh)
                {
                    Destroy(zombieObject);
                    continue;
                }

                agent.avoidancePriority = Random.Range(30, 70);
                agent.isStopped = false;
                agent.ResetPath();

                if (i < m_ZombieNumber - 1)
                    yield return new WaitForSeconds(m_fSpawnInterval);
            }

            yield return new WaitForSeconds(m_fSpawnSpeed);
        }
    }

    GameObject PickZombie()
    {
        if (ZombieTable == null || ZombieTable.Length == 0)
            return Zombie;

        int totalWeight = 0;

        foreach (var entry in ZombieTable)
        {
            if (entry == null || entry.Zombieprefab == null)
                continue;

            totalWeight += Mathf.Max(0, entry.weight);
        }

        if (totalWeight <= 0)
            return Zombie;

        int r = Random.Range(0, totalWeight);

        foreach (var entry in ZombieTable)
        {
            if (entry == null || entry.Zombieprefab == null)
                continue;

            int w = Mathf.Max(0, entry.weight);
            r -= w;

            if (r < 0)
                return entry.Zombieprefab;
        }

        return ZombieTable[0].Zombieprefab != null ? ZombieTable[0].Zombieprefab : Zombie;
    }
}