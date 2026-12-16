
using UnityEngine;
using TMPro;

public class Tutorial2D : MonoBehaviour
{
    public GameObject cuadrado;
    public TMP_Text textoTutorial;

    public string[] instrucciones;

    int paso = 0;

    public void Empezar()
    {
        paso = 0;
        Time.timeScale = 0f;
        cuadrado.SetActive(true);
        MostrarTexto();
    }

    public void Derecha()
    {
        if (paso < instrucciones.Length - 1)
        {
            paso++;
            MostrarTexto();
        }
        else
        {
            Terminar();
        }
    }

    public void Izquierda()
    {
        if (paso > 0)
        {
            paso--;
            MostrarTexto();
        }
    }

    void MostrarTexto()
    {
        textoTutorial.text = instrucciones[paso];
    }

    public void Terminar()
    {
        cuadrado.SetActive(false);
        Time.timeScale = 1f;
    }
}
