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
        /*shoot.action.performed += OnShoot;
        shoot.action.canceled += OnShoot;*/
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

        /*Movement();
        ClampMovement();
        Shoot();*/
        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
        timer += 1 * Time.deltaTime;
        if (mustShoot && timer > shootRatio)
        {
            Instantiate(shotPrefab, spawnPoint1.position, Quaternion.identity);
            Instantiate(shotPrefab, spawnPoint2.position, Quaternion.identity);
            timer = 0;
            mustShoot=false;
        }
        //if (!hasToShake && shakeCam!=null) StopCoroutine(shakeCam);
    }


   /* void Movement()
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
   */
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
        
        //strength = Mathf.SmoothDamp(strength, 0f, ref strengthVelocity, 2);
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

    /*private IEnumerator ShookCameraCoroutine()
    {
        hasToShake = true;
        ShakeCamera();
        yield return new WaitForSeconds(1.2f);
        hasToShake = false;

    }*/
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
