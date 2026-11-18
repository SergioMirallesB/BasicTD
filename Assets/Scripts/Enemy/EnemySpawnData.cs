using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private int amount;
    [SerializeField] private float spawnInterval;

    public GameObject GetEnemy() { return enemy; }
    public int GetAmount() { return amount; }
    public float GetSpawnInterval() { return spawnInterval; }
}