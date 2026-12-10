using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Waves related")]
    [SerializeField] private Dictionary<int, EnemySpawnData[]> rounds;
    private int totalRounds;
    private int actualRound;

    [Header("Player related stats")]
    [SerializeField] private int startingMoney;
    [SerializeField] private int startingHP;
    private int currentMoney;
    private int currentHP;

    // Getters and Setters
    public EnemySpawnData[] GetWave()
    {
        return rounds[actualRound];
    }
    public int GetCurrentHP() { return currentHP; }
    public int GetCurrentMoney() { return currentMoney; }
    public int GetCurrentRound() { return actualRound; }

    // Unity methods
    private void Awake()
    {
        // Game Setup
        totalRounds  = rounds.Count;
        actualRound  = 0;
        currentHP    = startingHP;
        currentMoney = startingMoney;
    }

    // Public methods
    public void NextRound()
    {
        actualRound++;

        if (actualRound == totalRounds) EventsManager.InvokeFinishGame(true);
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        EventsManager.InvokeUpdateUI();

        if (currentHP <= 0) EventsManager.InvokeFinishGame(false);
    }
    public void Heal(int heal)
    {
        currentHP += heal;

        EventsManager.InvokeUpdateUI();
    }

    public void SpendMoney(int amount)
    {
        currentMoney -= amount;

        EventsManager.InvokeUpdateUI();
    }


    public void GainMoney (int amount)
    {
        currentMoney += amount;

        EventsManager.InvokeUpdateUI();
    }

}
