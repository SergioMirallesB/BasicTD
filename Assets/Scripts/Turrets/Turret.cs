using UnityEngine;

public abstract class Turret : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] protected float range;
    [SerializeField] protected float attacksPerSecond;

    protected bool canShoot = true;
    protected float cooldown;
    protected Enemy currentTarget;

    protected virtual void Update()
    {
        cooldown -= Time.deltaTime;

        canShoot = cooldown <= 0;

        FindTarget();

        if (currentTarget == null)
            return;

        RotateTowardsTarget();
        if (canShoot) 
        {
        
            Attack();

            cooldown = 1f / attacksPerSecond;
        }
    }

    protected void FindTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            range
        );
        
        currentTarget = null;

        float closestDistance = 0;

        foreach (Collider2D collider in enemies)
        {
            Enemy enemy = collider.GetComponentInParent<Enemy>();

            if (enemy == null) continue;

            float enemyPercentage = enemy.GetPathPercentage();

            if (enemyPercentage > closestDistance)
            {
                closestDistance = enemyPercentage;

                currentTarget = enemy;
            }
        }
    }

    protected void RotateTowardsTarget()
    {
        Vector2 direction = currentTarget.transform.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);

        transform.rotation = targetRotation;
    }

    protected abstract void Attack();

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}