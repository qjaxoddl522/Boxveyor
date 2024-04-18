using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Belt : MonoBehaviour
{
    private static int _beltNum = 0; //구분용 벨트 번호

    public Belt nextBelt = null; //연결되어 있는 다음 벨트
    public BoxItem boxItem; //현재 들고있는 박스
    public bool isBoxOn; //현재 벨트 위에 박스가 있는지 확인
    public bool isBeltEnd; //자신이 끝자락 벨트인지 확인

    private BeltManager _beltManager;
    private BoxManager _boxManager;

    private void Awake()
    {
        _beltManager = FindObjectOfType<BeltManager>();
        _boxManager = FindObjectOfType<BoxManager>();
        nextBelt = FindNextBelt();
        gameObject.name = $"Belt {_beltNum++}";
    }

    private void Update()
    {
        //Debug.DrawRay(transform.position, transform.right, new Color(0, 1, 0));
        if (nextBelt == null)
            nextBelt = FindNextBelt();

        if (boxItem != null && boxItem.box != null)
        {
            //벨트 끝부분이면 넘기지 않고 박스 삭제
            if (isBeltEnd)
            {
                isBoxOn = false;
                //_boxManager.DestroyBox(boxItem);
                _boxManager.boxPool.Release(boxItem);
                boxItem = null;
            }
            else 
                StartCoroutine(StartBeltMove());
        }
    }

    //다음 벨트로 이동을 관할
    private IEnumerator StartBeltMove()
    {
        isBoxOn = true; //박스 이동중인 상태로 만듦
        
        //(이전 벨트에 의해)현재 올라간 박스가 있고, 다음 목적지 벨트가 있고 그 벨트에 박스가 없으면 이동시킴
        if (boxItem != null && nextBelt != null && nextBelt.isBoxOn == false)
        {
            Vector3 nextBeltPosition = nextBelt.transform.position;

            nextBelt.isBoxOn = true; //다음 벨트를 미리 자리 차지하기

            float step = _beltManager.beltSpeed * Time.deltaTime;

            while (boxItem.box.transform.position != nextBeltPosition)
            {
                boxItem.box.transform.position = 
                    Vector2.MoveTowards(boxItem.transform.position, nextBeltPosition, step);

                yield return null;
            }

            //이동 종료 후 박스 객체를 다음 벨트로 넘김
            isBoxOn = false;
            nextBelt.boxItem = boxItem;
            boxItem = null;
        }
    }

    //다음 벨트 찾기
    private Belt FindNextBelt()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, 1f);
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
