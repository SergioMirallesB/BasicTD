using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Tumbleweed : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 3f;                 // Unidades por segundo hacia la derecha
    public float speedVariation = 0.3f;      // Variacion al azar al reaparecer (0 = siempre igual)

    [Header("Saltitos")]
    public float bobHeight = 0.15f;          // Altura de los rebote aprox
    public float bobFrequency = 3f;          // Rebotes por segundo aprox.

    [Header("Reaparecer")]
    public bool respawn = true;             
    public bool randomY = true;              
    public Camera cam;                       

    float radius;
    float baseY;
    float currentSpeed;
    float phase;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        radius = GetComponent<SpriteRenderer>().sprite.bounds.extents.x * transform.lossyScale.x;
        baseY = transform.position.y;
        currentSpeed = speed;
        phase = Random.value * 10f;
    }

    void Update()
    {
        // Avanzar hacia la derecha
        Vector3 pos = transform.position;
        pos.x += currentSpeed * Time.deltaTime;

        
        float bob = Mathf.Abs(Mathf.Sin(Time.time * bobFrequency + phase)) * bobHeight;
        pos.y = baseY + bob;
        transform.position = pos;

        
        float degPerSec = (currentSpeed / radius) * Mathf.Rad2Deg;
        transform.Rotate(0f, 0f, -degPerSec * Time.deltaTime);

        if (respawn) CheckRespawn();
    }

    void CheckRespawn()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector3 c = cam.transform.position;

        if (transform.position.x > c.x + halfW + radius)
        {
            float x = c.x - halfW - radius;
            if (randomY) baseY = Random.Range(c.y - halfH * 0.9f, c.y + halfH * 0.9f);

            transform.position = new Vector3(x, baseY, transform.position.z);
            currentSpeed = speed * (1f + Random.Range(-speedVariation, speedVariation));
        }
    }
}