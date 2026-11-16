using UnityEngine;

[CreateAssetMenu(menuName = "Game/Turret Data")]
public class TurretData : ScriptableObject
{
    public float damage;
    public float attackSpeed;
    public float rotationSpeed;
    public float range;

    public GameObject projectilePrefab;

    public int purchaseCost;
}