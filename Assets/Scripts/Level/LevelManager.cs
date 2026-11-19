using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Waves related")]
    [SerializeField] private Dictionary<int, EnemySpawnData[]> round;
    private int actualRound;

    [Header("Player related stats")]
    [SerializeField] private int startingMoney;
    [SerializeField] private int startingHP;
    private int currentMoney;
    private int currentHP;


    private void Awake()
    {

        actualRound = 0;

        currentHP = startingHP;

        currentMoney = startingMoney;

    }

    public EnemySpawnData[] GetWave()
    {

        return round[actualRound];

    }

    public void NextRound()
    {

        actualRound++;

    }

    public void TakeDamage(int damage)
    {

        currentHP -= damage;

    }

    public int GetCurrentHP () { return currentHP; }
    public int GetCurrentMoney() { return currentMoney; }


}
