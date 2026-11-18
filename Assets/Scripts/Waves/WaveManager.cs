using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private Path enemyRoute;


    public IEnumerator LaunchWave(EnemySpawnData[] enemiesToSpawn, GameManager gameMan)
    {

        foreach (EnemySpawnData waveRound in enemiesToSpawn) {

            float spawnInterval = waveRound.GetSpawnInterval();

            for (int i = 0; i < waveRound.GetAmount(); i++)
            {
                GameObject enemy = Instantiate(waveRound.GetEnemy());

                enemy.GetComponent<Enemy>().SetPath(enemyRoute);

                yield return new WaitForSeconds(spawnInterval);
            }


        }



    }



}
