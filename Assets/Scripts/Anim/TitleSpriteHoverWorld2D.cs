using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TitleSpriteHoverWorld2D : MonoBehaviour
{
    [Header("Escala al pasar el ratón")]
    [SerializeField] private float hoverScaleMultiplier = 1.08f;
    [SerializeField] private float scaleSpeed = 12f;

    [Header("Flotación / Pulso suave (opcional)")]
    [SerializeField] private bool enableIdleFloat = true;
    [SerializeField] private float floatAmplitude = 0.12f;
    [SerializeField] private float floatFrequency = 2.5f;

    private SpriteRenderer spriteRenderer;
    private Camera mainCam;
    private Vector3 baseScale;
    private Vector3 basePos;
    private bool isHovered;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCam = Camera.main;
        baseScale = transform.localScale;
        basePos = transform.position;
    }

    private void Update()
    {
        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null) return;
        }

        float dt = Time.unscaledDeltaTime;

        // Comprueba si el ratón está dentro del rectángulo del sprite del titulo
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = spriteRenderer.bounds.center.z;
        isHovered = spriteRenderer.bounds.Contains(mouseWorld);

        // Escala suave del titulo
        Vector3 targetScale = isHovered ? baseScale * hoverScaleMultiplier : baseScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, dt * scaleSpeed);

        // Flotación vertical suave
        if (enableIdleFloat)
        {
            float offsetY = Mathf.Sin(Time.unscaledTime * floatFrequency) * floatAmplitude;
            transform.position = basePos + new Vector3(0f, offsetY, 0f);
        }
    }
}