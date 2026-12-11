using System.Collections;
using TMPro;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private GameObject healthPowerUpPrefab;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnearEnemigos());
    }

    
    IEnumerator SpawnearEnemigos()
    {
        while (true)
        {
            Vector3 randomPoint = new Vector3(transform.position.x, Random.Range(-4.5f, 4.5f), transform.position.z);
            GameObject newSpawnedObject = enemyPrefab;
            if (Random.Range(0, 101) > 70) newSpawnedObject = asteroidPrefab;
            if (Random.Range(0, 101) > 80) newSpawnedObject = healthPowerUpPrefab;
            Instantiate(newSpawnedObject, randomPoint, Quaternion.identity);
            yield return new WaitForSeconds(1.5f);
        }
    }
}
