
using UnityEngine;

public class FlechasTutorial : MonoBehaviour
{
    public Tutorial2D tutorial;
    public bool derecha;

    void OnMouseDown()
    {
        if (derecha)
        {
            tutorial.Derecha();
        }
        else
        {
            tutorial.Izquierda();
        }
    }
}
