using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PantallaCargaTorretaGiratoria : MonoBehaviour
{
    [Header("Escena de Destino")]
    [SerializeField] private int indiceDelTutorial = 0;

    [Header("Elementos de UI")]
    [SerializeField] private TextMeshProUGUI textoPorcentaje; 
    [SerializeField] private RectTransform rectTorreta;      

    [Header("Configuración de Giro y Velocidad")]
    [SerializeField] private float velocidadGiro = 200f;      
    [SerializeField] private float tiempoMinimoCarga = 3f;    

    private void Start()
    {
        StartCoroutine(CargarEscenaLentaYGirando());
    }

    private IEnumerator CargarEscenaLentaYGirando()
    {

        int escenaACargar = StaticController.GetPersistentData().completedTutorial ? StaticController.GetPersistentData().lastCompletedLevel + 5 : indiceDelTutorial;

        AsyncOperation operacion = SceneManager.LoadSceneAsync(escenaACargar);
        operacion.allowSceneActivation = false;

        float tiempoTranscurrido = 0f;
        float progresoVisual = 0f;

        while (!operacion.isDone)
        {
           
            if (rectTorreta != null)
            {
                rectTorreta.Rotate(Vector3.forward * -velocidadGiro * Time.deltaTime);
            }

          
            tiempoTranscurrido += Time.deltaTime;

        
            float progresoReal = Mathf.Clamp01(operacion.progress / 0.9f);

            
            float progresoPorTiempo = Mathf.Clamp01(tiempoTranscurrido / tiempoMinimoCarga);

           
            progresoVisual = Mathf.Min(progresoReal, progresoPorTiempo);

            // 3. Actualizar el texto del porcentaje en pantalla (de 0% a 100%)
            if (textoPorcentaje != null)
            {
                int porcentajeInt = Mathf.RoundToInt(progresoVisual * 100f);
                textoPorcentaje.text = porcentajeInt + "%";
            }

            
            if (progresoVisual >= 1f && operacion.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.3f);
                operacion.allowSceneActivation = true;  // Cambia a la escena del juego
            }

            yield return null;
        }
    }
}