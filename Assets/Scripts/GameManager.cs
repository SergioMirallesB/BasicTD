using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ScreenManager scManager;

    private void OnEnable()
    {
        EventsManager.EnemyReachedEnd += TakeDamage;
    }

    private void OnDisable()
    {
        EventsManager.EnemyReachedEnd -= TakeDamage;
    }

    private void Start()
    {


        scManager.UpdateLife(currentLevel.GetCurrentHP());
        scManager.UpdateMoney(currentLevel.GetCurrentMoney());

        startWave();

    }

    private void startWave()
    {

        StartCoroutine(waveManager.LaunchWave(currentLevel.GetWave(), this));

    }

    public void TakeDamage(int damage)
    {

        currentLevel.TakeDamage(damage);

        scManager.UpdateLife(currentLevel.GetCurrentHP());

    }

}
