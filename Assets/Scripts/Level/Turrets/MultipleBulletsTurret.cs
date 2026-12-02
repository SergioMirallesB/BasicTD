using System.Collections;
using UnityEngine;

// Torreta básica, apunta y dispara una bala al enemigo más cercano a la meta
public class MultipleBulletsTurret : Turret
{
    private Enemy currentTarget;

    [SerializeField] protected GameObject[] bulletPrefabs;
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

        while (true)
        {
            if (canFire)
            {
                currentTarget = null;
                Aim();

                print(currentTarget);

                if (currentTarget != null)
                {

                    Rotate();
                    Shoot();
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
        GameObject bulletInstance = null;

        for (int i = 0; i < shootPoints.Length; i++)
        {
            SfxController.Play(SoundEffects.DefaultShootSfx);
            ParticleManager.Play(Particles.TurretShoot, shootPoints[i].transform.position);
            bulletInstance = Instantiate(i % 2 == 0 ? bulletPrefabs[0] : bulletPrefabs[1], shootPoints[i].transform.position, this.transform.rotation);

        }

    }
}