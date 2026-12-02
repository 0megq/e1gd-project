using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class SpawnManager : MonoBehaviour
{


    [SerializeField] BaseEnemy[] enemyTypes;

    [Header("Wave formula")]
    [SerializeField] int baseEnemies = 3;
    [SerializeField] float growthPerWave = 2f;
    [SerializeField] float timeBetweenWaves = 5f;
    [SerializeField] float spawnInterval = 0.4f;
    [SerializeField] int maxAlive = 25;

    // this is so enemies dont appear in the exact same spawn point every round
    [Header("Spawn position")]
    [SerializeField] float spawnJitter = 2f;


    readonly List<BaseEnemy> alive = new List<BaseEnemy>();
    GameObject[] spawnPoints;

    public int WaveNum { get; private set; }
    public int AliveCount => CountAlive();
    public event System.Action<int> WaveStarted;

    public int totalEnemies = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        StartCoroutine(WaveLoop());

    }

    IEnumerator WaveLoop()
    {
        while (true)
        {
            WaveNum++;
            WaveStarted?.Invoke(WaveNum);

            yield return new WaitForSeconds(timeBetweenWaves);
            
            int total = EnemiesForWave(WaveNum);

            for (int i = 0; i < total; i++)
            {
                while (CountAlive() >= maxAlive) yield return null;
                SpawnOne();
                yield return new WaitForSeconds(spawnInterval);
            }

            // wait for player to clear wave
            while (CountAlive() > 0) yield return null;
        }
    }

    public int EnemiesForWave(int wave)
    {
        return baseEnemies + Mathf.RoundToInt(growthPerWave * (wave - 1));
    }

    int CountAlive()
    {
        alive.RemoveAll(e => e == null || !e.gameObject.activeInHierarchy);
        return alive.Count;
    }

    void SpawnOne()
    {
        BaseEnemy prefab = enemyTypes[Random.Range(0, enemyTypes.Length)];
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)].transform;

        Vector2 offset = Random.insideUnitCircle * spawnJitter;
        Vector3 pos = point.position + new Vector3(offset.x, 0, offset.y);

        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            pos = hit.position;

        alive.Add(Instantiate(prefab, pos, Quaternion.identity));
    }
}
