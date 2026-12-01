using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    // Path related variables
    [SerializeField] private Path enemyRoute;

    // Round related variables
    private int enemiesLeft = 0;
    private bool spawnFinished = true;


    private void OnEnable()
    {
        EventsManager.EnemyCountModified += ModifyEnemiesLeft;
    }

    private void OnDisable()
    {
        EventsManager.EnemyCountModified -= ModifyEnemiesLeft;
    }


    public IEnumerator LaunchWave(EnemySpawnData[] enemiesToSpawn)
    {
        spawnFinished = false;

        Vector3 spawnPoint = enemyRoute.GetSpawnPoint();

        foreach (EnemySpawnData waveRound in enemiesToSpawn) {

            float spawnInterval = waveRound.GetSpawnInterval();

            for (int i = 0; i < waveRound.GetAmount(); i++)
            {
                yield return new WaitForSeconds(spawnInterval);

                GameObject enemy = Instantiate(waveRound.GetEnemy(), spawnPoint, Quaternion.identity);

                Enemy enemyScript = enemy.GetComponentInChildren<Enemy>();

                enemyScript.SetPath(enemyRoute);

                enemyScript.StartMovement();

                ModifyEnemiesLeft(1);
            }
        }

        spawnFinished = true;
    }


    private void ModifyEnemiesLeft(int modifier)
    {
        enemiesLeft += modifier;

        if (enemiesLeft == 0 && spawnFinished) EventsManager.InvokeRoundFinished();
    }
}
