using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnHandler : MonoBehaviour
{
    public int max_enemies = 3;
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


    void spawn_new_enemy()
    {
        Debug.Log("Spawning new enemy, Nr: " + (current_enemies+1).ToString());
        current_enemies += 1;
        GameObject enemy_object = Instantiate(sprite_prefab);

        // Calculate spawn location
        float random_range = Random.Range(2, 4);
        float angle = Random.Range(0, 360);
        Vector2 dir = Utils.vector_from_angle(angle);
        dir = dir * random_range;
        GameObject player_object = GameObject.FindGameObjectWithTag("Player");
        Vector3 enemy_position = new Vector3(dir.x, dir.y, player_object.transform.position.z);
        enemy_object.transform.position = player_object.transform.position + enemy_position;

        enemy_object.SetActive(true);
    }
}
