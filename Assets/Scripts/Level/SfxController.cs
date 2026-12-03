
using UnityEngine;

public enum SoundEffects
{
    // Bullets
    ExplotionSfx,

    // Turrets
    DefaultShootSfx,
    SniperSfx,

    // Base
    BaseIntSfx,
    BuildingSfx,
    SellSfx,

    // Enemies
    EnemySpawnSfx,
    EnemyDeathSfx,

    // UI
    ButtonSfx,
    MenuOpenSfx,
    MenuCloseSfx,

    // Others
    LoseLifeSfx,


}

public class SfxController : MonoBehaviour
{
    private static SfxController Instance;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSrc;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip[] sfx;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public static void Play(SoundEffects sound)
    {
        if (Instance == null)
        {
            Debug.LogWarning("SfxController hasn't been initialized!");
            return;
        }

        int index = (int)sound;

        if (index < 0 || index >= Instance.sfx.Length)
        {
            Debug.LogWarning("Sound effect not found: " + sound);
            return;
        }

        AudioClip clip = Instance.sfx[index];

        if (clip != null)
        {
            Instance.audioSrc.PlayOneShot(clip);
        }
    }
}
