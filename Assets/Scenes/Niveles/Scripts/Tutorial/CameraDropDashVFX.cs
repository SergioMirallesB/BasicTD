using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraDropDashVFX : MonoBehaviour
{
    [Header("1. Aspecto de las líneas de dash")]
    public int lineCount = 26;
    public Color lineColor = new Color(1f, 1f, 1f, 0.45f);
    public float minLineThickness = 2f;
    public float maxLineThickness = 5f;
    public float minLineLength = 70f;
    public float maxLineLength = 190f;
    public float minFallSpeed = 1400f;
    public float maxFallSpeed = 2800f;

    [Header("2. Zona de bordes ")]
    [Range(0.05f, 0.45f)] public float sideMarginRatio = 0.22f;
    public float fadeInSpeed = 10f;
    public float fadeOutSpeed = 12f;
    public int canvasSortingOrder = 90;

    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _rootRect;
    private readonly List<DashLine> _lines = new List<DashLine>();
    private bool _isActive = false;

    private class DashLine
    {
        public RectTransform rect;
        public Image image;
        public float speed;
        public float length;
        public float thickness;
    }

    private void Awake()
    {
        BuildOverlayCanvas();
        CreateLines();
        SetActiveImmediate(false);
    }

    private void BuildOverlayCanvas()
    {
        GameObject canvasObj = new GameObject("CameraDashVFXCanvas");
        canvasObj.transform.SetParent(transform, false);

        _canvas = canvasObj.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = canvasSortingOrder;

        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _canvasGroup = canvasObj.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        _rootRect = canvasObj.GetComponent<RectTransform>();
    }

    private void CreateLines()
    {
        for (int i = 0; i < lineCount; i++)
        {
            GameObject lineObj = new GameObject($"DashStreak_{i}");
            lineObj.transform.SetParent(_rootRect, false);

            var rect = lineObj.AddComponent<RectTransform>();
            var img = lineObj.AddComponent<Image>();
            img.color = lineColor;
            img.raycastTarget = false;

            var line = new DashLine
            {
                rect = rect,
                image = img
            };
            ResetLine(line, randomY: true);
            _lines.Add(line);
        }
    }

    private void ResetLine(DashLine line, bool randomY)
    {
        float width = _rootRect.rect.width > 0 ? _rootRect.rect.width : 1920f;
        float height = _rootRect.rect.height > 0 ? _rootRect.rect.height : 1080f;
        float halfW = width * 0.5f;
        float halfH = height * 0.5f;

        float marginWidth = width * sideMarginRatio;
        bool onLeft = Random.value < 0.5f;

       
        float x = onLeft
            ? Random.Range(-halfW + 10f, -halfW + marginWidth)
            : Random.Range(halfW - marginWidth, halfW - 10f);

        line.length = Random.Range(minLineLength, maxLineLength);
        line.thickness = Random.Range(minLineThickness, maxLineThickness);
        line.speed = Random.Range(minFallSpeed, maxFallSpeed);

        float y = randomY
            ? Random.Range(-halfH, halfH)
            : halfH + line.length * 0.5f + Random.Range(0f, 180f);

        line.rect.anchoredPosition = new Vector2(x, y);
        line.rect.sizeDelta = new Vector2(line.thickness, line.length);

        Color c = lineColor;
        c.a = lineColor.a * Random.Range(0.55f, 1f);
        line.image.color = c;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        float targetAlpha = _isActive ? 1f : 0f;
        float rate = _isActive ? fadeInSpeed : fadeOutSpeed;
        _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, rate * dt);

        if (_canvasGroup.alpha <= 0.001f && !_isActive)
            return;

        float height = _rootRect.rect.height > 0 ? _rootRect.rect.height : 1080f;
        float halfH = height * 0.5f;

        for (int i = 0; i < _lines.Count; i++)
        {
            DashLine line = _lines[i];
            Vector2 pos = line.rect.anchoredPosition;
            pos.y -= line.speed * dt;
            line.rect.anchoredPosition = pos;

            if (pos.y < -halfH - line.length)
            {
                ResetLine(line, randomY: false);
            }
        }
    }

    public void StartDashVFX()
    {
        _isActive = true;
        for (int i = 0; i < _lines.Count; i++)
        {
            ResetLine(_lines[i], randomY: true);
        }
    }

    public void StopDashVFX()
    {
        _isActive = false;
    }

    public void SetActiveImmediate(bool active)
    {
        _isActive = active;
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = active ? 1f : 0f;
        }
    }
}