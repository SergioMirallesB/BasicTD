using UnityEngine;
using UnityEngine.EventSystems;

public class Base : MonoBehaviour
{

    private GameObject builtTurret;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(0.6f, 0.6f, 0.6f);

    private bool isSelected;

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        SfxController.Play(SoundEffects.BaseIntSfx);
        EventsManager.InvokeBaseSelected(this);
    }
    public void SetSelected(bool selected)
    {
        isSelected = selected;

        spriteRenderer.color = isSelected ? selectedColor : normalColor;
    }

    public void BuildTurret(GameObject turret)
    {

        this.builtTurret = turret;
    }

    public void RemoveTurret()
    {
        this.builtTurret = null;
    }

    public GameObject GetBuiltTurret()
    {
        return builtTurret;
    }


}