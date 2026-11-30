using UnityEngine;

public class CustomCursor2D : MonoBehaviour
{
    [Header("Cursor por defecto")]
    [SerializeField] private Texture2D defaultCursor;
    [Tooltip("Punto de clic relativo a la esquina superior izquierda de la imagen")]
    [SerializeField] private Vector2 defaultHotspot = Vector2.zero;

    [Header("Cursor al colocar o apuntar (opcional)")]
    [SerializeField] private Texture2D hoverCursor;
    [SerializeField] private Vector2 hoverHotspot = Vector2.zero;

    [SerializeField] private CursorMode cursorMode = CursorMode.Auto;

    private void Start()
    {
        SetDefaultCursor();
    }

    public void SetDefaultCursor()
    {
        Cursor.SetCursor(defaultCursor, defaultHotspot, cursorMode);
    }

    public void SetHoverCursor()
    {
        if (hoverCursor != null)
        {
            Cursor.SetCursor(hoverCursor, hoverHotspot, cursorMode);
        }
    }

    public void ResetToSystemCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, cursorMode);
    }
}