using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeltManager : MonoBehaviour
{
    public static List<(Vector2, int)> angleTable = new List<(Vector2, int)>()
    {
        (new Vector2(0, 1), 90),
        (new Vector2(0, -1), 270),
        (new Vector2(1, 0), 0),
        (new Vector2(-1, 0), 180)
    };

    public static float beltSpeed = 1f;
}
