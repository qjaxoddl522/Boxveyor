using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Belt : MonoBehaviour
{
    private static int _beltID = 0; //구분용 벨트 번호

    public Belt nextBelt = null; //연결되어 있는 다음 벨트
    public BoxItem boxItem; //현재 들고있는 박스
    public bool isBoxOn; //현재 벨트 위에 박스가 있는지 확인

    private BeltManager _beltManager;

    private void Start()
    {
        _beltManager = FindObjectOfType<BeltManager>();
        nextBelt = FindNextBelt();
        gameObject.name = $"Belt {_beltID++}";
    }

    private void Update()
    {
        //Debug.DrawRay(transform.position, transform.right, new Color(0, 1, 0));
        if (nextBelt == null)
            nextBelt = FindNextBelt();

        if (boxItem != null && boxItem.box != null)
            StartCoroutine(StartBeltMove());
    }

    //다음 벨트로 이동을 관할
    private IEnumerator StartBeltMove()
    {
        isBoxOn = true; //박스 이동중인 상태로 만듦
        
        //(이전 벨트에 의해)현재 올라간 박스가 있고, 다음 목적지 벨트가 있고 그 벨트에 박스가 없으면 이동시킴
        if (boxItem != null && nextBelt != null && nextBelt.isBoxOn == false)
        {
            Vector3 nextBeltPosition = nextBelt.transform.position;

            nextBelt.isBoxOn = true;

            float step = _beltManager.beltSpeed * Time.deltaTime;

            while (boxItem.box.transform.position != nextBeltPosition)
            {
                boxItem.box.transform.position = 
                    Vector3.MoveTowards(boxItem.transform.position, nextBeltPosition, step);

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
