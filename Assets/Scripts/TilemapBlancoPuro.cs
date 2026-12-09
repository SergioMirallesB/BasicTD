using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(TilemapRenderer))]
public class TilemapBlancoPuro : MonoBehaviour
{
    [Header("Ajustes del efecto")]
    [SerializeField] private bool activarAlInicio = false;
    [SerializeField] private Color colorEfecto = Color.white;

    private TilemapRenderer _renderer;
    private Material _materialOriginal;
    private Material _materialBlanco;

    private static readonly int FlashColorProp = Shader.PropertyToID("_FlashColor");
    private static readonly int SolidWhiteProp = Shader.PropertyToID("_SolidWhite");

    private void Awake()
    {
        _renderer = GetComponent<TilemapRenderer>();
        _materialOriginal = _renderer.sharedMaterial;

        Shader whiteShader = Shader.Find("Custom/SolidWhite2D");
        if (whiteShader != null)
        {
            _materialBlanco = new Material(whiteShader);
            _materialBlanco.SetColor(FlashColorProp, colorEfecto);
        }
        else
        {
            Debug.LogWarning("No se encontró el shader 'Custom/SolidWhite2D'.");
        }
    }

    private void Start()
    {
        SetBlancoPuro(activarAlInicio);
    }

    public void SetBlancoPuro(bool activar)
    {
        if (_renderer == null) return;

        if (activar && _materialBlanco != null)
        {
            _materialBlanco.SetColor(FlashColorProp, colorEfecto);
            _materialBlanco.SetFloat(SolidWhiteProp, 1f);
            _renderer.sharedMaterial = _materialBlanco;
        }
        else if (_materialOriginal != null)
        {
            _renderer.sharedMaterial = _materialOriginal;
        }
    }

    public void AlternarBlancoPuro()
    {
        bool estaActivo = _renderer != null && _renderer.sharedMaterial == _materialBlanco;
        SetBlancoPuro(!estaActivo);
    }

    private void OnDestroy()
    {
        if (_materialBlanco != null)
        {
            Destroy(_materialBlanco);
        }
    }
}