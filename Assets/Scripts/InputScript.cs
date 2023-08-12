using UnityEngine;
using System.Collections;

public class InputScript : MonoBehaviour
{

    public float speed = 1.5f;
    private Vector3 player_target;
    private Vector3 weapon_target;

    public Animator animator;

    Vector3 source_pos;

    public GameObject weapon;

    void Start()
    {
        player_target = transform.position;

    }
     

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            player_target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            player_target.z = transform.position.z;

            // rotate the player towards the click
            source_pos = gameObject.transform.position;
            transform.rotation = Utils.rotate_to_target(source_pos, player_target);
        }

        if (!animator.GetBool("attack_animation"))
        {
            // Move the player towards the target, even if we stop clicking
            transform.position = Vector3.MoveTowards(transform.position, player_target, speed * Time.deltaTime);
        }



        // Center the camera on the player 
        if (Input.GetKey(KeyCode.Space))
        {
            Vector3 target_pos = transform.position;
            target_pos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = target_pos;
        }

        check_attack_click();


       
    }

    void check_attack_click()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            Vector3 weapon_source_position = weapon.transform.position;
            weapon_target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            weapon_target.z = weapon.transform.position.z;
            weapon.transform.rotation = Utils.rotate_to_target(weapon_source_position, weapon_target);

            animator.SetBool("attack_animation", true);
        } else
        {
            animator.SetBool("attack_animation", false);
        }


    }
       
}