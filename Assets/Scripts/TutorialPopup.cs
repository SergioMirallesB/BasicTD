using System.Collections;
using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


public class TutorialPopup : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject panel;        
    [SerializeField] TMP_Text messageText;    

    [Header("Contenido")]
    [TextArea(2, 6)]
    [SerializeField] string message = "Usa A / D para moverte\nEspacio para saltar";

    [Header("Tiempo")]
    [SerializeField] float seconds = 4f;      
    [SerializeField] bool allowSkip = true;   

    [Header("Cuando aparece")]
    [SerializeField] bool showOnStart = true;           // al empezar la escena
    [SerializeField] string triggerTag = "Player";      // si showOnStart = false: al entrar el jugador en el Collider2D (Is Trigger)
    [SerializeField] bool showOnlyOnce = true;          // no repetir el mensaje

    bool alreadyShown;
    bool running;
    float previousTimeScale = 1f;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
        if (showOnStart) Show();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!showOnStart && other.CompareTag(triggerTag)) Show();
    }

  
    public void Show()
    {
        if (running || panel == null) return;
        if (showOnlyOnce && alreadyShown) return;
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        running = true;
        alreadyShown = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;                      

        if (messageText != null) messageText.text = message;
        panel.SetActive(true);

        yield return null;                        

        float elapsed = 0f;
        while (elapsed < seconds)
        {
            elapsed += Time.unscaledDeltaTime;    
            if (allowSkip && elapsed > 0.3f && SkipPressed()) break;
            yield return null;
        }

        Close();
    }

    void Close()
    {
        if (!running) return;
        if (panel != null) panel.SetActive(false);
        Time.timeScale = previousTimeScale;        
        running = false;
    }

    
    void OnDisable() => Close();

    bool SkipPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
#else
        return Input.anyKeyDown;
#endif
    }
}