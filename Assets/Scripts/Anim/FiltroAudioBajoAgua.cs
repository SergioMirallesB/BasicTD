using UnityEngine;

[RequireComponent(typeof(AudioLowPassFilter))]
public class FiltroAudioBajoAgua : MonoBehaviour
{
    [Header("Estado del Filtro")]
    [Tooltip("Activa o desactiva el efecto de sonido bajo el agua")]
    public bool bajoElAgua = true;

    [Header("Ajustes Bajo el Agua")]
    [Tooltip("Frecuencia de corte en Hz")]
    [Range(150f, 22000f)]
    public float frecuenciaBajoAgua = 750f;

    [Tooltip("Resonancia del filtro ")]
    [Range(1f, 10f)]
    public float resonanciaBajoAgua = 1.6f;

    [Header("Valores Sin Filtro ")]
    [Range(1000f, 22000f)]
    public float frecuenciaNormal = 22000f;
    [Range(1f, 10f)]
    public float resonanciaNormal = 1f;

    [Header("Transición")]
    [Tooltip("Velocidad con la que cambia entre modo normal y bajo el agua ")]
    [Min(0f)]
    public float velocidadTransicion = 8f;

    private AudioLowPassFilter lowPassFilter;

    void Awake()
    {
        lowPassFilter = GetComponent<AudioLowPassFilter>();
        AplicarFiltro(instantaneo: true);
    }

    void Update()
    {
        AplicarFiltro(instantaneo: velocidadTransicion <= 0f);
    }

    private void AplicarFiltro(bool instantaneo)
    {
        if (lowPassFilter == null) return;

        float targetFreq = bajoElAgua ? frecuenciaBajoAgua : frecuenciaNormal;
        float targetRes = bajoElAgua ? resonanciaBajoAgua : resonanciaNormal;

        if (instantaneo)
        {
            lowPassFilter.cutoffFrequency = targetFreq;
            lowPassFilter.lowpassResonanceQ = targetRes;
        }
        else
        {
            float t = Time.deltaTime * velocidadTransicion;
            lowPassFilter.cutoffFrequency = Mathf.Lerp(lowPassFilter.cutoffFrequency, targetFreq, t);
            lowPassFilter.lowpassResonanceQ = Mathf.Lerp(lowPassFilter.lowpassResonanceQ, targetRes, t);
        }
    }

    
    public void ActivarFiltroSubmarino()
    {
        bajoElAgua = true;
    }

    public void DesactivarFiltroSubmarino()
    {
        bajoElAgua = false;
    }

    public void AlternarFiltroSubmarino()
    {
        bajoElAgua = !bajoElAgua;
    }

    public void ConfigurarEstado(bool activar)
    {
        bajoElAgua = activar;
    }
}