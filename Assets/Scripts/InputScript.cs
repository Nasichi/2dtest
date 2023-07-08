using UnityEngine;
using System.Collections;

public class GotoMouse : MonoBehaviour
{

    public float speed = 1.5f;
    private Vector3 target;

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
        }
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Input.GetKey(KeyCode.Space))
        {
            Vector3 target_pos = transform.position;
            target_pos.z = Camera.main.transform.position.z;
            Camera.main.transform.position = target_pos;
        }

       
    }

       
}