using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxItem : MonoBehaviour
{
    public GameObject box;

    private void Awake()
    {
        box = gameObject;
    }
}
