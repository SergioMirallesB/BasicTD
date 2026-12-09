using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    [Header("Objetos de la escena")]
    public Transform torretaRoot;
    public Transform avion;
    public Transform misil;
    public ParticleSystem estelaMisil;
    public GameObject prefabExplosion;
    public Camera camara;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sonidoCaida;
    public AudioClip sonidoSquash;
    public AudioClip sonidoGiro;
    public AudioClip sonidoAvion;
    public AudioClip sonidoMisil;
    public AudioClip sonidoExplosion;
    public AudioClip sonidoGameOver;

    [Header("UI de Game Over")]
    public CanvasGroup grupoGameOver;
    public RectTransform textoGameOver;

    [Header("Animación Game Over")]
    public float alturaCaidaUI = 140f;
    public float duracionCaidaUI = 0.28f;
    public float duracionReboteUI = 0.35f;

    [Header("Coordenadas clave")]
    public Vector3 sueloTorreta = new Vector3(0f, -2f, 0f);
    public float alturaCaida = 8f;
    public Vector3 avionEntrada = new Vector3(-11f, 3.5f, 0f);
    public Vector3 avionSalida = new Vector3(11f, 3.5f, 0f);

    private Vector2 _posicionBaseTexto;

    private void Start()
    {
        torretaRoot.position = sueloTorreta + Vector3.up * alturaCaida;
        torretaRoot.localScale = new Vector3(0.8f, 1.3f, 1f);
        torretaRoot.localRotation = Quaternion.identity;

        avion.position = avionEntrada;
        misil.gameObject.SetActive(false);

        grupoGameOver.alpha = 0f;
        if (textoGameOver != null)
        {
            _posicionBaseTexto = textoGameOver.anchoredPosition;
            textoGameOver.localScale = Vector3.one * 1.4f;
        }

        StartCoroutine(EjecutarSecuencia());
    }

    private void ReproducirSonido(AudioClip clip, float volumen = 1f, float variacionPitch = 0.05f)
    {
        if (audioSource == null || clip == null) return;

        audioSource.pitch = 1f + Random.Range(-variacionPitch, variacionPitch);
        audioSource.PlayOneShot(clip, volumen);
        audioSource.pitch = 1f;
    }

    private IEnumerator EjecutarSecuencia()
    {
        // 1. Caída de la torreta
        ReproducirSonido(sonidoCaida, 0.9f);
        yield return StartCoroutine(CaerTorreta());

        // 2. Squash al golpear el suelo
        ReproducirSonido(sonidoSquash, 1f);
        yield return StartCoroutine(EscalarObjeto(torretaRoot, new Vector3(1.45f, 0.55f, 1f), 0.08f));
        yield return StartCoroutine(EscalarObjeto(torretaRoot, new Vector3(0.9f, 1.1f, 1f), 0.08f));
        yield return StartCoroutine(EscalarObjeto(torretaRoot, Vector3.one, 0.08f));

        // 3. Giro de la torreta mirando a los lados
        yield return new WaitForSeconds(0.15f);
        ReproducirSonido(sonidoGiro, 0.7f, 0.08f);
        yield return StartCoroutine(GirarTorreta(35f, 0.30f));

        yield return new WaitForSeconds(0.15f);
        ReproducirSonido(sonidoGiro, 0.7f, 0.08f);
        yield return StartCoroutine(GirarTorreta(-35f, 0.45f));

        yield return new WaitForSeconds(0.15f);
        ReproducirSonido(sonidoGiro, 0.6f, 0.05f);
        yield return StartCoroutine(GirarTorreta(0f, 0.25f));

        // 4. Paso del avión y lanzamiento del misil
        yield return StartCoroutine(CruzarAvionYLanzarMisil());
    }

    private IEnumerator CaerTorreta()
    {
        float tiempo = 0f;
        float duracion = 0.4f;
        Vector3 inicio = torretaRoot.position;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            float curvaGravedad = tiempo * tiempo;
            torretaRoot.position = Vector3.Lerp(inicio, sueloTorreta, curvaGravedad);
            yield return null;
        }

        torretaRoot.position = sueloTorreta;
    }

    private IEnumerator GirarTorreta(float anguloZDestino, float duracion)
    {
        float tiempo = 0f;
        Quaternion rotacionInicio = torretaRoot.localRotation;
        Quaternion rotacionDestino = Quaternion.Euler(0f, 0f, anguloZDestino);

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            float tSuave = Mathf.SmoothStep(0f, 1f, tiempo);
            torretaRoot.localRotation = Quaternion.Lerp(rotacionInicio, rotacionDestino, tSuave);
            yield return null;
        }

        torretaRoot.localRotation = rotacionDestino;
    }

    private IEnumerator CruzarAvionYLanzarMisil()
    {
        float tiempo = 0f;
        float duracion = 1.2f;
        bool misilDisparado = false;

        ReproducirSonido(sonidoAvion, 0.85f, 0.02f);

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            avion.position = Vector3.Lerp(avionEntrada, avionSalida, tiempo);

            if (!misilDisparado && tiempo >= 0.45f)
            {
                misilDisparado = true;
                StartCoroutine(SeguirObjetivoConMisil(avion.position));
            }

            yield return null;
        }
    }

    private IEnumerator SeguirObjetivoConMisil(Vector3 origen)
    {
        misil.gameObject.SetActive(true);
        misil.position = origen;
        if (estelaMisil != null) estelaMisil.Play();
        ReproducirSonido(sonidoMisil, 0.9f, 0.05f);

        Vector3 objetivo = sueloTorreta + Vector3.up * 0.4f;
        float tiempo = 0f;
        float duracion = 0.8f;
        Vector3 puntoCurva = origen + new Vector3(3.5f, -1.2f, 0f);

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            Vector3 posPrevia = misil.position;

            Vector3 a = Vector3.Lerp(origen, puntoCurva, tiempo);
            Vector3 b = Vector3.Lerp(puntoCurva, objetivo, tiempo);
            misil.position = Vector3.Lerp(a, b, tiempo);

            Vector3 dir = (misil.position - posPrevia).normalized;
            if (dir != Vector3.zero)
            {
                float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                misil.rotation = Quaternion.Euler(0f, 0f, angulo - 90f);
            }

            yield return null;
        }

        misil.gameObject.SetActive(false);
        torretaRoot.gameObject.SetActive(false);

        ReproducirSonido(sonidoExplosion, 1f, 0.04f);

        if (prefabExplosion != null)
        {
            GameObject instanciaExplosion = Instantiate(prefabExplosion, objetivo, Quaternion.identity);

            ParticleSystem ps = instanciaExplosion.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
                float tiempoLimpieza = ps.main.duration + ps.main.startLifetime.constantMax;
                Destroy(instanciaExplosion, tiempoLimpieza);
            }
            else
            {
                Destroy(instanciaExplosion, 3f);
            }
        }

        StartCoroutine(TemblarCamara(0.3f, 0.25f));
        yield return new WaitForSeconds(0.45f);

        yield return StartCoroutine(MostrarTextoGameOver());
    }

    private IEnumerator MostrarTextoGameOver()
    {
        ReproducirSonido(sonidoGameOver, 0.9f, 0f);

        Vector2 posInicial = _posicionBaseTexto + new Vector2(0f, alturaCaidaUI);
        textoGameOver.anchoredPosition = posInicial;
        textoGameOver.localScale = new Vector3(0.85f, 1.25f, 1f);
        textoGameOver.localRotation = Quaternion.Euler(0f, 0f, -4f);

        
        float tiempo = 0f;
        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracionCaidaUI;
            float t = Mathf.Clamp01(tiempo);
            float easeIn = t * t;

            grupoGameOver.alpha = Mathf.Clamp01(t * 2f);
            textoGameOver.anchoredPosition = Vector2.Lerp(posInicial, _posicionBaseTexto, easeIn);
            textoGameOver.localScale = Vector3.Lerp(new Vector3(0.85f, 1.25f, 1f), new Vector3(1.18f, 0.82f, 1f), easeIn);
            textoGameOver.localRotation = Quaternion.Lerp(Quaternion.Euler(0f, 0f, -4f), Quaternion.Euler(0f, 0f, 2f), easeIn);

            yield return null;
        }

        grupoGameOver.alpha = 1f;
        textoGameOver.anchoredPosition = _posicionBaseTexto;

       
        tiempo = 0f;
        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracionReboteUI;
            float t = Mathf.Clamp01(tiempo);
            float rebote = Mathf.Sin(t * Mathf.PI * 2.5f) * (1f - t);

            textoGameOver.localScale = new Vector3(
                1f + rebote * 0.14f,
                1f - rebote * 0.12f,
                1f
            );
            textoGameOver.localRotation = Quaternion.Euler(0f, 0f, rebote * 3f);
            textoGameOver.anchoredPosition = _posicionBaseTexto + new Vector2(rebote * 8f, Mathf.Abs(rebote) * 10f);

            yield return null;
        }

        textoGameOver.anchoredPosition = _posicionBaseTexto;
        textoGameOver.localScale = Vector3.one;
        textoGameOver.localRotation = Quaternion.identity;


        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("MainMenu");

    }

    private IEnumerator EscalarObjeto(Transform objetivo, Vector3 destino, float duracion)
    {
        float tiempo = 0f;
        Vector3 inicio = objetivo.localScale;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime / duracion;
            objetivo.localScale = Vector3.Lerp(inicio, destino, tiempo);
            yield return null;
        }

        objetivo.localScale = destino;
    }

    private IEnumerator TemblarCamara(float duracion, float intensidad)
    {
        Vector3 posBase = camara.transform.position;
        float transcurrido = 0f;

        while (transcurrido < duracion)
        {
            transcurrido += Time.deltaTime;
            float x = Random.Range(-1f, 1f) * intensidad;
            float y = Random.Range(-1f, 1f) * intensidad;
            camara.transform.position = new Vector3(posBase.x + x, posBase.y + y, posBase.z);
            yield return null;
        }

        camara.transform.position = posBase;
    }
}