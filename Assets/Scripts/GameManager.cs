using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ScreenManager scManager;

    private Base currentSelectedBase;

    private void OnEnable()
    {
        EventsManager.EnemyReachedEnd += TakeDamage;
        EventsManager.RoundFinished += FinishRound;
        EventsManager.BuyTurret += TryBuyTurret;
        EventsManager.BaseSelected += BaseHandling;
    }

    private void OnDisable()
    {
        EventsManager.EnemyReachedEnd -= TakeDamage;
        EventsManager.RoundFinished -= FinishRound;
        EventsManager.BuyTurret -= TryBuyTurret;
        EventsManager.BaseSelected -= BaseHandling;
    }

    private void Start()
    {
        scManager.UpdateLife(currentLevel.GetCurrentHP());
        scManager.UpdateMoney(currentLevel.GetCurrentMoney());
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

        scManager.UpdateLife(currentLevel.GetCurrentHP());

    }

    private void BaseHandling(Base selectedBase)
    {
        currentSelectedBase = selectedBase;
    }

    private void TryBuyTurret(GameObject turret)
    {

        Turret script = turret.GetComponent<Turret>();

        if (currentLevel.GetCurrentMoney() > script.GetPrice())
        {
            print("Comprada!");



            GameObject instance = Instantiate(turret);

            Turret instanceScript = instance.GetComponent<Turret>();

            instanceScript.transform.position = currentSelectedBase.transform.position + Vector3.back;

            currentSelectedBase.BuildTurret(instance);

            scManager.CloseMenus();

        }
    }

}
