using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public Transform[] spawnPoints;

    public float spawnDelay = 2f;

    public static EnemySpawner instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        int randomIndex =
            Random.Range(0, spawnPoints.Length);

        Instantiate(
            enemyPrefab,
            spawnPoints[randomIndex].position,
            Quaternion.identity
        );
    }

    public void SpawnEnemyWithDelay()
    {
        Invoke(nameof(SpawnEnemy), spawnDelay);
    }
}