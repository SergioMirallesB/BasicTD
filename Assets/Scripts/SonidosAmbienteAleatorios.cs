using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonidosAmbienteAleatorios : MonoBehaviour
{
    [Header("Clips de Audio ")]
    [Tooltip("Arrastra aquí tus sonidos ambientales ")]
    public List<AudioClip> clipsDeSonido = new List<AudioClip>();

    [Header("Intervalo de Tiempo (Segundos)")]
    [Min(0.1f)]
    public float tiempoMinimoEntreSonidos = 4f;
    [Min(0.2f)]
    public float tiempoMaximoEntreSonidos = 12f;

    [Header("Variación Natural")]
    [Range(0f, 1f)]
    public float volumenBase = 0.65f;
    [Range(0f, 0.4f)]
    public float variacionVolumen = 0.1f;

    [Range(0.5f, 1.5f)]
    public float pitchBase = 1f;
    [Range(0f, 0.3f)]
    public float variacionPitch = 0.08f;

    [Tooltip("Evita que se repita exactamente el mismo clip dos veces seguidas")]
    public bool evitarRepetirMismoClip = true;

    [Header("Control")]
    public bool reproducirAlIniciar = true;

    private AudioSource audioSource;
    private int ultimoIndice = -1;
    private Coroutine rutinaSonidos;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    void OnEnable()
    {
        if (reproducirAlIniciar)
        {
            IniciarBucle();
        }
    }

    void OnDisable()
    {
        DetenerBucle();
    }

    public void IniciarBucle()
    {
        if (rutinaSonidos != null)
        {
            StopCoroutine(rutinaSonidos);
        }
        rutinaSonidos = StartCoroutine(RutinaReproducirSonidos());
    }

    public void DetenerBucle()
    {
        if (rutinaSonidos != null)
        {
            StopCoroutine(rutinaSonidos);
            rutinaSonidos = null;
        }
    }

    private IEnumerator RutinaReproducirSonidos()
    {
        while (true)
        {
            float minT = Mathf.Max(0.1f, tiempoMinimoEntreSonidos);
            float maxT = Mathf.Max(minT, tiempoMaximoEntreSonidos);
            float espera = Random.Range(minT, maxT);

            yield return new WaitForSeconds(espera);

            ReproducirClipAleatorio();
        }
    }

    public void ReproducirClipAleatorio()
    {
        if (clipsDeSonido == null || clipsDeSonido.Count == 0)
        {
            return;
        }

        
        List<int> indicesValidos = new List<int>();
        for (int i = 0; i < clipsDeSonido.Count; i++)
        {
            if (clipsDeSonido[i] != null)
            {
                indicesValidos.Add(i);
            }
        }

        if (indicesValidos.Count == 0)
        {
            return;
        }

        int indiceElegido = indicesValidos[Random.Range(0, indicesValidos.Count)];

        if (evitarRepetirMismoClip && indicesValidos.Count > 1 && indiceElegido == ultimoIndice)
        {
            int idxActualEnValidos = indicesValidos.IndexOf(indiceElegido);
            int siguienteIdx = (idxActualEnValidos + 1) % indicesValidos.Count;
            indiceElegido = indicesValidos[siguienteIdx];
        }

        ultimoIndice = indiceElegido;
        AudioClip clip = clipsDeSonido[indiceElegido];

        float vol = Mathf.Clamp01(volumenBase + Random.Range(-variacionVolumen, variacionVolumen));
        float pitch = Mathf.Clamp(pitchBase + Random.Range(-variacionPitch, variacionPitch), 0.1f, 3f);

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(clip, vol);
    }
}