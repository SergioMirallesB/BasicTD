using UnityEngine;

public class GirarTorreta : MonoBehaviour
{
    [Header("Configuración de Giro")]
    [Tooltip("Ángulo máximo al que girará hacia cada lado (en grados).")]
    public float anguloMaximo = 45f;

    [Tooltip("Velocidad a la que oscila la torreta.")]
    public float velocidadGiro = 2f;

    
    private float rotacionInicialZ;

    void Start()
    {
        
        rotacionInicialZ = transform.eulerAngles.z;
    }

    void Update()
    {
        
        float tiempo = Time.time * velocidadGiro;
        float desplazamientoAngulo = Mathf.Sin(tiempo) * anguloMaximo;

        
        transform.rotation = Quaternion.Euler(0f, 0f, rotacionInicialZ + desplazamientoAngulo);
    }
}