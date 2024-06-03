using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxItem : MonoBehaviour
{
    private static int _boxNum = 0; //박스 구분용 번호

    public int boxID = 0;

    public GameObject box; //자신 박스
    public SpriteRenderer boxRenderer;

    public GameObject pattern; //운송장
    public SpriteRenderer patternRenderer;

    void Awake()
    {
        pattern = transform.GetChild(0).gameObject;

        boxRenderer = GetComponent<SpriteRenderer>();
        patternRenderer = pattern.GetComponent<SpriteRenderer>();

        box = gameObject;
        box.name = $"Box {_boxNum++}";
    }
}
