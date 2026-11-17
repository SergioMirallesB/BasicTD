using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [SerializeField] private WaveData[] waves;
    [SerializeField] private int startingLives;
    [SerializeField] private int startingMoney;

    public WaveData[] GetWaveData() { return waves; }
    public int GetStartingLives() { return startingLives; }
    public int GetStartingMoney() { return startingMoney; }
}