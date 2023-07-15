using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyCollisionDetection : MonoBehaviour
{

    // Used for collision detection without is Trigger on box collider 2d
    //public void OnCollisionEnter2D(Collision2D collision)
    //{
    //    Debug.Log("Hello world");
    //}
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger enter with " + collision.gameObject.name);
    }
}

