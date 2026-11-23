using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TanquePatrulla2D : MonoBehaviour
{
    [Header("Movimiento horizontal")]
    [SerializeField] private float velocidad = 2.5f;
    [SerializeField] private float distanciaRecorrido = 3f; // Cuánto se mueve a cada lado desde su inicio
    [SerializeField] private bool empezarHaciaDerecha = true;

    [Header("Orientación del sprite")]
    [Tooltip("Marca si tu sprite original mira hacia la izquierda")]
    [SerializeField] private bool spriteMiraIzquierdaPorDefecto = false;

    [Header("Animación por código (rebote / motor)")]
    [SerializeField] private bool activarAnimacion = true;
    [SerializeField] private float velocidadAnimacion = 10f;
    [SerializeField] private float fuerzaAplastamiento = 0.08f; // Qué tanto se estira/aplasta
    [SerializeField] private float alturaRebote = 0.04f;        // Pequeño salto vertical

    private SpriteRenderer spriteRenderer;
    private Vector3 posicionInicial;
    private Vector3 escalaInicial;
    private int direccion; 

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        posicionInicial = transform.position;
        escalaInicial = transform.localScale;
        direccion = empezarHaciaDerecha ? 1 : -1;
        ActualizarOrientacion();
    }

    private void Update()
    {
        MoverHorizontalmente();

        if (activarAnimacion)
        {
            AnimarTanque();
        }
    }

    private void MoverHorizontalmente()
    {
        float limiteDerecho = posicionInicial.x + distanciaRecorrido;
        float limiteIzquierdo = posicionInicial.x - distanciaRecorrido;

        float nuevaX = transform.position.x + (direccion * velocidad * Time.deltaTime);

        if (nuevaX >= limiteDerecho)
        {
            nuevaX = limiteDerecho;
            direccion = -1;
            ActualizarOrientacion();
        }
        else if (nuevaX <= limiteIzquierdo)
        {
            nuevaX = limiteIzquierdo;
            direccion = 1;
            ActualizarOrientacion();
        }

        transform.position = new Vector3(nuevaX, transform.position.y, transform.position.z);
    }

    private void ActualizarOrientacion()
    {
        if (spriteRenderer == null) return;

        bool vaDerecha = direccion == 1;
        
        spriteRenderer.flipX = spriteMiraIzquierdaPorDefecto ? vaDerecha : !vaDerecha;
    }

    private void AnimarTanque()
    {
        
        float onda = Mathf.Sin(Time.time * velocidadAnimacion);

        
        float factorEscala = onda * fuerzaAplastamiento;
        float escalaX = escalaInicial.x * (1f - factorEscala);
        float escalaY = escalaInicial.y * (1f + factorEscala);

        transform.localScale = new Vector3(escalaX, escalaY, escalaInicial.z);

      
        float offsetY = Mathf.Abs(onda) * alturaRebote;
        transform.position = new Vector3(transform.position.x, posicionInicial.y + offsetY, transform.position.z);
    }

    
    private void OnDrawGizmosSelected()
    {
        Vector3 basePos = Application.isPlaying ? posicionInicial : transform.position;
        Vector3 izq = new Vector3(basePos.x - distanciaRecorrido, basePos.y, basePos.z);
        Vector3 der = new Vector3(basePos.x + distanciaRecorrido, basePos.y, basePos.z);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(izq, der);
        Gizmos.DrawWireSphere(izq, 0.15f);
        Gizmos.DrawWireSphere(der, 0.15f);
    }
}