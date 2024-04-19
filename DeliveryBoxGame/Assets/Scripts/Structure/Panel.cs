using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel : MonoBehaviour
{
    public Belt connectedBelt; //스크린에 연결할 벨트

    private GameObject screen;
    private SpriteRenderer panelRenderer;
    private SpriteRenderer screenRenderer;
    public Sprite[] screenSprite;
    
    void Awake()
    {
        screen = transform.GetChild(0).gameObject;

        panelRenderer = GetComponent<SpriteRenderer>();
        screenRenderer = screen.GetComponent<SpriteRenderer>();
        screenRenderer.sortingOrder = panelRenderer.sortingOrder + 1;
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
                    screenRenderer.sprite = screenSprite[id - 1];
                }
                else
                { //불량물
                    screenRenderer.sprite = screenSprite[3];
                }
            }
            else
                screenRenderer.sprite = null;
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
