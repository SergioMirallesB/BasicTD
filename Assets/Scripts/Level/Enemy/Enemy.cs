using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    // DECLARACIÓN E INICIALIZACIÓN DE LAS VARIABLES
    //----------------------------------------------
    [Header("Base Enemy Stats")]
    [SerializeField] private int maxHP;
    [SerializeField] private float speed;
    [SerializeField] private int damage;
    [SerializeField] private Dictionary<LootEnum, int> drops;

    private int actualHP;

    [Header("Path Related")]
    private Transform[] pathToFollow;
    private int actualPoint = 0;

    private Coroutine movementCoroutine;

    [Header("Miscelaneous")]
    [SerializeField] private Slider hpBar;

    private bool dead = false; 


    //GETTERS Y SETTERS
    //----------------------------------------------
    public void SetPath(Path path)
    {
        this.pathToFollow = path.GetRoute();

    }

    // MÉTODOS DE UNITY
    //----------------------------------------------
    void Awake()
    {
        actualHP = maxHP;
        actualPoint = 0;

        hpBar.maxValue = maxHP;
        hpBar.value = actualHP;

        SfxController.Play(SoundEffects.EnemySpawnSfx);
    }

    // OTROS MÉTODOS
    //----------------------------------------------

        // Movimiento del enemigo por el mapa
    public void StartMovement()
    {
        if (pathToFollow == null || pathToFollow.Length == 0) return;

        // Rotación inicial hacia el siguiente punto
        Vector3 targetPosition = pathToFollow[actualPoint + 1].position;
        transform.rotation = CalculateRotation(targetPosition);


        // Inicio de la co-rutina de movimiento
        if (movementCoroutine != null) StopCoroutine(movementCoroutine);

        movementCoroutine = StartCoroutine(MoveAlongPath());
    }

        // Co-rutina del movimiento
    private IEnumerator MoveAlongPath()
    {
        while (actualPoint < pathToFollow.Length - 1)
        {

            Vector3 targetPosition = pathToFollow[actualPoint + 1].position;

            while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
            {
                // Rotamos el cuerpo
                transform.rotation = Quaternion.RotateTowards(transform.rotation, CalculateRotation(targetPosition), 360f * Time.deltaTime);

                // Movemos todo
                transform.parent.transform.position = Vector3.MoveTowards(transform.parent.transform.position, targetPosition, speed * Time.deltaTime);

                yield return null;

            }

            actualPoint++;
        }

        OnPathCompleted();
    }

        // Cuando el enemigo llega al final
    private void OnPathCompleted()
    {
        EventsManager.InvokeEnemyReachedEnd(damage);

        Die(false);
    }

        // Método de recibir daño
    public void TakeDamage(int damage)
    {
        this.actualHP -= damage;

        hpBar.value = actualHP;

        if (actualHP <= 0) Die(true);
    }

    public void Heal(int amount)
    {

        this.actualHP += amount;
        if (this.actualHP > this.maxHP) this.actualHP = this.maxHP;

        ParticleManager.Play(Particles.EnemyHeal, this.transform.position - new Vector3(0f, 0.4f, 0f), transform.parent.transform);
        hpBar.value = actualHP;

    }

        // Método de muerte, contemplamos si damos loot o no
    private void Die(bool loot)
    {
        if (dead) return;

        dead = true;



        if (loot)
        {
            SfxController.Play(SoundEffects.EnemyDeathSfx);
            ParticleManager.Play(Particles.EnemyDeath, this.transform.position);

            EventsManager.InvokeReceiveLoot(drops);

        }

        EventsManager.InvokeEnemyCountModified(-1);

        Destroy(transform.parent.gameObject);
    }

    // Cálculo de la rotación para mirar a una posición
    private Quaternion CalculateRotation (Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        return Quaternion.Euler(0f, 0f, angle - 90f);
    }
     

        // Devuelve el porcentaje del camino que lleva recorrido el enemigo
    public virtual float GetPathPercentage()
    {
        float lastPointTraveled = Vector2.Distance(this.transform.position, pathToFollow[actualPoint].position);

        return Path.GetPercentage(actualPoint, lastPointTraveled);
    }

    public void SliderChangeColor(Image fill)
    {
        float healthPercentage = hpBar.normalizedValue;

        if (healthPercentage >= 0.5f)
        {
            // Verde -> Amarillo
            float t = (healthPercentage - 0.5f) * 2f;
            fill.color = Color.Lerp(Color.yellow, Color.green, t);
        }
        else
        {
            // Amarillo -> Rojo
            float t = healthPercentage * 2f;
            fill.color = Color.Lerp(Color.red, Color.yellow, t);
        }
    }
}