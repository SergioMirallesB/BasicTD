
using UnityEngine;

public class BotonMusica : MonoBehaviour
{
    private bool musicaActiva = true;

    public void CambiarMusica()
    {
        musicaActiva = !musicaActiva;
        AudioListener.volume = musicaActiva ? 1f : 0f;
    }
}
