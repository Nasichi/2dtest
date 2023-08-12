using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 100;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Method to damage an enemy. Returns the current health after applying damage
    /// </summary>
    /// <param name="dmg">amount of damage</param>
    /// <returns> current health </returns>
    public float damage_enemy(float dmg)
    {
        health = health - dmg;
        return health;
    }
}
