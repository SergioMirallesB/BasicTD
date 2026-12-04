using UnityEngine;
using UnityEngine.Tilemaps;

public class DesertFogOverlay2D : MonoBehaviour
{
    [Header("Referencia al Tilemap (opcional)")]
    public Tilemap groundTilemap;
    public string fogSortingLayerName = "Default";
    public int fogSortingOrder = 20;

    [Header("Color y Visibilidad (Constante, sin desaparecer)")]
    public Color fogColor = new Color(0.95f, 0.80f, 0.52f, 0.52f);
    public int textureSize = 256;
    public float noiseScale = 4.0f;
    public int octaves = 3;

    [Header("Movimiento de Izquierda a Derecha")]
    // Si notas que se mueve hacia la izquierda en pantalla, cambia la X a negativo (ej. -0.45f)
    public Vector2 windScrollSpeed = new Vector2(0.45f, 0f);
    public float gustStrength = 0.08f;
    public float gustFrequency = 0.8f;

    [Header("Tamaño y Escala")]
    public bool matchCameraView = true;
    public Vector2 manualSize = new Vector2(24f, 14f);
    public float uvTileMultiplier = 2.0f;

    private SpriteRenderer fogRenderer;
    private Material fogMaterial;
    private Texture2D fogTexture;
    private Vector2 currentUvOffset;

    private void Awake()
    {
        fogTexture = GenerateDesertFogTexture(textureSize, noiseScale, octaves);
        CreateFogLayerObject();
    }

    private void Start()
    {
        FitToTargetArea();
    }

    private void Update()
    {
        if (fogMaterial == null) return;

        if (matchCameraView)
        {
            FitToMainCamera();
        }

        float gustX = Mathf.Sin(Time.time * gustFrequency) * gustStrength;
        currentUvOffset.x = Mathf.Repeat(currentUvOffset.x + (windScrollSpeed.x + gustX) * Time.deltaTime, 100f);
        currentUvOffset.y = Mathf.Repeat(currentUvOffset.y + windScrollSpeed.y * Time.deltaTime, 100f);

        fogMaterial.mainTextureOffset = currentUvOffset;
        fogMaterial.mainTextureScale = new Vector2(uvTileMultiplier, uvTileMultiplier);

        // Alfa fija para que no aparezca ni desaparezca
        fogMaterial.color = fogColor;
    }

    private void CreateFogLayerObject()
    {
        GameObject fogObj = new GameObject("DesertFogLayer_Generated");
        fogObj.transform.SetParent(transform);
        fogObj.transform.localPosition = new Vector3(0f, 0f, -0.1f);
        fogObj.transform.localRotation = Quaternion.identity;

        fogRenderer = fogObj.AddComponent<SpriteRenderer>();
        fogRenderer.sortingLayerName = fogSortingLayerName;
        fogRenderer.sortingOrder = fogSortingOrder;

        Shader spriteShader = Shader.Find("Sprites/Default");
        fogMaterial = new Material(spriteShader);
        fogMaterial.mainTexture = fogTexture;
        fogMaterial.color = fogColor;
        fogRenderer.material = fogMaterial;

        Sprite unitSprite = Sprite.Create(
            fogTexture,
            new Rect(0f, 0f, fogTexture.width, fogTexture.height),
            new Vector2(0.5f, 0.5f),
            fogTexture.width
        );
        fogRenderer.sprite = unitSprite;
    }

    private void FitToTargetArea()
    {
        if (matchCameraView && Camera.main != null && Camera.main.orthographic)
        {
            FitToMainCamera();
            return;
        }

        if (groundTilemap != null)
        {
            Bounds b = groundTilemap.localBounds;
            Vector3 center = groundTilemap.transform.TransformPoint(b.center);
            fogRenderer.transform.position = new Vector3(center.x, center.y, fogRenderer.transform.position.z);
            fogRenderer.transform.localScale = new Vector3(Mathf.Max(1f, b.size.x), Mathf.Max(1f, b.size.y), 1f);
            return;
        }

        fogRenderer.transform.localScale = new Vector3(manualSize.x, manualSize.y, 1f);
    }

    private void FitToMainCamera()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic || fogRenderer == null) return;

        float height = cam.orthographicSize * 2.15f;
        float width = height * cam.aspect;

        Vector3 camPos = cam.transform.position;
        fogRenderer.transform.position = new Vector3(camPos.x, camPos.y, fogRenderer.transform.position.z);
        fogRenderer.transform.localScale = new Vector3(width, height, 1f);
    }

    private Texture2D GenerateDesertFogTexture(int size, float scale, int octaveCount)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        float seedX = Random.Range(0f, 500f);
        float seedY = Random.Range(0f, 500f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (float)x / size;
                float ny = (float)y / size;

                float value = FractalNoise(nx * scale + seedX, ny * scale + seedY, octaveCount);
                float fogDensity = Mathf.SmoothStep(0.18f, 0.72f, value);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, fogDensity));
            }
        }

        tex.Apply();
        return tex;
    }

    private float FractalNoise(float x, float y, int octaves)
    {
        float total = 0f;
        float frequency = 1f;
        float amplitude = 1f;
        float maxValue = 0f;

        for (int i = 0; i < octaves; i++)
        {
            total += Mathf.PerlinNoise(x * frequency, y * frequency) * amplitude;
            maxValue += amplitude;
            amplitude *= 0.5f;
            frequency *= 2.05f;
        }

        return total / maxValue;
    }

    private void OnDestroy()
    {
        if (fogMaterial != null) Destroy(fogMaterial);
        if (fogTexture != null) Destroy(fogTexture);
    }
}