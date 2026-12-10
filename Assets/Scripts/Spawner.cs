using System.Collections;
using TMPro;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private GameObject healthPowerUpPrefab;
    //[SerializeField] private TextMeshProUGUI waveText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnearEnemigos());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnearEnemigos()
    {

        /*for (int i = 0; i < 5; i++)//Niveles
        {
            for (int j = 0; j < 3; j++)//Oleadas
            {
                waveText.text = "Nivel " + (i + 1) + " - " + "Oleada " + (j + 1);
                yield return new WaitForSeconds(2f);
                waveText.text = "";
                for (int k = 0; k < 10; k++)//Enemigos
                {
                    Vector3 randomPoint = new Vector3(transform.position.x, Random.Range(-4.5f, 4.5f), transform.position.z);
                    Instantiate(enemyPrefab, randomPoint, Quaternion.identity);
                    yield return new WaitForSeconds(1.5f);
                }
                yield return new WaitForSeconds(2f);
            }
            yield return new WaitForSeconds(3f);
        }
        */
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
