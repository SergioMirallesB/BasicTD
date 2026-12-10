
using System.Collections;
using UnityEngine;

public class HealerEnemy : Enemy
{

    [Header("Healer Related")] 
    [SerializeField] private float range = 5f;
    [SerializeField] private int healAmount = 3;
    [SerializeField] private float healSpeed = 1f;
    [SerializeField] private LayerMask enemiesLayer;

    void Start() 
    {
        
        StartCoroutine(RoutineHeal());

    }

    private IEnumerator RoutineHeal()
    {
        WaitForSeconds healWait = new WaitForSeconds(healSpeed);

        Collider2D[] collisions;

        while (true)
        {

            collisions = Physics2D.OverlapCircleAll(transform.position, range, enemiesLayer);

            foreach (Collider2D enemy in collisions)
            {

                Enemy script = enemy.GetComponentInChildren<Enemy>();

                if (script == null) continue;

                script.Heal(healAmount);

            }

            yield return healWait;

        }
    }


}