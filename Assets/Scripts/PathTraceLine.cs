using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PathTraceLine : MonoBehaviour
{
    [Header("Recorrido (del punto 1 al 10)")]
    [Tooltip("Arrastra aquí tus waypoints en orden, desde el inicio (1) hasta el final (10)")]
    public List<Transform> waypoints = new List<Transform>();

    [Header("Dibujado y desaparición")]
    [Tooltip("Velocidad a la que avanza la línea (unidades de escena por segundo)")]
    public float drawSpeed = 6f;

    [Tooltip("Segundos que permanece completa en pantalla antes de desaparecer")]
    public float disappearAfterSeconds = 2.5f;

    [Tooltip("Si está activo, empieza a dibujarse automáticamente al iniciar")]
    public bool playOnStart = true;

    [Tooltip("Si está activo, vuelve a trazarse desde el inicio cada cierto tiempo")]
    public bool loopTrace = false;

    [Tooltip("Segundos de espera antes de volver a trazar (si Loop Trace está activo)")]
    public float repeatDelay = 3f;

    [Header("Punta de flecha")]
    [Tooltip("Opcional: asigna tu propio sprite de flecha apuntando hacia la derecha (+X). Si lo dejas vacío, se crea uno automático.")]
    public Sprite customArrowSprite;

    [Tooltip("Color de la flecha")]
    public Color arrowColor = Color.white;

    [Tooltip("Escala de la flecha en la escena")]
    public float arrowScale = 0.6f;

    [Tooltip("Ajuste fino de ángulo en grados si tu sprite no apunta a la derecha (+X)")]
    public float angleOffset = 0f;

    private LineRenderer lineRenderer;
    private Coroutine traceRoutine;
    private Transform arrowTransform;
    private SpriteRenderer arrowRenderer;
    private Sprite generatedArrowSprite;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 0;

        SetupArrowHead();
        SetArrowVisible(false);
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayTrace();
        }
    }

    private void SetupArrowHead()
    {
        GameObject arrowObj = new GameObject("PathArrowHead");
        arrowObj.transform.SetParent(transform, worldPositionStays: true);
        arrowObj.transform.localScale = Vector3.one * arrowScale;

        arrowRenderer = arrowObj.AddComponent<SpriteRenderer>();
        arrowRenderer.sprite = customArrowSprite != null ? customArrowSprite : CreateDefaultArrowSprite();
        arrowRenderer.color = arrowColor;
        arrowRenderer.sortingLayerID = lineRenderer.sortingLayerID;
        arrowRenderer.sortingOrder = lineRenderer.sortingOrder + 1;

        arrowTransform = arrowObj.transform;
    }

    private void SetArrowVisible(bool visible)
    {
        if (arrowRenderer != null)
        {
            arrowRenderer.enabled = visible;
            arrowRenderer.color = arrowColor;
            arrowTransform.localScale = Vector3.one * arrowScale;
        }
    }

    private void UpdateArrowTransform(Vector3 tipPosition, Vector3 direction)
    {
        if (arrowTransform == null) return;

        arrowTransform.position = tipPosition;
        arrowTransform.localScale = Vector3.one * arrowScale;

        if (direction.sqrMagnitude > 0.000001f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + angleOffset;
            arrowTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public void PlayTrace()
    {
        if (traceRoutine != null)
        {
            StopCoroutine(traceRoutine);
        }
        traceRoutine = StartCoroutine(TraceRoutine());
    }

    public void HideLine()
    {
        lineRenderer.positionCount = 0;
        SetArrowVisible(false);
    }

    private IEnumerator TraceRoutine()
    {
        List<Vector3> validPoints = GetValidPoints();
        if (validPoints.Count < 2)
        {
            HideLine();
            yield break;
        }

        float[] cumulativeDistances = new float[validPoints.Count];
        cumulativeDistances[0] = 0f;

        for (int i = 1; i < validPoints.Count; i++)
        {
            cumulativeDistances[i] = cumulativeDistances[i - 1] + Vector3.Distance(validPoints[i - 1], validPoints[i]);
        }

        float totalLength = cumulativeDistances[validPoints.Count - 1];
        if (totalLength <= 0.001f)
        {
            HideLine();
            yield break;
        }

        do
        {
            float currentDistance = 0f;
            lineRenderer.positionCount = 1;
            lineRenderer.SetPosition(0, validPoints[0]);
            SetArrowVisible(false);

            // 1. Dibuja progresivamente desde el inicio hasta el final con la flecha en la punta
            while (currentDistance < totalLength)
            {
                currentDistance += drawSpeed * Time.deltaTime;
                float clampedDistance = Mathf.Min(currentDistance, totalLength);

                BuildLineUpToDistance(validPoints, cumulativeDistances, clampedDistance);
                yield return null;
            }

            // 2. Espera unos segundos con la línea completa (y la flecha al final)
            if (disappearAfterSeconds > 0f)
            {
                yield return new WaitForSeconds(disappearAfterSeconds);
            }

            // 3. Desaparece línea y flecha
            HideLine();

            if (loopTrace && repeatDelay > 0f)
            {
                yield return new WaitForSeconds(repeatDelay);
            }
        }
        while (loopTrace);
    }

    private void BuildLineUpToDistance(List<Vector3> points, float[] cumulativeDistances, float targetDistance)
    {
        List<Vector3> linePoints = new List<Vector3> { points[0] };
        Vector3 tipPosition = points[0];
        Vector3 moveDirection = points[1] - points[0];

        for (int i = 1; i < points.Count; i++)
        {
            float segStart = cumulativeDistances[i - 1];
            float segEnd = cumulativeDistances[i];
            Vector3 segDir = points[i] - points[i - 1];

            if (targetDistance >= segEnd)
            {
                linePoints.Add(points[i]);
                tipPosition = points[i];
                if (segDir.sqrMagnitude > 0.000001f)
                {
                    moveDirection = segDir;
                }
            }
            else
            {
                float segmentLength = segEnd - segStart;
                float t = segmentLength > 0.0001f ? (targetDistance - segStart) / segmentLength : 1f;
                tipPosition = Vector3.Lerp(points[i - 1], points[i], t);
                linePoints.Add(tipPosition);

                if (segDir.sqrMagnitude > 0.000001f)
                {
                    moveDirection = segDir;
                }
                break;
            }
        }

        lineRenderer.positionCount = linePoints.Count;
        lineRenderer.SetPositions(linePoints.ToArray());

        SetArrowVisible(true);
        UpdateArrowTransform(tipPosition, moveDirection);
    }

    private List<Vector3> GetValidPoints()
    {
        List<Vector3> result = new List<Vector3>();
        if (waypoints == null) return result;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] != null)
            {
                result.Add(waypoints[i].position);
            }
        }
        return result;
    }

    private Sprite CreateDefaultArrowSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Color clear = new Color(1f, 1f, 1f, 0f);
        Color white = Color.white;

        // Triángulo apuntando a la derecha (+X): base en x = 0.15, punta en x = 0.9
        Vector2 pBaseTop = new Vector2(size * 0.15f, size * 0.85f);
        Vector2 pBaseBottom = new Vector2(size * 0.15f, size * 0.15f);
        Vector2 pTip = new Vector2(size * 0.90f, size * 0.50f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                bool inside = IsPointInTriangle(p, pBaseBottom, pBaseTop, pTip);
                tex.SetPixel(x, y, inside ? white : clear);
            }
        }

        tex.Apply();
        generatedArrowSprite = Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size
        );
        return generatedArrowSprite;
    }

    private bool IsPointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float d1 = Sign(p, a, b);
        float d2 = Sign(p, b, c);
        float d3 = Sign(p, c, a);

        bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
        bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);

        return !(hasNeg && hasPos);
    }

    private float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
    {
        return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
    }

    private void OnDestroy()
    {
        if (generatedArrowSprite != null)
        {
            if (generatedArrowSprite.texture != null)
            {
                Destroy(generatedArrowSprite.texture);
            }
            Destroy(generatedArrowSprite);
        }
    }
}