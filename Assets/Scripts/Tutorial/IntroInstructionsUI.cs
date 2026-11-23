using TMPro;
using UnityEngine;

public class IntroInstructionsUI : MonoBehaviour
{
    [Header("Panel o contenedor de las instrucciones")]
    public GameObject instructionsPanel;

    [Header("Texto TextMeshPro de instrucciones")]
    public TMP_Text instructionsText;
    [TextArea(3, 6)]
    public string message = "N/A";

    [Header("Pausar el juego mientras se leen las instrucciones")]
    public bool pauseWhileOpen = true;

    [Header("Permitir cerrar también con Espacio o Enter")]
    public bool allowKeyDismiss = true;

    private bool isOpen = false;

    private void Awake()
    {
        if (instructionsText != null && !string.IsNullOrEmpty(message))
            instructionsText.text = message;

        ShowInstructions();
    }

    private void Update()
    {
        if (!isOpen || !allowKeyDismiss) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }
    }

    public void ShowInstructions()
    {
        isOpen = true;

        if (instructionsPanel != null)
            instructionsPanel.SetActive(true);

        if (pauseWhileOpen)
            Time.timeScale = 0f;
    }

    public void StartGame()
    {
        isOpen = false;

        if (instructionsPanel != null)
            instructionsPanel.SetActive(false);

        if (pauseWhileOpen)
            Time.timeScale = 1f;
    }
}