using UnityEngine;

public class BasicTurret : Turret
{
    [Header("Basic Turret Settings")]
    [SerializeField] private GameObject bulletPrefab;

    protected override void Attack()
    {
        Vector2 direction = currentTarget.transform.position - firePoint.position;

        float targetAngle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg - 90f;

        if (Mathf.Abs(Mathf.DeltaAngle(
            transform.eulerAngles.z,
            targetAngle
        )) > 5f)
            return;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        bullet.GetComponent<Bullet>().SetDirection(direction.normalized);

    }
}