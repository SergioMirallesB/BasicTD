using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Waves related")]
    [SerializeField] private Dictionary<int, EnemySpawnData[]> waves;
    private int actualWave;

    [Header("Player related stats")]
    [SerializeField] private int startingMoney;
    [SerializeField] private int startingHP;
    private int currentMoney;
    private int currentHP;


    private void Start()
    {

        actualWave = 0;

        currentHP = startingHP;

        currentMoney = startingMoney;

    }

    public EnemySpawnData[] GetWave()
    {

        return waves[actualWave];

    }

    public void NextWave()
    {

        actualWave++;

    }



}
