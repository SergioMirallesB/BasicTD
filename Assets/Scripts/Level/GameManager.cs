using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ScreenManager scManager;

    private void OnEnable()
    {
        // Round related
        EventsManager.RoundStarted += StartRound;
        EventsManager.RoundFinished += FinishRound;
        
        EventsManager.EnemyReachedEnd += TakeDamage;
        
        // Buying related
        EventsManager.BuyTurret += TryBuyTurret;
        EventsManager.SellTurret += SellTurret;
        EventsManager.BaseSelected += BaseHandling;
        EventsManager.DisplayInfoTurret += DisplayInfoTurret;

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
        EventsManager.SellTurret -= SellTurret;
        EventsManager.BaseSelected -= BaseHandling;
        EventsManager.DisplayInfoTurret -= DisplayInfoTurret;

        // Game Loop related
        EventsManager.FinishGame -= HandleFinish;

        // UI Related
        EventsManager.UpdateUI -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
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
        } else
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

    private void DisplayInfoTurret(GameObject turret, bool fromShop)
    {

        scManager.DisplayInfoTurret(turret, fromShop);

    }

    private void TryBuyTurret(GameObject turret)
    {

        Turret instanceScript = turret.GetComponent<Turret>();

        Base currentSelectedBase = BuyMenuTurretHolder.GetBoundBase();


        if (currentLevel.GetCurrentMoney() >= instanceScript.GetPrice())
        {
            currentLevel.SpendMoney(instanceScript.GetPrice());

            instanceScript.SetVisibleRange(false);
            instanceScript.Activate();

            instanceScript.transform.position += Vector3.forward;

            currentSelectedBase.BuildTurret(turret);

            scManager.CloseMenus();

        } else
        {
            print("Sin dinero");


        }
    }

    private void SellTurret(GameObject turret)
    {
        Base currentSelectedBase = BuyMenuTurretHolder.GetBoundBase();

        GameObject builtTurret = currentSelectedBase.GetBuiltTurret();

        currentLevel.GainMoney((int)(builtTurret.GetComponent<Turret>().GetPrice() * 0.75f));

        Destroy(builtTurret);
        currentSelectedBase.RemoveTurret();

        scManager.CloseMenus();

    }

    private void UpdateUI()
    {
        scManager.UpdateHP(currentLevel.GetCurrentHP());
        scManager.UpdateMoney(currentLevel.GetCurrentMoney());
    }

}
