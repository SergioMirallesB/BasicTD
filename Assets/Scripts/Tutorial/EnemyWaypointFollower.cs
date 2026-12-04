using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyWaypointFollower : MonoBehaviour
{
    public static string pendingSceneToLoad = "BaseLevel";

    [Header("Puntos de ruta en orden")]
    public Transform[] waypoints;

    [Header("Panel y botón al llegar al último punto")]
    public GameObject goToGamePanel;
    public bool useLoadingScene = false;
    public string loadingSceneName = "PantallaCarga";
    public string gameSceneName = "BaseLevel";

    [Header("Movimiento y vida")]
    public float moveSpeed = 2.5f;
    public int maxHealth = 50;
    public bool destroyAtEnd = true;

    private int currentIndex = 0;
    private int currentHealth;
    private bool reachedLastWaypoint = false;

    private void Awake()
    {
        currentHealth = maxHealth;
        if (goToGamePanel != null)
        {
            goToGamePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0 || currentIndex >= waypoints.Length)
            return;

        Transform target = waypoints[currentIndex];
        if (target == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
        {
            int arrivedIndex = currentIndex;
            currentIndex++;

           
            if (!reachedLastWaypoint && arrivedIndex == waypoints.Length - 1)
            {
                reachedLastWaypoint = true;

                if (goToGamePanel != null)
                {
                    goToGamePanel.SetActive(true);
                }

                if (destroyAtEnd)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

   
    public void IrAlJuego()
    {
        StaticController.GetPersistentData().completedTutorial = true;
        SaveSystem.Save(StaticController.GetPersistentData());

        if (useLoadingScene && !string.IsNullOrEmpty(loadingSceneName))
        {
            pendingSceneToLoad = gameSceneName;
            SceneManager.LoadScene(loadingSceneName);
        }
        else
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}