using System.Collections;
using UnityEngine;

// Torreta básica, apunta y dispara una bala al enemigo más cercano a la meta
public class QuadTurret : Turret
{
    [SerializeField] protected GameObject bulletPrefab;
    private Enemy currentTarget = null;

    [SerializeField] private Transform[] shootPoints;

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

        timer = new WaitForSeconds(1f / attacksPerSecond);

        WaitForSeconds rotateTimer = new WaitForSeconds(0.05f);

        while (true)
        {
            if (canFire)
            {
                currentTarget = null;
                Aim();

                if (currentTarget != null)
                {
                    Rotate();

                    for (int i = 0; i < 15;  i++)
                    {

                        SfxController.Play(SoundEffects.DefaultShootSfx);
                        Shoot();

                        yield return rotateTimer;
                    }
                }

            }

            
            yield return timer;

        }

    }


    protected override void Aim()
    {
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, range, LayerMask.GetMask("Enemies"));

        float closestPercentage = -10f;
        float enemyPercentage = 0;
        Enemy enemy = null;

        foreach (Collider2D enemyCol in enemiesInRange)
        {
            enemy = enemyCol.gameObject.GetComponent<Enemy>();

            enemyPercentage = enemy.GetPathPercentage();

            if (enemyPercentage > closestPercentage)
            {
                currentTarget = enemy;
                closestPercentage = enemyPercentage;
            }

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

        foreach (Transform shootPoint in shootPoints)
        {

            ParticleManager.Play(Particles.TurretShoot, shootPoint.transform.position);
            Instantiate(bulletPrefab, shootPoint.transform.position, shootPoint.transform.rotation);

        }

        this.transform.Rotate(0,0f,20f);

    }

}