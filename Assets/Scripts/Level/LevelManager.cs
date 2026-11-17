using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Waves related")]
    private int actualWave;

    [Header("Player related stats")]
    private int currentMoney;
    private int currentHP;
    [SerializeField] private LevelData levelData;

    void Start()
    {
        
        currentMoney = levelData.GetStartingMoney();

        currentHP = levelData.GetStartingLives();

        actualWave = 1;

    }

}
