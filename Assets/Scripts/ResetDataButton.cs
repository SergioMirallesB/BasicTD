using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetDataButton : MonoBehaviour
{
    [Header("Reset")]
    [SerializeField] private bool borrarPlayerPrefs = true;
    [SerializeField] private bool recargarEscenaAlResetear = false;

    [Header("Confirmación (pulsar dos veces)")]
    [SerializeField] private bool pedirConfirmacion = true;
    [SerializeField] private float tiempoConfirmacion = 3f;
    [SerializeField] private GameObject avisoConfirmacion;   

    [Header("Efecto Hover")]
    [SerializeField] private float escalaAlPasarMouse = 1.15f;
    [SerializeField] private float velocidadEscala = 15f;

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoHover;
    [SerializeField] private AudioClip sonidoClick;
    [SerializeField] private AudioClip sonidoReset;         

    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;
    private bool esperandoConfirmacion;
    private float confirmacionHasta;

    private void Start()
    {
        Time.timeScale = 1f;
        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;

        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (avisoConfirmacion != null) avisoConfirmacion.SetActive(false);
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, escalaObjetivo, velocidadEscala * Time.unscaledDeltaTime);

       
        if (esperandoConfirmacion && Time.unscaledTime > confirmacionHasta)
        {
            CancelarConfirmacion();
        }
    }

    private void OnMouseEnter()
    {
        escalaObjetivo = escalaOriginal * escalaAlPasarMouse;
        if (audioSource != null && sonidoHover != null) audioSource.PlayOneShot(sonidoHover);
    }

    private void OnMouseExit()
    {
        escalaObjetivo = escalaOriginal;
    }

    private void OnMouseDown()
    {
        if (audioSource != null && sonidoClick != null) audioSource.PlayOneShot(sonidoClick);

       
        if (pedirConfirmacion && !esperandoConfirmacion)
        {
            esperandoConfirmacion = true;
            confirmacionHasta = Time.unscaledTime + tiempoConfirmacion;
            if (avisoConfirmacion != null) avisoConfirmacion.SetActive(true);
            Debug.Log("Pulsa otra vez para borrar todos los datos.");
            return;
        }

        
        ResetearTodo();
    }

    private void ResetearTodo()
    {
        CancelarConfirmacion();

     
        GameData datosLimpios = new GameData();
        StaticController.SetPersistentData(datosLimpios);
        SaveSystem.Save(datosLimpios);

        
        if (borrarPlayerPrefs)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }

        if (audioSource != null && sonidoReset != null) audioSource.PlayOneShot(sonidoReset);
        Debug.Log("Todos los datos han sido reseteados.");

      
        if (recargarEscenaAlResetear)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void CancelarConfirmacion()
    {
        esperandoConfirmacion = false;
        if (avisoConfirmacion != null) avisoConfirmacion.SetActive(false);
    }
}