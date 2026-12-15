using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))]
public class ArrowBob : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float pixelsPerUnit = 16f;   // igual que el PPU del sprite
    [SerializeField] int amplitudePixels = 3;     // cuanto baja la flecha
    [SerializeField] float speed = 6f;            // velocidad del vaiven

    [Header("Tiempo")]
    [SerializeField] float visibleSeconds = 4f;   // cuanto tiempo se ve
    [SerializeField] bool loop = false;           
    [SerializeField] float hiddenSeconds = 3f;    
    [SerializeField] bool destroyWhenDone = false; 

    SpriteRenderer sr;
    Vector3 startPos;
    float timer;
    bool shown;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.localPosition;
    }

    void OnEnable() => Show();

    void Update()
    {
        timer -= Time.deltaTime;

        if (shown)
        {
           
            float t = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;   // 0..1
            int px = Mathf.RoundToInt(t * amplitudePixels);
            transform.localPosition = startPos + Vector3.down * (px / pixelsPerUnit);

            if (timer <= 0f) Hide();
        }
        else if (loop && timer <= 0f)
        {
            Show();
        }
    }

    
    public void Show()
    {
        shown = true;
        sr.enabled = true;
        timer = visibleSeconds;
    }

    public void Hide()
    {
        shown = false;
        sr.enabled = false;
        transform.localPosition = startPos;
        timer = hiddenSeconds;

        if (!loop && destroyWhenDone) Destroy(gameObject);
    }
}