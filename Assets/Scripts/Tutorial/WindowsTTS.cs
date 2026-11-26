using System.Diagnostics;
using UnityEngine;

public class WindowsTTS : MonoBehaviour
{
    private Process ttsProcess;

    [TextArea(3, 6)]
    public string textoTutorial = "¡Bienvenido al tutorial! 1. Haz clic en el hueco para ver la torreta. 2. Haz clic en la torreta para colocarla  y comprarla o venderla y defenderte. Presiona Spacio para empezar.";

    public void LeerTutorial()
    {
        DetenerLectura();

        
        string textoSeguro = textoTutorial.Replace("'", "''");

        
        string comando = $"Add-Type -AssemblyName System.Speech; " +
                         $"$speak = New-Object System.Speech.Synthesis.SpeechSynthesizer; " +
                         $"$speak.Speak('{textoSeguro}');";

        ProcessStartInfo info = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -WindowStyle Hidden -Command \"{comando}\"",
            CreateNoWindow = true,
            UseShellExecute = false
        };

        ttsProcess = Process.Start(info);
    }

    public void DetenerLectura()
    {
        if (ttsProcess != null && !ttsProcess.HasExited)
        {
            ttsProcess.Kill();
            ttsProcess.Dispose();
            ttsProcess = null;
        }
    }

    private void OnDestroy()
    {
        DetenerLectura();
    }
}