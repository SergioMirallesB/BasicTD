using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SimpleProjectile : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 25;
    public float lifeTime = 4f;

    private Transform target;

    public void SetTarget(Transform newTarget, int dmg = 25, float spd = 8f)
    {
        target = newTarget;
        damage = dmg;
        speed = spd;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 direction = (target.position - transform.position).normalized;
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyWaypointFollower enemy = other.GetComponent<EnemyWaypointFollower>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}