using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    private int actualHP;

    [SerializeField] private EnemyData dataValues;

    public Enemy() : base()
    {
    
        actualHP = dataValues.GetMaxHealth();
    
    }



}
