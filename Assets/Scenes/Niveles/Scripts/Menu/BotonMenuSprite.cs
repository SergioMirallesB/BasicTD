using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonMenuSprite : MonoBehaviour
{
    [Header("Escena")]
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    [Header("Efectos Visuales (Escala y Flecha)")]
    [SerializeField] private float escalaAlPasarMouse = 1.15f;
    [SerializeField] private float velocidadEscala = 15f;       // Qué tan rápido se anima
    [SerializeField] private GameObject flechaSelector;           // Flecha al lado del botón
    [SerializeField] private float amplitudPulsoFlecha = 0.08f; // Movimiento lateral suave
    [SerializeField] private float velocidadPulsoFlecha = 6f;

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioSource audioSource;          // Componente de audio
    [SerializeField] private AudioClip sonidoHover;            // Sonido al pasar el ratón por encima
    [SerializeField] private AudioClip sonidoClick;            // Sonido al hacer clic

    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;
    private Vector3 posicionInicialFlecha;
    private bool estaSeleccionado;
    private bool cargandoEscena;

    private void Start()
    {
        Time.timeScale = 1f;
        cargandoEscena = false;

        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (flechaSelector != null)
        {
            posicionInicialFlecha = flechaSelector.transform.localPosition;
            flechaSelector.SetActive(false);
        }
    }

    private void Update()
    {
       
        float dt = Time.unscaledDeltaTime;
        transform.localScale = Vector3.Lerp(transform.localScale, escalaObjetivo, velocidadEscala * dt);

        if (estaSeleccionado && flechaSelector != null)
        {
            float offsetX = Mathf.Sin(Time.unscaledTime * velocidadPulsoFlecha) * amplitudPulsoFlecha;
            flechaSelector.transform.localPosition = posicionInicialFlecha + new Vector3(offsetX, 0f, 0f);
        }
    }

    private void OnMouseEnter()
    {
        if (cargandoEscena) return;

        estaSeleccionado = true;
        escalaObjetivo = escalaOriginal * escalaAlPasarMouse;

        if (flechaSelector != null)
        {
            flechaSelector.SetActive(true);
        }

        if (audioSource != null && sonidoHover != null)
        {
            audioSource.PlayOneShot(sonidoHover);
        }
    }

    private void OnMouseExit()
    {
        estaSeleccionado = false;
        escalaObjetivo = escalaOriginal;

        if (flechaSelector != null)
        {
            flechaSelector.SetActive(false);
            flechaSelector.transform.localPosition = posicionInicialFlecha;
        }
    }

    private void OnMouseDown()
    {
        if (cargandoEscena) return;
        cargandoEscena = true;

        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }

        if (string.IsNullOrWhiteSpace(nombreEscenaMenu))
        {
            Debug.LogWarning("El nombre de la escena del menú está vacío en BotonMenuSprite.");
            cargandoEscena = false;
            return;
        }

        Time.timeScale = 1f;
        Debug.Log($"Volviendo al menú ({nombreEscenaMenu})...");
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}