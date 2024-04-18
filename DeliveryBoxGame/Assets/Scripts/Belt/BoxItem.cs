using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxItem : MonoBehaviour
{
    private static int _boxNum = 0; //박스 구분용 번호

    public int boxId;

    public GameObject box; //자신 박스
    public SpriteRenderer boxRenderer;

    public GameObject waybill; //운송장
    public SpriteRenderer waybillRenderer;

    private void Awake()
    {
        boxRenderer = GetComponent<SpriteRenderer>();
        waybill = transform.GetChild(0).gameObject;
        waybillRenderer = waybill.GetComponent<SpriteRenderer>();

        box = gameObject;
        box.name = $"Box {_boxNum++}";
    }
}
