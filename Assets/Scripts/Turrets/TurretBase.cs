using UnityEngine;

public abstract class TurretBase : MonoBehaviour
{

    [Header("Turret stats")]
    [SerializeField] private int damage;
    [SerializeField] private float attackSpd;
    [SerializeField] private float range;
    [SerializeField] private float rotationSpd;

    [Header("Bullet")]
    [SerializeField] private GameObject bullet;



}
