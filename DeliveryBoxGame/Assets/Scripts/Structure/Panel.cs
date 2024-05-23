using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel : MonoBehaviour
{
    public Belt connectedBelt; //스크린에 연결할 벨트

    private GameObject _screen;
    private SpriteRenderer _panelRenderer;
    private SpriteRenderer _screenRenderer;
    public Sprite[] screenSprite;
    
    void Awake()
    {
        _screen = transform.GetChild(0).gameObject;

        _panelRenderer = GetComponent<SpriteRenderer>();
        _screenRenderer = _screen.GetComponent<SpriteRenderer>();
        _screenRenderer.sortingOrder = _panelRenderer.sortingOrder + 1;
    }

    void Update()
    {
        if (connectedBelt != null)
        {
            if (connectedBelt.boxItem != null)
            {
                var id = connectedBelt.boxItem.boxID;
                if (id < 10)
                { //일반 박스
                    _screenRenderer.sprite = screenSprite[id];
                }
                else if (id >= 10 && id < 20)
                { //불량물
                    _screenRenderer.sprite = screenSprite[3];
                }
            }
            else
                _screenRenderer.sprite = null;
        }
        else
            connectedBelt = FindBelt();
    }

    private Belt FindBelt()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        if (hit != null)
        {
            Belt belt = hit.GetComponent<Belt>();

            //벨트가 있으면 벨트 객체 리턴
            if (belt != null)
                return belt;
        }
        //없으면 null 리턴
        return null;
    }
}
