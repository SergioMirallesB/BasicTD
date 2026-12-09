
using System.Collections;
using UnityEngine;

public class HealerEnemy : Enemy
{

    [Header("Range")] 
    [SerializeField] private float range = 5f;
    [SerializeField] private int healAmount = 3;
    [SerializeField] private float healSpeed = 1f;

    void Awake()  
    {

        Heal();

    }

    private IEnumerator Heal()
    {
        WaitForSeconds healWait = new WaitForSeconds(healSpeed);

        while (true)
        {

            foreach (Collider2D enemy in Physics2D.OverlapCircleAll(transform.position, range, 10))
            {

                enemy.GetComponent<Enemy>().Heal(healAmount);

            }

            yield return healWait;

        }
    }


}