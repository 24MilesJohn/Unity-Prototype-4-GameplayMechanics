using UnityEngine;

public class SpawnManger : MonoBehaviour
{
    public GameObject Enemy;
    public float spawnRange = 9f;
    private int enemyCount;
    private int enemyWave = 1;
    public GameObject powerupPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(enemyWave);
        Instantiate(powerupPrefab, GenerateRandomPosition(), powerupPrefab.transform.rotation);
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(Enemy, GenerateRandomPosition(), transform.rotation);
        }
    }
    // Update is called once per frame
    void Update()
    {
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;
        if (enemyCount == 0)
        {
            enemyWave++;
            SpawnEnemyWave(enemyWave);
            Instantiate(powerupPrefab, GenerateRandomPosition(), powerupPrefab.transform.rotation);

        }
    }
    private Vector3 GenerateRandomPosition()
    {
        float spawnRangeX = Random.Range(-spawnRange, spawnRange);
        float spawnRangeZ = Random.Range(-spawnRange, spawnRange);
        return new Vector3(spawnRangeX, 0, spawnRangeZ);
    }
}
