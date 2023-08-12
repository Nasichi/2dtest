using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class EnemySpawnHandler : MonoBehaviour
{
    public int max_enemies = 20;
    public int current_enemies = 0;
    private float time = 0.0f;
    public float spawn_check_period = 2f;

    public GameObject sprite_prefab;

    void Update()
    {
        time += Time.deltaTime;

        if (time >= spawn_check_period)
        {
            time = 0.0f;
            spawn_new_enemy_cond();
            // execute block of code here
        }
    }


    void spawn_new_enemy_cond()
    {
        if (current_enemies < max_enemies)
        {
            spawn_new_enemy();
        }
    }

    /// <summary>
    /// This method is used to calculate a random vector for the enemy spawning location
    /// </summary>
    /// <returns></returns>
    Vector2 calc_rand_enemy_spawn_position()
    {
        // Calculate spawn location
        float random_range = Random.Range(2, 4);
        float angle = Random.Range(0, 360);
        Vector2 dir = Utils.vector_from_angle(angle);
        dir = dir * random_range;
        return dir;
    }

    void spawn_new_enemy()
    {
        Debug.Log("Spawning new enemy, Nr: " + (current_enemies+1).ToString());
        add_enemy_counter(1);

        GameObject enemy_object = Instantiate(sprite_prefab);
        enemy_object.tag = "Enemy";

        Vector2 enemy_dir = calc_rand_enemy_spawn_position();
        GameObject player_object = GameObject.FindGameObjectWithTag("Player");
        Vector3 enemy_position = new Vector3(enemy_dir.x, enemy_dir.y, player_object.transform.position.z);
        enemy_object.transform.position = player_object.transform.position + enemy_position;

        BoxCollider2D bc = enemy_object.AddComponent<BoxCollider2D>();
        bc.isTrigger = true;

        enemy_object.AddComponent<MyCollisionDetection>();
        enemy_object.AddComponent<EnemyMovementScript>();
        enemy_object.AddComponent<Enemy>();

        enemy_object.SetActive(true);
    }

    public void add_enemy_counter(int num)
    {
        current_enemies += num;
    }

    public void subtract_enemy_counter(int num)
    {
        current_enemies -= num;
    }
}
