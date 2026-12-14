using System.Collections;
using UnityEngine;

public class MeteoritoSimple : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite[] caida;      
    public Sprite[] impacto;    
    public Sprite crater;
    public Sprite sombra;

    [Header("Ajustes")]
    public float esperaMin = 30f;      
    public float esperaMax = 75f;       
    public float tiempoCaida = 2.5f;
    public float temblor = 0.3f;        
    public float segundosCrater = 20f; 
    public int orden = 5;               

    SpriteRenderer srRoca, srSombra, srImpacto, srCrater;

    SpriteRenderer Crear(string nombre, Sprite s, int ordenExtra)
    {
        SpriteRenderer sr = new GameObject(nombre).AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = orden + ordenExtra;
        sr.enabled = false;
        return sr;
    }

    IEnumerator Start()
    {
        srCrater = Crear("Crater", crater, 0);
        srSombra = Crear("Sombra", sombra, 1);
        srImpacto = Crear("Impacto", null, 3);
        srRoca = Crear("Roca", null, 4);
        srSombra.color = new Color(1, 1, 1, 0.5f);

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMin, esperaMax));
            yield return Meteorito();
        }
    }

    IEnumerator Meteorito()
    {
        
        Vector3 punto = Camera.main.ViewportToWorldPoint(new Vector3(Random.Range(0.1f, 0.9f), Random.Range(0.1f, 0.9f), 10f));
        punto.z = 0f;

        srSombra.transform.position = punto;
        srSombra.enabled = true;
        srRoca.enabled = true;

        
        for (float t = 0f; t < 1f; t += Time.deltaTime / tiempoCaida)
        {
            float e = t * t;
            srRoca.transform.position = punto + new Vector3(6f, 6f, 0f) * (1f - e);
            srRoca.sprite = caida[(int)(Time.time * 12f) % caida.Length];
            srSombra.transform.localScale = Vector3.one * (0.4f + 0.6f * e);
            yield return null;
        }
        srRoca.enabled = false;
        srSombra.enabled = false;

        
        StartCoroutine(Temblar());
        srImpacto.transform.position = punto;
        srCrater.transform.position = punto;
        srImpacto.enabled = true;
        for (int i = 0; i < impacto.Length; i++)
        {
            srImpacto.sprite = impacto[i];
            if (i == 2) srCrater.enabled = true;
            yield return new WaitForSeconds(0.07f);
        }
        srImpacto.enabled = false;

        
        yield return new WaitForSeconds(segundosCrater);
        srCrater.enabled = false;
    }

    IEnumerator Temblar()
    {
        Transform cam = Camera.main.transform;
        Vector3 original = cam.position;
        for (float t = 0.7f; t > 0f; t -= Time.deltaTime)
        {
            cam.position = original + (Vector3)(Random.insideUnitCircle * temblor * (t / 0.7f));
            yield return null;
        }
        cam.position = original;
    }
}