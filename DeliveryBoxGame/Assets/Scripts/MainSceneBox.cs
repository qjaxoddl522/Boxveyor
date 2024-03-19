using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainSceneBox : MonoBehaviour
{
    public int direction;
    private void Awake()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}