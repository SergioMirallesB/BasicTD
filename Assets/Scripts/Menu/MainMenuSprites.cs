using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSprites : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string nombreEscenaCarga = "PantallaCarga";
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    [Header("Panel de Opciones")]
    [SerializeField] private GameObject panelOpciones;           // Panel con las opciones del juego
    [SerializeField] private bool cerrarAlVolverPulsar = false;  // Si es true, alterna abrir/cerrar al pulsar de nuevo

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
    private bool inicializado;

    private void Start()
    {
        GetPersistentData();
        Iniciar();
    }
    
    /*
    void OnEnable()
    {
        Iniciar();
    }*/

    private void GetPersistentData()
    {
        if (StaticController.GetPersistentData() != null)
        {
            if (StaticController.GetPersistentData().lastCompletedLevel >= StaticController.totalLevels)
            {

                StaticController.GetPersistentData().lastCompletedLevel = 0;
                StaticController.GetPersistentData().gameWon = false;

            }
            return;

        }



        StaticController.SetPersistentData(SaveSystem.Load());

        print(StaticController.GetPersistentData().lastCompletedLevel);

        if (StaticController.GetPersistentData().lastCompletedLevel >= StaticController.totalLevels)
        {

            StaticController.GetPersistentData().lastCompletedLevel = 0;
            StaticController.GetPersistentData().gameWon = false;

        }

        
    }

    private void Iniciar()
    {
        Time.timeScale = 1f;

        if (!inicializado)
        {
            escalaOriginal = transform.localScale;

            if (flechaSelector != null)
            {
                posicionInicialFlecha = flechaSelector.transform.localPosition;
            }

            inicializado = true;
        }

        escalaObjetivo = escalaOriginal;
        estaSeleccionado = false;
        transform.localScale = escalaOriginal;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (flechaSelector != null)
        {
            flechaSelector.transform.localPosition = posicionInicialFlecha;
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

            SceneManager.LoadScene(Random.Range(1,3) * 2);
                
        }
        else if (gameObject.name == "BotonOpciones")
        {
            if (panelOpciones != null)
            {
                bool nuevoEstado = cerrarAlVolverPulsar ? !panelOpciones.activeSelf : true;
                panelOpciones.SetActive(nuevoEstado);
                Debug.Log(nuevoEstado ? "Abriendo panel de opciones..." : "Cerrando panel de opciones...");
            }
            else
            {
                Debug.LogWarning("Asigna 'panelOpciones' en el Inspector de BotonOpciones.");
            }
        }
        else if (gameObject.name == "BotonMenu" || gameObject.name == "BotonVolverMenu")
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nombreEscenaMenu, LoadSceneMode.Single);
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