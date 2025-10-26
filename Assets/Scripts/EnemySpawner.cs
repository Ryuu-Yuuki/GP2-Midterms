using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Setup")]
    public GameObject enemyPrefab;
    public PlayerController playerController; 
    [Header("Spawn Rate & Distance")]
    public float spawnInterval = 3f; 
    public float spawnDistance = 20f;

    private int maxColorIndex;

    void Start()
    {
        if (enemyPrefab == null || playerController == null)
        {
            Debug.LogError("Spawner setup incomplete! Drag Enemy Prefab and Player object into the Spawner's slots.");
            enabled = false;
            return;
        }

       
        maxColorIndex = (int)PlayerController.ColorType.MaxColors;
        
       
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        
        Vector3 spawnPosition = new Vector3(
            Mathf.Cos(randomAngle) * spawnDistance,
            0.5f, // Keep enemies slightly above the ground
            Mathf.Sin(randomAngle) * spawnDistance
        );

        spawnPosition += playerController.transform.position;
        GameObject enemyGO = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        Enemy enemyScript = enemyGO.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            int randomColorIndex = Random.Range(0, maxColorIndex); 
            PlayerController.ColorType randomColor = (PlayerController.ColorType)randomColorIndex;
            enemyScript.Initialize(randomColor, playerController.colorMaterials);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (playerController != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playerController.transform.position, spawnDistance);
        }
    }
}
