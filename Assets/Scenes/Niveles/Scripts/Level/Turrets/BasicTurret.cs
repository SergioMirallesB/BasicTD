using System.Collections;
using Unity.Burst.CompilerServices;
using UnityEngine;

// Torreta básica, apunta y dispara una bala al enemigo más cercano a la meta
public class BasicTurret : Turret
{
    private Enemy currentTarget;

    [SerializeField] private Transform shootPoint;

    public void SetCanFire(bool canFire) 
    { 
        this.canFire = canFire; 
    }
    public override void Activate()
    {
        canFire = true;
        if (loop == null) loop = StartCoroutine(AttackLoop());
    }
    private IEnumerator AttackLoop()
    {

        while (true)
        {
            Aim();


            if (currentTarget != null)
            {
                Rotate();
                Shoot();
            }

            yield return new WaitForSeconds(1f / attacksPerSecond);

        }

    }


    protected override void Aim()
    {
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, range, LayerMask.GetMask("Enemies"));

        float closestPercentage = 0;
        currentTarget = null;

        foreach (Collider2D enemyCol in enemiesInRange)
        {
            Enemy enemy = enemyCol.gameObject.GetComponent<Enemy>();
            print(enemy.GetPathPercentage());
            if (enemy.GetPathPercentage() > closestPercentage) currentTarget = enemy;

        }

    }

    private void Rotate()
    {
        Vector3 direction = currentTarget.transform.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        this.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }

    protected override void Shoot()
    {
        GameObject bulletInstance = Instantiate(bulletPrefab);

        bulletInstance.transform.position = shootPoint.transform.position;

        bulletInstance.transform.rotation = this.transform.rotation;

    }
}