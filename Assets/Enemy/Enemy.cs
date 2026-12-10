using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private GameObject spawnPoint;

    [SerializeField] private float lifeTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
        StartCoroutine(SpawnShots());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(-1, 0, 0) * speed * Time.deltaTime);
    }

    IEnumerator SpawnShots()
    {

        while(true)
        {
            Instantiate(shotPrefab, spawnPoint.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerShot"))
        {
            //health -= 20;
            Destroy(collision.gameObject);
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion,0.8f);
            Destroy(gameObject);
        }
    }
}
