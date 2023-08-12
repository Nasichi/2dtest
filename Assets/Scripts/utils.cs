
using UnityEngine;

class Utils
{

    public static Vector2 vector_from_angle(float theta)
    {
        return new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)); // Trig is fun
    }

    /// <summary>
    /// Method to calculation the rotation between a source and a target vector3
    /// </summary>
    /// <param name="source">Source of the rotation</param>
    /// <param name="target">Target the source object should rotate towards</param>
    /// <returns>Quaternion</returns>
    public static Quaternion rotate_to_target(Vector3 source, Vector3 target)
    {
        Vector3 temp;
        // source: https://discussions.unity.com/t/rotate-object-weapon-towards-mouse-cursor-2d/1172
        // TODO where does the z. come from?
        temp.z = 5.23f;
        temp.x = source.x - target.x;
        temp.y = source.y - target.y;

        // TODO creating new float here may be inefficient?
        float angle = Mathf.Atan2(temp.y, temp.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0, 0, angle);
    }
}
