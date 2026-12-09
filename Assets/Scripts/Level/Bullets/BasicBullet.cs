using UnityEngine;

public class BasicBullet : Bullet
{
    private bool hit = false;
    protected override void CollisionEffects(Collider2D collision)
    {
        if (hit) return;

        hit = true;

        Enemy enemy = collision.GetComponentInParent<Enemy>();

        enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}