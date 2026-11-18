using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("Base Enemy Stats")]
    [SerializeField] private int maxHP;
    [SerializeField] private float speed;
    [SerializeField] private int damage;

    private int actualHP;

    [Header("Path Related")]
    private Transform[] pathToFollow;
    private int followingPoint = 0;

    private Coroutine movementCoroutine;

    private void Awake()
    {
        actualHP = maxHP;
    }

    public void SetPath(Path path)
    {
        pathToFollow = path.GetRoute();

        if (pathToFollow == null || pathToFollow.Length == 0) return;

        followingPoint = 0;

        transform.position = pathToFollow[0].position;

        // Iniciamos el movimiento
        if (movementCoroutine != null)
            StopCoroutine(movementCoroutine);

        movementCoroutine = StartCoroutine(MoveAlongPath());
    }

    private IEnumerator MoveAlongPath()
    {
        while (followingPoint < pathToFollow.Length - 1)
        {
            Vector3 targetPosition = pathToFollow[followingPoint + 1].position;

            while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
            {
                // Calculamos la dirección hacia el siguiente punto
                Vector3 direction = targetPosition - transform.position;

                // Calculamos el ángulo en 2D
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                // Creamos la rotación exclusivamente en Z
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);

                // Rotamos suavemente
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    360f * Time.deltaTime
                );

                // Movemos al enemigo
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    speed * Time.deltaTime
                );

                yield return null;
            }

            // Pasamos al siguiente punto
            followingPoint++;
        }

        // El enemigo ha llegado al final del camino
        OnPathCompleted();
    }

    private void OnPathCompleted()
    {
        Debug.Log("El enemigo ha llegado al final del camino");

        // Aquí puedes aplicar daño a la base y destruir al enemigo
        Destroy(gameObject);
    }
}