using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyCollisionDetection : MonoBehaviour
{

    Enemy enemy;
    EnemySpawnHandler esh;
    private void Start()
    {
        var temp = GameObject.Find("EnemySpawner");
        esh = temp.GetComponent<EnemySpawnHandler>();
        enemy = GetComponentInParent<Enemy>();
    }

    // Used for collision detection without is Trigger on box collider 2d
    //public void OnCollisionEnter2D(Collision2D collision)
    //{
    //    Debug.Log("Hello world");
    //}
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger enter with " + collision.gameObject.name);

        if (collision.gameObject.tag == "Weapon")
        {
            float weapon_dmg = 11;
            float enemy_health = enemy.damage_enemy(weapon_dmg);
            Debug.Log("Enemy health after hit" + enemy_health.ToString());

            if (enemy_health < 0)
            {
                Debug.Log("Enemy dead af");
                Destroy(gameObject);
                esh.subtract_enemy_counter(1);
            }
            
        }
        
    }
}

