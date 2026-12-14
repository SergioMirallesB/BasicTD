using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(SpriteRenderer))]
public class PezEnTilemap : MonoBehaviour
{
    public enum ModoAlLlegar
    {
        ReiniciarIzquierda, 
        Destruir,           
        Rebotar             
    }

    [Header("Tilemap de referencia")]
    [Tooltip("Frames")]
    [SerializeField] private Tilemap tilemap;
    [Tooltip("Margen")]
    [SerializeField] private float margenBordes = 0f;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2.5f;
    [SerializeField] private ModoAlLlegar modoAlLlegar = ModoAlLlegar.ReiniciarIzquierda;
    [Tooltip("Ondulación vertical suave mientras nada.")]
    [SerializeField] private float amplitudOnda = 0.12f;
    [SerializeField] private float frecuenciaOnda = 4f;

    [Header("Animación")]
    [Tooltip("Frames cortados del sprite sheet en orden.")]
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 10f;

    private SpriteRenderer spriteRenderer;
    private float temporizadorFrame;
    private int frameActual;

    private float minX;
    private float maxX;
    private float baseY;
    private int sentido = 1; 

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        CalcularLimitesTilemap();

        
        if (tilemap != null)
        {
            baseY = transform.position.y;
            float inicioX = sentido > 0 ? minX : maxX;
            transform.position = new Vector3(inicioX, baseY, transform.position.z);
        }
        else
        {
            baseY = transform.position.y;
        }

        if (frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[0];
        }
    }

    private void Update()
    {
        AnimarFrames();
        MoverPorTilemap();
    }

    public void CalcularLimitesTilemap()
    {
        if (tilemap == null)
        {
            minX = transform.position.x - 5f;
            maxX = transform.position.x + 5f;
            return;
        }

     
        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;

        Vector3 esquinaMinWorld = tilemap.CellToWorld(new Vector3Int(bounds.xMin, bounds.yMin, bounds.zMin));
        Vector3 esquinaMaxWorld = tilemap.CellToWorld(new Vector3Int(bounds.xMax, bounds.yMax, bounds.zMax));

        minX = Mathf.Min(esquinaMinWorld.x, esquinaMaxWorld.x) + margenBordes;
        maxX = Mathf.Max(esquinaMinWorld.x, esquinaMaxWorld.x) - margenBordes;
    }

    private void MoverPorTilemap()
    {
        float nuevoX = transform.position.x + sentido * velocidad * Time.deltaTime;

        if (sentido > 0 && nuevoX >= maxX)
        {
            nuevoX = maxX;
            ResolverLimiteDerecho();
        }
        else if (sentido < 0 && nuevoX <= minX)
        {
            nuevoX = minX;
            ResolverLimiteIzquierdo();
        }

        float offsetY = amplitudOnda > 0f
            ? Mathf.Sin(Time.time * frecuenciaOnda) * amplitudOnda
            : 0f;

        transform.position = new Vector3(nuevoX, baseY + offsetY, transform.position.z);
        spriteRenderer.flipX = sentido < 0;
    }

    private void ResolverLimiteDerecho()
    {
        switch (modoAlLlegar)
        {
            case ModoAlLlegar.ReiniciarIzquierda:
                transform.position = new Vector3(minX, baseY, transform.position.z);
                break;
            case ModoAlLlegar.Destruir:
                Destroy(gameObject);
                break;
            case ModoAlLlegar.Rebotar:
                sentido = -1;
                break;
        }
    }

    private void ResolverLimiteIzquierdo()
    {
        switch (modoAlLlegar)
        {
            case ModoAlLlegar.ReiniciarIzquierda:
                transform.position = new Vector3(maxX, baseY, transform.position.z);
                break;
            case ModoAlLlegar.Destruir:
                Destroy(gameObject);
                break;
            case ModoAlLlegar.Rebotar:
                sentido = 1;
                break;
        }
    }

    private void AnimarFrames()
    {
        if (frames == null || frames.Length == 0 || fps <= 0f)
            return;

        temporizadorFrame += Time.deltaTime;
        float duracionFrame = 1f / fps;

        while (temporizadorFrame >= duracionFrame)
        {
            temporizadorFrame -= duracionFrame;
            frameActual = (frameActual + 1) % frames.Length;
            spriteRenderer.sprite = frames[frameActual];
        }
    }
}