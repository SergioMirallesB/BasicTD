using UnityEngine;
using static UnityEngine.Rendering.HableCurve;

public abstract class Turret : MonoBehaviour
{
    [SerializeField] protected GameObject bulletPrefab;

    [SerializeField] protected string turretName;
    [SerializeField] protected float attacksPerSecond;

    [SerializeField] protected float range;
    [SerializeField] protected int price;
    protected bool canFire;
    protected Coroutine loop;

    [SerializeField] protected GameObject rangeImage;

    protected abstract void Shoot();

    protected abstract void Aim();

    public abstract void Activate();

    public void SetVisibleRange(bool visible)
    {
        rangeImage.SetActive(visible);
    }

    public int GetPrice() { return price; }
    public string GetTurretName() { return turretName; }
    public float GetAtksSpd() { return attacksPerSecond; }
    public float GetRange() { return range; }
    public bool GetCanFire() { return canFire; }


    private void OnValidate()
    {
        rangeImage.transform.localScale = Vector3.one * range * 2;

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }

}