using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderJuiceAnimator : MonoBehaviour
{
    [Header("Objetivos a animar")]
    [Tooltip("Si se deja vacío, anima este mismo Slider.")]
    public RectTransform targetToAnimate;
    [Tooltip("Opcional: anima el tirador (Handle) por separado al moverlo.")]
    public RectTransform handleTarget;

    [Header("Pulso al cambiar de valor")]
    public bool pulseOnValueChange = true;
    public float pulseScaleMultiplier = 1.08f;
    public float returnSpeed = 12f;

    [Header("Movimiento suave opcional (idle)")]
    public bool idleFloat = false;
    public float idleAmplitude = 3f;
    public float idleSpeed = 2.5f;

    private Slider slider;
    private Vector3 targetBaseScale;
    private Vector2 targetBaseAnchoredPos;
    private Vector3 handleBaseScale;

    private void Awake()
    {
        slider = GetComponent<Slider>();

        if (targetToAnimate == null)
        {
            targetToAnimate = GetComponent<RectTransform>();
        }

        if (targetToAnimate != null)
        {
            targetBaseScale = targetToAnimate.localScale;
            targetBaseAnchoredPos = targetToAnimate.anchoredPosition;
        }

        if (handleTarget != null)
        {
            handleBaseScale = handleTarget.localScale;
        }
    }

    private void OnEnable()
    {
        if (slider != null)
        {
            slider.onValueChanged.AddListener(HandleSliderValueChanged);
        }
    }

    private void OnDisable()
    {
        if (slider != null)
        {
            slider.onValueChanged.AddListener(HandleSliderValueChanged);
        }
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (targetToAnimate != null)
        {
            Vector2 desiredPos = targetBaseAnchoredPos;
            if (idleFloat)
            {
                desiredPos.y += Mathf.Sin(Time.unscaledTime * idleSpeed) * idleAmplitude;
            }

            targetToAnimate.anchoredPosition = Vector2.Lerp(
                targetToAnimate.anchoredPosition,
                desiredPos,
                returnSpeed * dt
            );

            targetToAnimate.localScale = Vector3.Lerp(
                targetToAnimate.localScale,
                targetBaseScale,
                returnSpeed * dt
            );
        }

        if (handleTarget != null)
        {
            handleTarget.localScale = Vector3.Lerp(
                handleTarget.localScale,
                handleBaseScale,
                returnSpeed * dt
            );
        }
    }

    private void HandleSliderValueChanged(float newValue)
    {
        if (!pulseOnValueChange) return;

        if (targetToAnimate != null)
        {
            targetToAnimate.localScale = targetBaseScale * pulseScaleMultiplier;
        }

        if (handleTarget != null)
        {
            handleTarget.localScale = handleBaseScale * pulseScaleMultiplier;
        }
    }
}