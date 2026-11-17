using UnityEngine;

[CreateAssetMenu(menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [SerializeField] private int maxHealth;
    [SerializeField] private float speed;
    [SerializeField] private int damage;

    public int GetMaxHealth() { return maxHealth; }
    public float GetSpeed() { return speed; }
    public int GetDamage() { return damage; }
}