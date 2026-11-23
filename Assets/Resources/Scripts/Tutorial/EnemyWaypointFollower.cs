using UnityEngine;

public class EnemyWaypointFollower : MonoBehaviour
{
    [Header("Puntos de ruta en orden")]
    public Transform[] waypoints;

    [Header("Movimiento y vida")]
    public float moveSpeed = 2.5f;
    public int maxHealth = 50;
    public bool destroyAtEnd = true;

    private int currentIndex = 0;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0 || currentIndex >= waypoints.Length)
            return;

        Transform target = waypoints[currentIndex];
        if (target == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
        {
            currentIndex++;

            if (currentIndex >= waypoints.Length && destroyAtEnd)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}