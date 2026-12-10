using UnityEngine;

public class AreaBullet : Bullet
{
    [SerializeField] private int range;
    [SerializeField] private SpriteRenderer imgRange;

    private void Start()
    {
        Destroy(this.gameObject, lifeTime);
        imgRange.gameObject.SetActive(false);

    }

    protected override void CollisionEffects(Collider2D collision)
    {

        Collider2D[] colliders = Physics2D.OverlapCircleAll(this.transform.position, range);
        
        foreach (Collider2D collider in colliders)
        {
            if (!collider.gameObject.CompareTag("Enemy")) continue;

            collider.GetComponentInParent<Enemy>().TakeDamage(this.getDamage());

            Destroy(this.gameObject);
        }

    }

    private void OnValidate()
    {
        imgRange.transform.localScale = Vector3.one * range * 2;

    }

    private void OnDisable()
    {

        SfxController.Play(SoundEffects.ExplotionSfx);
        ParticleManager.Play(Particles.BulletExplosion, this.transform.position);


    }


}