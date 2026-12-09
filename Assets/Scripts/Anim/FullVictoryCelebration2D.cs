using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FullVictoryCelebration2D : MonoBehaviour
{
    [System.Serializable]
    public class FighterJetRoute
    {
        public string label = "Caza";
        public Transform jetTransform;
        public List<Transform> waypoints = new List<Transform>();
        public float moveSpeed = 9f;
        public float turnSpeed = 8f;
        public float bobAmplitude = 0.2f;
        public float bobFrequency = 5f;

        [Header("Confeti Instanciado (Prefab)")]
        public GameObject confettiPrefab;
        public Transform confettiSpawnPoint;
        public float confettiSpawnInterval = 0.12f;
        public float confettiLifeTime = 2.5f;

        [HideInInspector] public int currentWaypointIndex = 0;
        [HideInInspector] public bool finishedRoute = false;
        [HideInInspector] public float spawnTimer = 0f;

        // Posición real sobre la ruta (sin el vaivén visual)
        [HideInInspector] public Vector3 pathPos;
    }

    [System.Serializable]
    public class CheerPersonActor
    {
        public Transform transform;
        public SpriteRenderer spriteRenderer;
        public Vector2 enterOffset = new Vector2(0f, -1.2f);
        public float enterDuration = 0.35f;
        public float startDelay = 0f;
        public float jumpHeight = 0.45f;
        public float jumpSpeed = 7.5f;
        public float tiltAngle = 12f;
        public bool randomFlipX = true;

        [HideInInspector] public Vector3 finalPos;
        [HideInInspector] public Vector3 startPos;
        [HideInInspector] public float phase;
        [HideInInspector] public bool visibleAndCheering = false;
    }

    [Header("2 Cazas y su Recorrido")]
    public FighterJetRoute fighter1 = new FighterJetRoute { label = "Caza 1" };
    public FighterJetRoute fighter2 = new FighterJetRoute { label = "Caza 2" };

    [Header("Personitas Celebrando (Hurra)")]
    public List<CheerPersonActor> cheerPeople = new List<CheerPersonActor>();
    public float staggerBetweenPeople = 0.08f;
    public bool startCheeringWithJets = true;

    [Header("Texto de Victoria (TextMeshPro)")]
    public TextMeshProUGUI victoryTitleText;
    public bool overrideFontSize = true;
    public float titleFontSize = 150f;         // Tamaño grande de fuente
    public float titlePopMaxScale = 1.35f;     // Pico de escala elástica al aparecer
    public float titleFinalScale = 1.15f;      // Escala final del texto en escena
    public bool showTextWhenJetsFinish = true;
    public float delayBeforeTextAfterJets = 0.2f;
    public float idleFloatAmplitude = 6f;
    public float idleFloatFrequency = 2.2f;
    public float idleScalePulse = 0.04f;

    [Header("Sonido (Opcional)")]
    public AudioSource audioSource;
    public AudioClip flybyClip;
    public AudioClip cheerClip;
    public AudioClip victoryClip;

    private bool textAppeared = false;
    private Vector2 titleBasePos;

    private void Awake()
    {
        PrepareFighter(fighter1);
        PrepareFighter(fighter2);
        PrepareCheerPeople();

        if (victoryTitleText != null)
        {
            if (overrideFontSize)
                victoryTitleText.fontSize = titleFontSize;

            titleBasePos = victoryTitleText.rectTransform.anchoredPosition;
            victoryTitleText.transform.localScale = Vector3.zero;
            victoryTitleText.alpha = 0f;
        }
    }

    private void Start()
    {
        StartCoroutine(RunCelebrationSequence());
    }

    private void Update()
    {
        UpdateFighter(fighter1);
        UpdateFighter(fighter2);
        UpdateCheerPeople();
        AnimateVictoryTitleIdle();
    }

    private void PrepareFighter(FighterJetRoute jet)
    {
        jet.currentWaypointIndex = 0;
        jet.finishedRoute = false;
        jet.spawnTimer = 0f;

        if (jet.jetTransform != null)
            jet.pathPos = jet.jetTransform.position;
    }

    private void PrepareCheerPeople()
    {
        for (int i = 0; i < cheerPeople.Count; i++)
        {
            CheerPersonActor person = cheerPeople[i];
            if (person.transform == null) continue;

            person.finalPos = person.transform.position;
            person.startPos = person.finalPos + new Vector3(person.enterOffset.x, person.enterOffset.y, 0f);
            person.phase = Random.Range(0f, Mathf.PI * 2f);
            person.visibleAndCheering = false;

            if (person.startDelay <= 0f)
                person.startDelay = i * staggerBetweenPeople;

            if (person.randomFlipX && person.spriteRenderer != null)
                person.spriteRenderer.flipX = Random.value > 0.5f;

            person.transform.position = person.startPos;
            person.transform.localScale = Vector3.zero;
            person.transform.gameObject.SetActive(false);
        }
    }

    private void UpdateFighter(FighterJetRoute jet)
    {
        if (jet.jetTransform == null || jet.waypoints == null || jet.waypoints.Count == 0)
        {
            jet.finishedRoute = true;
            return;
        }

        if (jet.finishedRoute)
            return;

        Transform targetWp = jet.waypoints[jet.currentWaypointIndex];
        if (targetWp == null)
        {
            AdvanceWaypoint(jet);
            return;
        }

        Vector3 target = targetWp.position;
        Vector3 toTarget = target - jet.pathPos;

        // Rotación hacia el waypoint
        Vector3 dir = Vector3.right;
        if (toTarget.sqrMagnitude > 0.0001f)
        {
            dir = toTarget.normalized;
            float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
            jet.jetTransform.rotation = Quaternion.Lerp(
                jet.jetTransform.rotation, targetRot, jet.turnSpeed * Time.deltaTime);
        }

        // MoveTowards nunca se pasa del waypoint, así que siempre llega
        jet.pathPos = Vector3.MoveTowards(jet.pathPos, target, jet.moveSpeed * Time.deltaTime);

        // El vaivén es solo visual y no afecta a la llegada
        float wave = Mathf.Sin(Time.time * jet.bobFrequency) * jet.bobAmplitude;
        Vector3 perp = new Vector3(-dir.y, dir.x, 0f);
        jet.jetTransform.position = jet.pathPos + perp * wave;

        SpawnConfettiInstance(jet);

        if ((jet.pathPos - target).sqrMagnitude <= 0.0001f)
            AdvanceWaypoint(jet);
    }

    private void SpawnConfettiInstance(FighterJetRoute jet)
    {
        if (jet.confettiPrefab == null) return;

        jet.spawnTimer += Time.deltaTime;
        if (jet.spawnTimer >= jet.confettiSpawnInterval)
        {
            jet.spawnTimer = 0f;

            Transform origin = jet.confettiSpawnPoint != null ? jet.confettiSpawnPoint : jet.jetTransform;
            GameObject instance = Instantiate(jet.confettiPrefab, origin.position, Quaternion.identity);

            ParticleSystem ps = instance.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }

            Destroy(instance, jet.confettiLifeTime);
        }
    }

    private void AdvanceWaypoint(FighterJetRoute jet)
    {
        jet.currentWaypointIndex++;
        if (jet.currentWaypointIndex >= jet.waypoints.Count)
        {
            jet.finishedRoute = true;
        }
    }

    private IEnumerator SpawnCheerPeopleRoutine()
    {
        if (audioSource != null && cheerClip != null)
            audioSource.PlayOneShot(cheerClip);

        foreach (CheerPersonActor person in cheerPeople)
        {
            if (person.transform == null) continue;
            StartCoroutine(AnimateSinglePersonEntry(person));
            yield return new WaitForSeconds(staggerBetweenPeople);
        }
    }

    private IEnumerator AnimateSinglePersonEntry(CheerPersonActor person)
    {
        if (person.startDelay > 0f)
            yield return new WaitForSeconds(person.startDelay * 0.25f);

        person.transform.gameObject.SetActive(true);
        float elapsed = 0f;
        float dur = Mathf.Max(0.1f, person.enterDuration);

        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / dur);
            float eased = 1f - Mathf.Pow(1f - p, 3f);

            person.transform.position = Vector3.Lerp(person.startPos, person.finalPos, eased);
            person.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, eased);
            yield return null;
        }

        person.transform.position = person.finalPos;
        person.transform.localScale = Vector3.one;
        person.visibleAndCheering = true;
    }

    private void UpdateCheerPeople()
    {
        float t = Time.time;

        for (int i = 0; i < cheerPeople.Count; i++)
        {
            CheerPersonActor person = cheerPeople[i];
            if (!person.visibleAndCheering || person.transform == null) continue;

            float cycle = Mathf.Abs(Mathf.Sin(t * person.jumpSpeed + person.phase));
            float yJump = cycle * person.jumpHeight;

            person.transform.position = new Vector3(
                person.finalPos.x,
                person.finalPos.y + yJump,
                person.finalPos.z
            );

            float tilt = Mathf.Sin(t * person.jumpSpeed * 2f + person.phase) * person.tiltAngle;
            person.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);

            float stretch = Mathf.Lerp(0.92f, 1.12f, cycle);
            float squash = Mathf.Lerp(1.08f, 0.94f, cycle);
            person.transform.localScale = new Vector3(squash, stretch, 1f);
        }
    }

    private IEnumerator RunCelebrationSequence()
    {
        if (audioSource != null && flybyClip != null)
            audioSource.PlayOneShot(flybyClip);

        if (startCheeringWithJets)
            StartCoroutine(SpawnCheerPeopleRoutine());

        if (showTextWhenJetsFinish)
        {
            while (!fighter1.finishedRoute || !fighter2.finishedRoute)
            {
                yield return null;
            }
            yield return new WaitForSeconds(delayBeforeTextAfterJets);
        }
        else
        {
            yield return new WaitForSeconds(0.8f);
        }

        if (!startCheeringWithJets)
            StartCoroutine(SpawnCheerPeopleRoutine());

        yield return StartCoroutine(ShowVictoryTitle());
        textAppeared = true;
    }

    private IEnumerator ShowVictoryTitle()
    {
        if (victoryTitleText == null) yield break;

        if (audioSource != null && victoryClip != null)
            audioSource.PlayOneShot(victoryClip);

        victoryTitleText.alpha = 1f;
        float duration = 0.6f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / duration);

            float scale;
            if (p < 0.65f)
            {
                float k = p / 0.65f;
                scale = Mathf.Lerp(0f, titlePopMaxScale, 1f - Mathf.Pow(1f - k, 2f));
            }
            else
            {
                float k = (p - 0.65f) / 0.35f;
                scale = Mathf.Lerp(titlePopMaxScale, titleFinalScale, Mathf.Sin(k * Mathf.PI * 0.5f));
            }

            victoryTitleText.transform.localScale = Vector3.one * scale;
            yield return null;
        }

        victoryTitleText.transform.localScale = Vector3.one * titleFinalScale;

        textAppeared = true;

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("MainMenu");
    }

    private void AnimateVictoryTitleIdle()
    {
        if (!textAppeared || victoryTitleText == null) return;

        float yOffset = Mathf.Sin(Time.time * idleFloatFrequency) * idleFloatAmplitude;
        victoryTitleText.rectTransform.anchoredPosition = titleBasePos + new Vector2(0f, yOffset);

        float pulse = titleFinalScale + Mathf.Sin(Time.time * (idleFloatFrequency * 1.2f)) * idleScalePulse;
        victoryTitleText.transform.localScale = Vector3.one * pulse;
    }
}