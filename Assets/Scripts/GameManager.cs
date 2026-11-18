using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Level currentLevel;
    [SerializeField] private WaveManager waveManager;

    // TODO : [SerializeField] private ScreenManager scManager;

    private void Start()
    {

        startWave();

    }

    private void startWave()
    {

        StartCoroutine(waveManager.LaunchWave(currentLevel.GetWave()));

    }

}
