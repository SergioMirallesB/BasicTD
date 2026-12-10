using System.Collections.Generic;
using UnityEngine;

public class AshRain : MonoBehaviour
{
    public Sprite[] sprites;                 // Cenizas y brasas juntas
    public float perSecond = 20f;            // Cantidad
    public Vector2 speedRange = new Vector2(1.5f, 3.5f);
    public float wind = -0.5f;               
    public float sway = 0.8f;                
    public Vector2 scaleRange = new Vector2(1f, 2f);
    public string sortingLayer = "Default";
    public int sortingOrder = 100;

    class Particle { public Transform t; public float speed, phase; }

    readonly List<Particle> list = new List<Particle>();
    Camera cam;
    float timer;

    void Start() { cam = Camera.main; }

    void Update()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

     
        timer += Time.deltaTime;
        while (timer >= 1f / perSecond)
        {
            timer -= 1f / perSecond;
            Spawn(halfW, halfH);
        }

        
        for (int i = list.Count - 1; i >= 0; i--)
        {
            Particle p = list[i];
            Vector3 pos = p.t.localPosition;
            pos.x += (wind + Mathf.Sin(Time.time * 1.5f + p.phase) * sway) * Time.deltaTime;
            pos.y -= p.speed * Time.deltaTime;
            p.t.localPosition = pos;

            if (pos.y < -halfH - 1f)
            {
                Destroy(p.t.gameObject);
                list.RemoveAt(i);
            }
        }
    }

    void Spawn(float halfW, float halfH)
    {
        GameObject go = new GameObject("Ash");
        go.transform.SetParent(cam.transform, false);   
        go.transform.localPosition = new Vector3(Random.Range(-halfW - 2f, halfW + 2f), halfH + 0.5f, 1f);
        go.transform.localScale = Vector3.one * Random.Range(scaleRange.x, scaleRange.y);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprites[Random.Range(0, sprites.Length)];
        sr.sortingLayerName = sortingLayer;
        sr.sortingOrder = sortingOrder;

        list.Add(new Particle
        {
            t = go.transform,
            speed = Random.Range(speedRange.x, speedRange.y),
            phase = Random.value * 6.28f
        });
    }
}