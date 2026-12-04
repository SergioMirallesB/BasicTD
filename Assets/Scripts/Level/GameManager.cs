using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        EventsManager.ReceiveLoot += HandleLoot;
        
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
        EventsManager.ReceiveLoot -= HandleLoot;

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
        ParticleManager.Play(Particles.LoseLife, Vector3.zero);
        SfxController.Play(SoundEffects.LoseLifeSfx);
        currentLevel.TakeDamage(damage);

    }

    private void HandleFinish(bool victory)
    {
        // TODO
        if (victory)
        {
            StaticController.GetPersistentData().lastCompletedLevel ++;
            SaveSystem.Save(StaticController.GetPersistentData());
            SceneManager.LoadScene("SiguienteNivel");


        } else
        {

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

            SfxController.Play(SoundEffects.BuildingSfx);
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

    public void BtnClicSfx()
    {

        SfxController.Play(SoundEffects.ButtonSfx);

    }

    private void SellTurret(GameObject turret)
    {

        SfxController.Play(SoundEffects.SellSfx);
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


    private void HandleLoot(Dictionary<LootEnum, int> loot)
    {

        foreach (KeyValuePair<LootEnum, int > drop in loot)
        {

            switch (drop.Key)
            {
                case LootEnum.Money:

                    currentLevel.GainMoney(drop.Value);

                    break;

                default:

                    print("No expected item");

                    break;


            }

        }

    }
}
