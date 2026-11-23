using UnityEngine;

public class MoverYReaparecer : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;

    [Header("Límites del Bucle")]
    public float limiteDerecho = 10f;  // Coordenada X donde el sprite se reinicia
    public float posicionInicialX = -10f; // Coordenada X a la que regresa

    void Update()
    {
        
        transform.Translate(Vector3.right * velocidad * Time.deltaTime);

        
        if (transform.position.x >= limiteDerecho)
        {
            transform.position = new Vector3(posicionInicialX, transform.position.y, transform.position.z);
        }
    }
}