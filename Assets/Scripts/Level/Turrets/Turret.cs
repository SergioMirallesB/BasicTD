using UnityEngine;

public abstract class Turret : MonoBehaviour
{
    [SerializeField] protected GameObject bulletPrefab;

    [SerializeField] protected float attacksPerSecond;

    [SerializeField] protected float range;
    [SerializeField] protected int price;


    protected abstract void Shoot();

    protected abstract void Aim();


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, range);
    }

    public int GetPrice() { return price; }

}