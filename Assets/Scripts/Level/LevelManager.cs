using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Waves holder")]
    [SerializeField] private Wave[] waves;

    [Header("Player related stats")]
    [SerializeField] private int money;
    [SerializeField] private int maxHP;
    private int currentHP;



}
