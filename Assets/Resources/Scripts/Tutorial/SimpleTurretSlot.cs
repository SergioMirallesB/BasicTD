using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SimpleTurretSlot : MonoBehaviour
{
    [Header("Sprite/objeto que aparece al hacer clic en el hueco")]
    public GameObject turretPreview;

    [Header("Sprite final de la torreta al colocarla")]
    public Sprite finalTurretSprite;

    [Header("Escala de la torreta colocada")]
    public Vector3 turretScale = Vector3.one;

    [Header("Mantener rotación del hueco")]
    public bool keepSlotRotation = true;

    [Header("Segundos mínimos para evitar doble clic")]
    public float minSecondsBeforeConfirm = 0.35f;

    [Header("Ajustes de disparo de la torreta colocada")]
    public float turretRange = 4f;
    public float turretFireCooldown = 0.8f;
    public int turretDamage = 25;
    public float turretProjectileSpeed = 8f;
    public SimpleProjectile projectilePrefab;
    public Sprite projectileSprite;
    public bool rotateTurretTowardsTarget = true;

    private bool menuOpen = false;
    private bool placed = false;
    private float openedAtTime = -10f;
    private int openedFrame = -1;

    private void Start()
    {
        if (turretPreview != null)
            turretPreview.SetActive(false);
    }

   
    private void OnMouseDown()
    {
        if (placed || turretPreview == null || menuOpen) return;

        menuOpen = true;
        openedAtTime = Time.unscaledTime;
        openedFrame = Time.frameCount;
        turretPreview.SetActive(true);
    }

   
    public void ConfirmPlaceTurret()
    {
        if (placed || !menuOpen || finalTurretSprite == null) return;

        if (Time.frameCount <= openedFrame) return;
        if (Time.unscaledTime - openedAtTime < minSecondsBeforeConfirm) return;

        if (turretPreview != null)
            turretPreview.SetActive(false);

        GameObject turret = new GameObject("TorretaColocada");
        turret.transform.position = transform.position;
        turret.transform.rotation = keepSlotRotation ? transform.rotation : Quaternion.identity;
        turret.transform.localScale = turretScale;

        SpriteRenderer sr = turret.AddComponent<SpriteRenderer>();
        sr.sprite = finalTurretSprite;

        SpriteRenderer slotSr = GetComponent<SpriteRenderer>();
        if (slotSr != null)
        {
            sr.sortingLayerID = slotSr.sortingLayerID;
            sr.sortingOrder = slotSr.sortingOrder + 1;
            slotSr.enabled = false;
        }

        TurretShooter shooter = turret.AddComponent<TurretShooter>();
        shooter.range = turretRange;
        shooter.fireCooldown = turretFireCooldown;
        shooter.damage = turretDamage;
        shooter.projectileSpeed = turretProjectileSpeed;
        shooter.projectilePrefab = projectilePrefab;
        shooter.projectileSprite = projectileSprite;
        shooter.rotateTowardsTarget = rotateTurretTowardsTarget;

        placed = true;
        menuOpen = false;
    }
}