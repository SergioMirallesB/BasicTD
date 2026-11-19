using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSprites : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string nombreEscenaCarga = "PantallaCarga";
    [SerializeField] private string nombreEscenaOpciones = "Opciones";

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

    private void Start()
    {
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
        transform.localScale = Vector3.Lerp(transform.localScale, escalaObjetivo, velocidadEscala * Time.deltaTime);

       
        if (estaSeleccionado && flechaSelector != null)
        {
            float offsetX = Mathf.Sin(Time.time * velocidadPulsoFlecha) * amplitudPulsoFlecha;
            flechaSelector.transform.localPosition = posicionInicialFlecha + new Vector3(offsetX, 0f, 0f);
        }
    }

    private void OnMouseEnter()
    {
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
        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }

        if (gameObject.name == "BotonJugar")
        {
            Debug.Log("Cargando pantalla de carga...");
            SceneManager.LoadScene(nombreEscenaCarga);
        }
        else if (gameObject.name == "BotonOpciones")
        {
            Debug.Log("Abriendo opciones...");
            SceneManager.LoadScene(nombreEscenaOpciones);
        }
        else if (gameObject.name == "BotonSalir")
        {
            Debug.Log("Saliendo del juego...");
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}