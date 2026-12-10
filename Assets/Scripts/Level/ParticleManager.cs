using UnityEngine;

public enum Particles
{
    // Enemies related
    EnemyDeath,
    EnemyHeal,

    // FeedBack related

    LoseLife,

    // Bullets related

    BulletExplosion,

    // Turrets related
    TurretShoot

}

public class ParticleManager : MonoBehaviour
{
    [SerializeField] private GameObject[] tmpParticlePrefabs;
    private static GameObject[] particlePrefabs;

    private void Awake()
    {

        particlePrefabs = tmpParticlePrefabs;

        tmpParticlePrefabs = null;

    }

    public static void Play(Particles particle, Vector3 position)
    {

        Instantiate(particlePrefabs[(int)particle], position, Quaternion.identity);

    }

    public static void Play(Particles particle, Vector3 position, Transform parent)
    {

        Instantiate(particlePrefabs[(int)particle], position, Quaternion.identity, parent);

    }

}
