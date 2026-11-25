using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ScreenManager scManager;

    [Header("Botón Sprite Menú")]
    [SerializeField] private Collider2D menuSpriteCollider;
    [SerializeField] private string menuSceneName = "MainMenu";

    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void OnEnable()
    {
        // Round related
        EventsManager.RoundStarted += StartRound;
        EventsManager.RoundFinished += FinishRound;

        EventsManager.EnemyReachedEnd += TakeDamage;

        // Buying related
        EventsManager.BuyTurret += TryBuyTurret;
        EventsManager.BaseSelected += BaseHandling;

        // Game Loop related
        EventsManager.FinishGame += HandleFinish;

        // UI Related
        EventsManager.UpdateUI += UpdateUI;
    }

    private void OnDisable()
    {
        // Round related
        EventsManager.RoundStarted -= StartRound;
        EventsManager.RoundFinished -= FinishRound;

        EventsManager.EnemyReachedEnd -= TakeDamage;

        // Buying related
        EventsManager.BuyTurret -= TryBuyTurret;
        EventsManager.BaseSelected -= BaseHandling;

        // Game Loop related
        EventsManager.FinishGame -= HandleFinish;

        // UI Related
        EventsManager.UpdateUI -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        // Funciona incluso si el juego está pausado (Time.timeScale == 0)
        if (Input.GetMouseButtonDown(0))
        {
            CheckMenuSpriteClick();
        }
    }

    private void CheckMenuSpriteClick()
    {
        if (menuSpriteCollider == null) return;

        if (mainCam == null)
        {
            mainCam = Camera.main;
            if (mainCam == null) return;
        }

        Vector3 worldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit == menuSpriteCollider)
        {
            GoToMenu();
        }
    }

    public void GoToMenu()
    {
        // Muy importante: restaurar Time.timeScale si HandleFinish lo puso a 0
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void StartRound()
    {
        scManager.EnableStartButton(false);
        StartCoroutine(waveManager.LaunchWave(currentLevel.GetWave()));
    }

    private void FinishRound()
    {
        scManager.EnableStartButton(true);
        currentLevel.NextRound();
    }

    private void TakeDamage(int damage)
    {
        currentLevel.TakeDamage(damage);
    }

    private void HandleFinish(bool victory)
    {
        // TODO
        if (victory)
        {
            print("Ganaste!!!");
        }
        else
        {
            print("Derrota...");
        }

        scManager.EnableStartButton(false);

        Time.timeScale = 0;
    }

    private void BaseHandling(Base selectedBase)
    {
        scManager.DisplayMenu(selectedBase);
    }

    private void TryBuyTurret(GameObject turret)
    {
        Turret script = turret.GetComponent<Turret>();
        Base currentSelectedBase = BuyMenuTurretHolder.GetBoundBase();

        if (currentLevel.GetCurrentMoney() >= script.GetPrice())
        {
            currentLevel.SpendMoney(script.GetPrice());

            GameObject instance = Instantiate(turret, currentSelectedBase.transform);
            Turret instanceScript = instance.GetComponent<Turret>();
            instanceScript.transform.position += Vector3.forward;

            currentSelectedBase.BuildTurret(instance);
            scManager.CloseMenus();
        }
        else
        {
            print("Sin dinero");
        }
    }

    private void UpdateUI()
    {
        scManager.UpdateHP(currentLevel.GetCurrentHP());
        scManager.UpdateMoney(currentLevel.GetCurrentMoney());
    }
}