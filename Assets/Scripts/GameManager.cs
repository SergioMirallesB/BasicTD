using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ScreenManager scManager;

    private void OnEnable()
    {
        EventsManager.EnemyReachedEnd += TakeDamage;
        EventsManager.RoundFinished += FinishRound;
    }

    private void OnDisable()
    {
        EventsManager.EnemyReachedEnd -= TakeDamage;
        EventsManager.RoundFinished -= FinishRound;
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

    public void FinishRound()
    {

        scManager.EnableStartButton(true);

        currentLevel.NextRound();

    }


    public void TakeDamage(int damage)
    {

        currentLevel.TakeDamage(damage);

        scManager.UpdateLife(currentLevel.GetCurrentHP());

    }

}
