using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewTankLoadingScreen : MonoBehaviour
{
    [Header("Escena a cargar")]
    public string targetSceneName = "BaseLevel";
    public float minimumLoadTime = 3.5f;

    [Header("Texto de carga")]
    public TMP_Text loadingText;
    public string loadingPrefix = "Cargando";

    [Header("Tanque y disparo por script")]
    public Transform tankBody;
    public Transform cannonOrMuzzle;
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;
    public float bulletAngleOffset = -90f;

    [Header("Partícula al destruir bala")]
    public GameObject hitParticlePrefab;
    public float particleLifetime = 2f;

    [Header("Ajustes de animación")]
    public float shotInterval = 0.8f;
    public float recoilAmount = 0.25f;
    public float recoverySpeed = 9f;
    public float idleBounceHeight = 0.04f;
    public float idleBounceSpeed = 3.5f;
    public bool tankFacesRight = true;

    private Vector3 tankBaseLocalPos;
    private Vector3 tankBaseLocalScale;
    private Vector3 cannonBaseLocalPos;

    private float shotTimer = 0f;
    private float timeCounter = 0f;

    private void Awake()
    {
        if (tankBody != null)
        {
            tankBaseLocalPos = tankBody.localPosition;
            tankBaseLocalScale = tankBody.localScale;
        }

        if (cannonOrMuzzle != null)
        {
            cannonBaseLocalPos = cannonOrMuzzle.localPosition;
        }
    }

    private void Start()
    {
        StartCoroutine(LoadNextScene());
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        timeCounter += dt;
        shotTimer += dt;

        UpdateTankAnimation(dt);

        if (shotTimer >= shotInterval)
        {
            shotTimer = 0f;
            FireTankAnimation();
        }
    }

    private void UpdateTankAnimation(float dt)
    {
        if (tankBody == null) return;

        float bounce = Mathf.Sin(timeCounter * idleBounceSpeed) * idleBounceHeight;
        Vector3 targetPos = tankBaseLocalPos + new Vector3(0f, bounce, 0f);

        tankBody.localPosition = Vector3.Lerp(tankBody.localPosition, targetPos, recoverySpeed * dt);
        tankBody.localScale = Vector3.Lerp(tankBody.localScale, tankBaseLocalScale, recoverySpeed * dt);

        if (cannonOrMuzzle != null)
        {
            cannonOrMuzzle.localPosition = Vector3.Lerp(
                cannonOrMuzzle.localPosition,
                cannonBaseLocalPos,
                recoverySpeed * dt
            );
        }
    }

    private void FireTankAnimation()
    {
        Vector3 backwardDir = tankFacesRight ? Vector3.left : Vector3.right;
        Vector3 forwardDir = tankFacesRight ? Vector3.right : Vector3.left;

        if (cannonOrMuzzle != null)
        {
            cannonOrMuzzle.localPosition = cannonBaseLocalPos + backwardDir * recoilAmount;
        }

        if (tankBody != null)
        {
            tankBody.localPosition = tankBaseLocalPos + backwardDir * (recoilAmount * 0.55f);
            tankBody.localScale = new Vector3(
                tankBaseLocalScale.x * 0.92f,
                tankBaseLocalScale.y * 1.07f,
                tankBaseLocalScale.z
            );
        }

        if (bulletPrefab != null)
        {
            Vector3 spawnPos = cannonOrMuzzle != null ? cannonOrMuzzle.position : transform.position;
            Quaternion baseRot = cannonOrMuzzle != null ? cannonOrMuzzle.rotation : Quaternion.identity;
            Quaternion finalRot = baseRot * Quaternion.Euler(0f, 0f, bulletAngleOffset);

            GameObject bullet = Instantiate(bulletPrefab, spawnPos, finalRot);

            if (hitParticlePrefab != null)
            {
                bullet.AddComponent<BulletImpactParticle>().Init(hitParticlePrefab, particleLifetime);
            }

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = forwardDir * bulletSpeed;
            }
            else
            {
                bullet.AddComponent<SimpleBulletMover>().Init(forwardDir * bulletSpeed);
            }

            Destroy(bullet, 2.5f);
        }
    }

    private IEnumerator LoadNextScene()
    {
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning("Target Scene Name está vacío en NewTankLoadingScreen.");
            yield break;
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetSceneName);
        if (asyncLoad == null)
        {
            Debug.LogError($"No se pudo cargar la escena '{targetSceneName}'. ");
            yield break;
        }

        asyncLoad.allowSceneActivation = false;

        float elapsed = 0f;
        float dotTimer = 0f;
        int dotsCount = 0;
        float visualProgress = 0f;
        float safeMinTime = Mathf.Max(0.1f, minimumLoadTime);

        while (!asyncLoad.isDone)
        {
            elapsed += Time.unscaledDeltaTime;
            dotTimer += Time.unscaledDeltaTime;

            if (dotTimer >= 0.3f)
            {
                dotTimer = 0f;
                dotsCount = (dotsCount + 1) % 4;
            }

            float targetProgress = asyncLoad.progress >= 0.9f
                ? 1f
                : Mathf.Clamp01(asyncLoad.progress / 0.9f);

            visualProgress = Mathf.MoveTowards(
                visualProgress,
                targetProgress,
                (1f / safeMinTime) * Time.unscaledDeltaTime
            );

            int percentage = Mathf.RoundToInt(visualProgress * 100f);
            string dots = new string('.', dotsCount);

            if (loadingText != null)
            {
                loadingText.text = $"{loadingPrefix}{dots} {percentage}%";
            }

            if (asyncLoad.progress >= 0.9f && elapsed >= minimumLoadTime && visualProgress >= 0.99f)
            {
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private class SimpleBulletMover : MonoBehaviour
    {
        private Vector3 velocity;

        public void Init(Vector3 vel)
        {
            velocity = vel;
        }

        private void Update()
        {
            transform.position += velocity * Time.unscaledDeltaTime;
        }
    }

    private class BulletImpactParticle : MonoBehaviour
    {
        private GameObject particlePrefab;
        private float lifetime;
        private bool isQuitting;

        public void Init(GameObject prefab, float life)
        {
            particlePrefab = prefab;
            lifetime = life;
        }

        private void OnApplicationQuit()
        {
            // Evita instanciar objetos cuando Unity detiene la escena o cambia de nivel
            isQuitting = true;
        }

        private void OnDestroy()
        {
            if (isQuitting || particlePrefab == null || !gameObject.scene.isLoaded) return;

            GameObject fx = Instantiate(particlePrefab, transform.position, Quaternion.identity);
            Destroy(fx, lifetime);
        }
    }
}