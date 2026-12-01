using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab1; 
    public GameObject enemyPrefab2;
    public int enemyCount1 = 0;
    public int enemyCount2 = 10;
    public float spawnInterval = 2f;
    public float spawnRadius1 = 5f;
    public float spawnRadius2 = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnEnemy", 0f, spawnInterval);
    }

    // Update is called once per frame
    void SpawnEnemy()
    {
        int enemyType = Random.Range(0, 2);
        if (enemyType == 0)
        {
            if (enemyCount1 > 0)
        {
            Vector3 spawn=transform.position + Random.insideUnitSphere * spawnRadius1;
            Instantiate(enemyPrefab1, spawn, Quaternion.identity);
            enemyCount1--;
        }
        }
        else if (enemyType == 1)
        {
            if (enemyCount2 > 0)
            {
                Vector3 spawn=transform.position + Random.insideUnitSphere * spawnRadius2;
                Instantiate(enemyPrefab2, spawn, Quaternion.identity);
                enemyCount2--;
            }
        }
        
    }
}
