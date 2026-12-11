using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float shootRatio;
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shoot;
    [SerializeField] private GameObject cameraObject;
    [SerializeField] private GameOver gameOver;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private AudioSource loseHealthSound;
    //private Coroutine shakeCam;
    //private bool hasToShake;
    //[SerializeField] private InputActionReference move;

    private float timer;

    public float health;
    private bool mustShoot;
    public float maxHealth=100;

    void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();
        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
        
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        mustShoot = true;
    }

    void Start()
    {
        timer = shootRatio;
        health = maxHealth;
        mustShoot = false;
        healthBarFill.fillAmount = health / maxHealth;
        //hasToShake = false;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }
    void Update()
    {

        
        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
        timer += 1 * Time.deltaTime;
        if (mustShoot && timer > shootRatio)
        {
            Instantiate(shotPrefab, spawnPoint1.position, Quaternion.identity);
            Instantiate(shotPrefab, spawnPoint2.position, Quaternion.identity);
            timer = 0;
            mustShoot=false;
        }
        
    }


   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyShot")|| collision.gameObject.CompareTag("Enemy"))
        {
            health -= 20;
            Destroy(collision.gameObject);
            loseHealthSound.Play();
            StartCoroutine(ShakeCamera());

        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            health -= 40;
            loseHealthSound.Play();
            StartCoroutine(ShakeCamera());
        }
        
        if (collision.gameObject.CompareTag("Powerup"))
        {
            collision.gameObject.GetComponent<PowerUp>().GiveEffect(this);
        }
        ManageHealthBar();
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;
    }

    private IEnumerator ShakeCamera()
    {
        float strength = 4f;
        
        
        for(int i= 0; i < 4;i++)
        {
            float randomX = UnityEngine.Random.value - 0.5f;
            float randomY = UnityEngine.Random.value - 0.5f;
            float randomZ = UnityEngine.Random.value - 0.5f;

            cameraObject.transform.localEulerAngles = new Vector3(randomX, randomY, randomZ) * strength;
            yield return new WaitForSeconds(0.05f);
        }
        cameraObject.transform.rotation = Quaternion.identity;
    }

    
     void ManageHealthBar()
    {
        healthBarFill.fillAmount = health / maxHealth;
        
        if (health <= 0)
        {
            
            cameraObject.transform.rotation = Quaternion.identity;
            gameOver.ShowScreen();
            Destroy(gameObject);
        }
    }
}
