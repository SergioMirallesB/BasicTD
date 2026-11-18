using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSprites : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string nombreEscenaCarga = "PantallaCarga"; 
    [SerializeField] private string nombreEscenaOpciones = "Opciones";

    [Header("Efectos Visuales (Escala)")]
    [SerializeField] private float escalaAlPasarMouse = 1.15f; 
    [SerializeField] private float velocidadEscala = 15f;      // Qué tan rápido se anima

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioSource audioSource;         // Componente de audio
    [SerializeField] private AudioClip sonidoHover;           // Sonido al pasar el ratón por encima
    [SerializeField] private AudioClip sonidoClick;           // Sonido al hacer clic

    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;

    private void Start()
    {
       
        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;

       
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
       
        transform.localScale = Vector3.Lerp(transform.localScale, escalaObjetivo, velocidadEscala * Time.deltaTime);
    }

    private void OnMouseEnter()
    {
        escalaObjetivo = escalaOriginal * escalaAlPasarMouse;

       
        if (audioSource != null && sonidoHover != null)
        {
            audioSource.PlayOneShot(sonidoHover);
        }
    }

    private void OnMouseExit()
    {
        escalaObjetivo = escalaOriginal;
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