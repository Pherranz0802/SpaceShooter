using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Vector3 direction;
    [SerializeField] private float weightImg;
    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.position;
    }

    void Update()
    {
        float space = speed * Time.time;
        //Cuánto queda de recorrido para alcanzar un ciclo?
        float rest = space % weightImg;

        transform.position = initialPosition + rest * direction;
    }
}
