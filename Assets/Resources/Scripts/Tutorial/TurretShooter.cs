using UnityEngine;

public class TurretShooter : MonoBehaviour
{
    [Header("Combate")]
    public float range = 4f;
    public float fireCooldown = 0.8f;
    public int damage = 25;
    public float projectileSpeed = 8f;

    [Header("Proyectil (opcional)")]
    public SimpleProjectile projectilePrefab;
    public Sprite projectileSprite;

    [Header("Rotación hacia el objetivo")]
    public bool rotateTowardsTarget = true;

    private float fireTimer = 0f;

    private void Update()
    {
        fireTimer -= Time.deltaTime;

        Transform target = FindNearestEnemyInRange();
        if (target == null) return;

        if (rotateTowardsTarget)
        {
            Vector2 dir = target.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        if (fireTimer <= 0f)
        {
            ShootAt(target);
            fireTimer = fireCooldown;
        }
    }

    private Transform FindNearestEnemyInRange()
    {
        EnemyWaypointFollower[] enemies = FindObjectsByType<EnemyWaypointFollower>(FindObjectsSortMode.None);
        Transform bestTarget = null;
        float bestDist = range;

        foreach (EnemyWaypointFollower enemy in enemies)
        {
            if (enemy == null) continue;
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist <= bestDist)
            {
                bestDist = dist;
                bestTarget = enemy.transform;
            }
        }

        return bestTarget;
    }

    private void ShootAt(Transform target)
    {
        if (projectilePrefab != null)
        {
            SimpleProjectile proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            proj.SetTarget(target, damage, projectileSpeed);
            return;
        }

        GameObject obj = new GameObject("Bala");
        obj.transform.position = transform.position;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        if (projectileSprite != null)
            sr.sprite = projectileSprite;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.15f;

        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        SimpleProjectile fallbackProj = obj.AddComponent<SimpleProjectile>();
        fallbackProj.SetTarget(target, damage, projectileSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}