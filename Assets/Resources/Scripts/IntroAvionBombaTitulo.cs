using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroAvionBombaTitulo : MonoBehaviour
{
    [Header("Título y escena")]
    [SerializeField] private GameObject tituloPadre;
    [SerializeField] private string nombreEscenaMenu = "MainMenu";

    [Header("Avión 2D")]
    [SerializeField] private Transform avionTransform;
    [SerializeField] private float velocidadAvion = 8f;
    [SerializeField] private float posicionXSoltarBomba = 0f; // Justo encima del título
    [SerializeField] private float posicionXSalidaAvion = 13f; // Para que salga por la derecha

    [Header("Bomba y explosión")]
    [SerializeField] private GameObject prefabBomba;
    [SerializeField] private Transform puntoSalidaBomba; 
    [SerializeField] private float velocidadCaidaBomba = 10f;
    [SerializeField] private GameObject prefabExplosion;
    [SerializeField] private float duracionDestruirExplosion = 2f;
    [SerializeField] private float esperaTrasExplosion = 1.1f;

    [Header("Sonido opcional")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoBomba;
    [SerializeField] private AudioClip sonidoExplosion;

    private bool bombaSoltada;
    private bool yaExploto;
    private Transform bombaInstanciada;

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (yaExploto) return;

        // 1. Mover el avión de izquierda a derecha
        if (avionTransform != null)
        {
            avionTransform.position += Vector3.right * velocidadAvion * Time.deltaTime;

            // Soltar la bomba al cruzar la X indicada
            if (!bombaSoltada && avionTransform.position.x >= posicionXSoltarBomba)
            {
                SoltarBomba();
            }

            // Ocultar el avión cuando salga de pantalla por la derecha
            if (avionTransform.gameObject.activeSelf && avionTransform.position.x >= posicionXSalidaAvion)
            {
                avionTransform.gameObject.SetActive(false);
            }
        }

        // 2. Hacer caer la bomba hacia el título
        if (bombaSoltada && bombaInstanciada != null && tituloPadre != null)
        {
            Vector3 destino = tituloPadre.transform.position;
            bombaInstanciada.position = Vector3.MoveTowards(
                bombaInstanciada.position,
                destino,
                velocidadCaidaBomba * Time.deltaTime
            );

            // Al tocar el centro del título, explota
            if (Vector2.Distance(bombaInstanciada.position, destino) <= 0.1f)
            {
                yaExploto = true;
                Destroy(bombaInstanciada.gameObject);
                StartCoroutine(SecuenciaExplosionYMenu());
            }
        }
    }

    private void SoltarBomba()
    {
        bombaSoltada = true;

        if (prefabBomba == null) return;

        Vector3 spawnPos = puntoSalidaBomba != null
            ? puntoSalidaBomba.position
            : avionTransform.position + new Vector3(0f, -0.4f, 0f);

        GameObject goBomba = Instantiate(prefabBomba, spawnPos, Quaternion.identity);
        bombaInstanciada = goBomba.transform;

        if (audioSource != null && sonidoBomba != null)
        {
            audioSource.PlayOneShot(sonidoBomba);
        }
    }

    private IEnumerator SecuenciaExplosionYMenu()
    {
        Vector3 posExplosion = tituloPadre != null ? tituloPadre.transform.position : Vector3.zero;

        if (prefabExplosion != null)
        {
            GameObject explosion = Instantiate(prefabExplosion, posExplosion, Quaternion.identity);
            ParticleSystem ps = explosion.GetComponentInChildren<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            Destroy(explosion, duracionDestruirExplosion);
        }

        if (audioSource != null && sonidoExplosion != null)
        {
            audioSource.PlayOneShot(sonidoExplosion);
        }

        if (tituloPadre != null)
        {
            tituloPadre.SetActive(false);
        }

        yield return new WaitForSeconds(esperaTrasExplosion);

        SceneManager.LoadScene(nombreEscenaMenu);
    }
}