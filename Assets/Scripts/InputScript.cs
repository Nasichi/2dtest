using UnityEngine;
using System.Collections;

public class GotoMouse : MonoBehaviour
{

    public float speed = 1.5f;
    private Vector3 target;

    Vector3 source_pos;

    void Start()
    {
        target = transform.position;
    }


    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target.z = transform.position.z;

            // rotate the player towards the click
            source_pos = gameObject.transform.position;
            transform.rotation = Utils.rotate_to_target(source_pos, target);
        }

        // Move the player towards the target, even if we stop clicking
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);


        // Center the camera on the player 
        if (Input.GetKey(KeyCode.Space))
        {
            Vector3 target_pos = transform.position;
            target_pos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = target_pos;
        }

       
    }

       
}