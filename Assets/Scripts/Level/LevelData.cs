using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public WaveData[] waves;
    public int startingLives;
    public int startingMoney;
}