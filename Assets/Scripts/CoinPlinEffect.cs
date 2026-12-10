using UnityEngine;

public class CoinPlinEffect : MonoBehaviour
{
    [Header("Recursos")]
    public Texture2D coinSheet;          
    public AudioClip plinSound;          
    public Material coinMaterial;       
    [Range(0f, 1f)] public float volume = 0.7f;

    [Header("Efecto")]
    public float size = 0.6f;            // Tamano de la moneda
    public float riseSpeed = 6f;         // Velocidad inicial de subida
    public float lifetime = 0.6f;        // Duracion total
    public int spinCycles = 2;           // Vueltas que da mientras sube

    [Header("Dibujado")]
    public string sortingLayer = "Default";
    public int sortingOrder = 100;

    void Start()
    {
        ParticleSystem ps = gameObject.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Main
        var main = ps.main;
        main.duration = lifetime;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = size;
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        // Una sola moneda
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

        var shape = ps.shape;
        shape.enabled = false;

        // Sube rapido y va frenando
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        AnimationCurve zero = AnimationCurve.Linear(0f, 0f, 1f, 0f);
        vel.x = new ParticleSystem.MinMaxCurve(1f, zero);
        vel.y = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, riseSpeed, 1f, 0f));
        vel.z = new ParticleSystem.MinMaxCurve(1f, zero);

        // Giro usando los 4 frames de la hoja
        var sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Grid;
        sheet.numTilesX = 4;
        sheet.numTilesY = 1;
        sheet.animation = ParticleSystemAnimationType.WholeSheet;
        sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, 1f));
        sheet.cycleCount = spinCycles;

        // Se desvanece al final
        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        // Material y orden de dibujado
        ParticleSystemRenderer rend = GetComponent<ParticleSystemRenderer>();
        if (coinMaterial != null)
        {
            rend.material = coinMaterial;
        }
        else
        {
            coinSheet.filterMode = FilterMode.Point;
            Material m = new Material(Shader.Find("Sprites/Default"));
            m.mainTexture = coinSheet;
            rend.material = m;
        }
        rend.sortingLayerName = sortingLayer;
        rend.sortingOrder = sortingOrder;

        // Sonido (en la posicion de la camara para que se oiga siempre igual)
        if (plinSound != null)
            AudioSource.PlayClipAtPoint(plinSound, Camera.main.transform.position, volume);

        ps.Play();
    }
}