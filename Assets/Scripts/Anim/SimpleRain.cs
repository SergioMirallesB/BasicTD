using System.Collections.Generic;
using UnityEngine;

public class SimpleRain : MonoBehaviour
{
    public Camera cam;                       
    public Sprite[] dropSprites;             
    public float dropsPerSecond = 20f;
    public float speed = 12f;                
    public float wind = -1f;                 // Inclinacion horizontal
    public float scale = 1f;                 // Tamano de las gotas
    public string sortingLayer = "Default";
    public int sortingOrder = 100;           

    [Header("Sonido")]
    public AudioClip rainSound;              
    [Range(0f, 1f)] public float volume = 0.5f;
    public float fadeInTime = 2f;            

    class Drop
    {
        public Transform t;
        public Vector2 velocity;
    }

    readonly List<Drop> drops = new List<Drop>();
    float timer;

    AudioSource audioSrc;
    float fadeTimer;

    void Start()
    {
        if (cam == null) cam = Camera.main;

        if (rainSound != null)
        {
            audioSrc = gameObject.AddComponent<AudioSource>();
            audioSrc.clip = rainSound;
            audioSrc.loop = true;
            audioSrc.spatialBlend = 0f;  
            audioSrc.volume = 0f;
            audioSrc.Play();
        }
    }

    void Update()
    {
       
        if (audioSrc != null)
        {
            fadeTimer += Time.deltaTime;
            float t = fadeInTime > 0f ? Mathf.Clamp01(fadeTimer / fadeInTime) : 1f;
            audioSrc.volume = volume * t;
        }

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        
        timer += Time.deltaTime;
        while (timer >= 1f / dropsPerSecond)
        {
            timer -= 1f / dropsPerSecond;
            SpawnDrop(halfW, halfH);
        }

        
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            Drop d = drops[i];
            d.t.localPosition += (Vector3)(d.velocity * Time.deltaTime);

            if (d.t.localPosition.y < -halfH - 1f)
            {
                Destroy(d.t.gameObject);
                drops.RemoveAt(i);
            }
        }
    }

    void SpawnDrop(float halfW, float halfH)
    {
        GameObject go = new GameObject("Drop");
        go.transform.SetParent(cam.transform, false);   
        go.transform.localPosition = new Vector3(Random.Range(-halfW, halfW), halfH + 1f, 1f);
        go.transform.localScale = Vector3.one * scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = dropSprites[Random.Range(0, dropSprites.Length)];
        sr.sortingLayerName = sortingLayer;
        sr.sortingOrder = sortingOrder;

        drops.Add(new Drop
        {
            t = go.transform,
            velocity = new Vector2(wind, -speed * Random.Range(0.8f, 1.2f))
        });
    }
}