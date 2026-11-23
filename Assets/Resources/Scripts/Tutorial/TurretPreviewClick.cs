using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TurretPreviewClick : MonoBehaviour
{
    public SimpleTurretSlot slot;

    private void OnMouseUpAsButton()
    {
        if (slot != null)
            slot.ConfirmPlaceTurret();
    }
}