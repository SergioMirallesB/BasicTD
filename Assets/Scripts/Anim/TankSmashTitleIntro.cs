using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TankSmashTitleIntro : MonoBehaviour
{
    [Header("1. Escena destino")]
    public string menuSceneName = "MainMenu";
    public bool allowSkipWithSpaceOrEscape = true;

    [Header("2. Cámara que baja/cae al título")]
    public Camera introCamera;
    public Transform cameraStartPoint;
    public Transform cameraTargetPoint;
    public float cameraDropDuration = 1.4f;
    public float cameraLandingShake = 0.12f;
    public CameraDropDashVFX cameraDropDashVFX;

    [Header("3. Sprite del título")]
    public Transform titleTransform;
    public SpriteRenderer titleRenderer;
    public Sprite destroyedTitleSprite;
    public bool flyAwayTitleOnHit = true;
    public Vector2 titleFlyForce = new Vector2(8f, 10f);
    public float titleSpinSpeed = -420f;

    [Header("4. Tanque que pasa destrozando todo")]
    public Transform tankTransform;
    public Transform tankStartPoint;
    public Transform tankEndPoint;
    public float tankDelayAfterDrop = 0.6f;
    public float tankSpeed = 14f;
    public float tankNearDistance = 5f;
    public float impactShakeStrength = 0.35f;
    public float impactShakeDuration = 0.45f;

    [Header("5. Partículas de destrucción y polvo")]
    public ParticleSystem[] tankTrailParticles;
    public ParticleSystem[] smashParticles;
    public ParticleSystem[] triggerParticles;
    public bool triggerParticlesOnlyOnce = true;

    [Header("6. Fundido a negro")]
    public CanvasGroup blackFadeCanvasGroup;
    public float delayBeforeFade = 0.5f;
    public float fadeToBlackDuration = 1.0f;

    [Header("7. Efectos de sonido")]
    public AudioSource audioSource;
    public AudioClip tankPassSound;
    [Range(0f, 1f)] public float tankPassVolume = 1f;
    public AudioClip titleSmashSound;
    [Range(0f, 1f)] public float titleSmashVolume = 1f;

    private bool isFinishing = false;
    private bool titleSmashed = false;
    private bool tankNearSoundPlayed = false;
    private bool triggerParticlesPlayed = false;
    private Vector2 titleVelocity;
    private float currentShake = 0f;
    private Vector3 cameraLogicalPos;

    private void Awake()
    {
        if (introCamera == null)
            introCamera = Camera.main;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource.playOnAwake = false;

        if (introCamera != null && cameraStartPoint != null)
        {
            Vector3 start = cameraStartPoint.position;
            start.z = introCamera.transform.position.z;
            introCamera.transform.position = start;
            cameraLogicalPos = start;
        }
        else if (introCamera != null)
        {
            cameraLogicalPos = introCamera.transform.position;
        }

        if (tankTransform != null && tankStartPoint != null)
        {
            tankTransform.position = tankStartPoint.position;
        }

        if (blackFadeCanvasGroup != null)
        {
            blackFadeCanvasGroup.alpha = 0f;
            blackFadeCanvasGroup.blocksRaycasts = false;
        }
    }

    private void Start()
    {
        StartCoroutine(PlayIntroSequence());
    }

    private void Update()
    {
        if (allowSkipWithSpaceOrEscape && !isFinishing &&
            (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)))
        {
            StartCoroutine(FadeAndLoadMenu());
        }

        if (titleSmashed && flyAwayTitleOnHit && titleTransform != null)
        {
            float dt = Time.unscaledDeltaTime;
            titleVelocity.y -= 22f * dt; // Gravedad
            titleTransform.position += (Vector3)(titleVelocity * dt);
            titleTransform.Rotate(0f, 0f, titleSpinSpeed * dt);
        }

        // Aplicar sacudida de cámara
        if (introCamera != null)
        {
            if (currentShake > 0f)
            {
                Vector2 offset = Random.insideUnitCircle * currentShake;
                introCamera.transform.position = cameraLogicalPos + new Vector3(offset.x, offset.y, 0f);
                currentShake = Mathf.MoveTowards(currentShake, 0f, Time.unscaledDeltaTime * 1.2f);
            }
            else
            {
                introCamera.transform.position = cameraLogicalPos;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryPlayTriggerParticles(other.transform);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryPlayTriggerParticles(other.transform);
    }

    private void TryPlayTriggerParticles(Transform otherTransform)
    {
        if (triggerParticlesOnlyOnce && triggerParticlesPlayed)
            return;

        if (triggerParticles == null || triggerParticles.Length == 0)
            return;

        triggerParticlesPlayed = true;

        foreach (var ps in triggerParticles)
        {
            if (ps == null) continue;

            if (otherTransform != null)
            {
                ps.transform.position = otherTransform.position;
            }

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.Play();
        }
    }

    private IEnumerator PlayIntroSequence()
    {
        if (introCamera != null && cameraStartPoint != null && cameraTargetPoint != null)
        {
            Vector3 startPos = cameraStartPoint.position;
            Vector3 endPos = cameraTargetPoint.position;
            startPos.z = introCamera.transform.position.z;
            endPos.z = introCamera.transform.position.z;

            float elapsed = 0f;
            float duration = Mathf.Max(0.1f, cameraDropDuration);

            if (cameraDropDashVFX != null)
                cameraDropDashVFX.StartDashVFX();

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                float ease = t * t;
                cameraLogicalPos = Vector3.Lerp(startPos, endPos, ease);
                yield return null;
            }

            if (cameraDropDashVFX != null)
                cameraDropDashVFX.StopDashVFX();

            cameraLogicalPos = endPos;
            currentShake = cameraLandingShake;
        }

        yield return new WaitForSecondsRealtime(tankDelayAfterDrop);

        if (tankTrailParticles != null)
        {
            foreach (var ps in tankTrailParticles)
            {
                if (ps != null && !ps.isPlaying) ps.Play();
            }
        }

        if (tankTransform != null && tankStartPoint != null && tankEndPoint != null)
        {
            Vector3 start = tankStartPoint.position;
            Vector3 end = tankEndPoint.position;
            float distance = Vector3.Distance(start, end);
            float travelDuration = Mathf.Max(0.1f, distance / Mathf.Max(0.1f, tankSpeed));

            float elapsed = 0f;
            while (elapsed < travelDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / travelDuration);
                tankTransform.position = Vector3.Lerp(start, end, t);

                if (!tankNearSoundPlayed)
                {
                    float distToReference = titleTransform != null
                        ? Mathf.Abs(tankTransform.position.x - titleTransform.position.x)
                        : Vector3.Distance(tankTransform.position, end);

                    if (distToReference <= tankNearDistance)
                    {
                        tankNearSoundPlayed = true;
                        PlaySound(tankPassSound, tankPassVolume);
                    }
                }

                if (!titleSmashed && titleTransform != null)
                {
                    float distToTitle = Mathf.Abs(tankTransform.position.x - titleTransform.position.x);
                    if (distToTitle <= 0.8f)
                    {
                        SmashTitle();
                    }
                }

                yield return null;
            }
        }

        if (!tankNearSoundPlayed)
        {
            tankNearSoundPlayed = true;
            PlaySound(tankPassSound, tankPassVolume);
        }

        if (!titleSmashed)
        {
            SmashTitle();
        }

        yield return new WaitForSecondsRealtime(delayBeforeFade);

        yield return StartCoroutine(FadeAndLoadMenu());
    }

    private void SmashTitle()
    {
        titleSmashed = true;
        currentShake = impactShakeStrength;

        PlaySound(titleSmashSound, titleSmashVolume);

        if (smashParticles != null)
        {
            foreach (var ps in smashParticles)
            {
                if (ps != null) ps.Play();
            }
        }

        if (titleRenderer != null && destroyedTitleSprite != null)
        {
            titleRenderer.sprite = destroyedTitleSprite;
        }

        if (flyAwayTitleOnHit)
        {
            titleVelocity = titleFlyForce;
        }
        else if (titleRenderer != null && destroyedTitleSprite == null)
        {
            titleRenderer.enabled = false;
        }
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    private IEnumerator FadeAndLoadMenu()
    {
        if (isFinishing) yield break;
        isFinishing = true;

        if (cameraDropDashVFX != null)
            cameraDropDashVFX.SetActiveImmediate(false);

        if (blackFadeCanvasGroup != null)
        {
            blackFadeCanvasGroup.blocksRaycasts = true;
            float elapsed = 0f;
            float duration = Mathf.Max(0.05f, fadeToBlackDuration);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                blackFadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
                yield return null;
            }

            blackFadeCanvasGroup.alpha = 1f;
        }

        if (!string.IsNullOrEmpty(menuSceneName))
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }
}