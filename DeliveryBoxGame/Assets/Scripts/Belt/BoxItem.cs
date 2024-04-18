using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BoxItem : MonoBehaviour
{
    public GameObject box;

    private void Awake()
    {
        box = gameObject;
    }
}
