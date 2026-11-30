using UnityEngine;

public class BasicBullet : Bullet
{
    protected override void CollisionEffects(Collider2D collision)
    {
        Enemy enemy = collision.GetComponentInParent<Enemy>();

        enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}