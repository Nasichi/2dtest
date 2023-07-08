
using UnityEngine;

class Utils
{
    public static Vector2 vector_from_angle(float theta)
    {
        return new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)); // Trig is fun
    }
}
