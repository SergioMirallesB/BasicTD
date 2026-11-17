using UnityEngine;

[CreateAssetMenu(menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    [SerializeField] private EnemySpawnData[] enemiesToSpawn;
}