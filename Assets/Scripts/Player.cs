using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float shootRatio;
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private GameObject spawnPoint1;
    [SerializeField] private GameObject spawnPoint2;
    private float timer;

    private float health;
    [SerializeField] private float maxHealth=100;
    void Start()
    {
        timer = shootRatio;
        health = maxHealth;
    }

    void Update()
    {

        Movement();
        ClampMovement();
        Shoot();
        
    }


    void Movement()
    {
        float inputH = Input.GetAxisRaw("Horizontal");
        float inputV = Input.GetAxisRaw("Vertical");
        transform.Translate(new Vector2(inputH, inputV).normalized * speed * Time.deltaTime);
        
    }
    void ClampMovement()
    {
        float xClamped = Mathf.Clamp(transform.position.x, -7.7f, 7.7f);
        float yClamped = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);

        transform.position = new Vector3(xClamped, yClamped, 0);
    }


    void Shoot()
    {
        timer += 1 * Time.deltaTime;
        if (Input.GetKey(KeyCode.Space) && timer > shootRatio){
            Instantiate(shotPrefab, spawnPoint1.transform.position, Quaternion.identity);
            Instantiate(shotPrefab, spawnPoint2.transform.position, Quaternion.identity);
            timer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyShot")|| collision.gameObject.CompareTag("Enemy"))
        {
            health -= 20;
            Destroy(collision.gameObject);

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
