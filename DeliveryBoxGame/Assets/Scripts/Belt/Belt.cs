using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Belt : MonoBehaviour
{
    public Belt prevBelt = null; //연결되어 있는 이전 벨트
    public Belt nextBelt = null; //연결되어 있는 다음 벨트
    public BoxItem boxItem; //현재 들고있는 박스
    public bool isBoxOn; //현재 벨트 위에 박스가 있는지 확인

    protected BoxManager boxManager;

    protected Animator beltAnimator;
    protected virtual void Start()
    {
        boxManager = FindObjectOfType<BoxManager>();

        beltAnimator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        //nextBelt로 박스 옮김
        if (boxItem != null && boxItem.box != null)
            StartCoroutine(StartBeltMove());

        beltAnimator.speed = (GameManager.Instance.GetIsPause()) ? 0 : GameManager.Instance.GetBeltSpeed();
    }

    //다음 벨트로 이동을 관할
    protected IEnumerator StartBeltMove()
    {
        isBoxOn = true; //박스 이동중인 상태로 만듦

        //(이전 벨트에 의해)현재 올라간 박스가 있음
        if (boxItem != null)
        {
            //다음 목적지 벨트가 있고 그 벨트에 박스가 없으면 이동시킴
            if (nextBelt != null && nextBelt.isBoxOn == false)
            {
                Vector3 nextBeltPosition = nextBelt.transform.position;

                nextBelt.isBoxOn = true; //다음 벨트를 미리 자리 차지하기
                
                while (boxItem.box.transform.position != nextBeltPosition)
                {
                    //일시정지 상태면 움직이지 않음
                    if (!GameManager.Instance.GetIsPause())
                    {
                        var step = GameManager.Instance.GetBeltSpeed() * Time.deltaTime;

                        boxItem.box.transform.position =
                            Vector2.MoveTowards(boxItem.transform.position, nextBeltPosition, step);
                    }
                    yield return null;
                }

                //이동 종료 후 박스 객체를 다음 벨트로 넘김
                nextBelt.boxItem = boxItem;
                isBoxOn = false;
                boxItem = null;
            }
        }
    }

    //다음 벨트 찾기
    protected Belt FindNextBelt(Vector3 direction)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 1f);
        if (hit.collider != null)
        {
            Belt belt = hit.collider.GetComponent<Belt>();

            //벨트가 있으면 벨트 객체 리턴
            if (belt != null)
                return belt;
        }
        //없으면 null 리턴
        return null;
    }
}
