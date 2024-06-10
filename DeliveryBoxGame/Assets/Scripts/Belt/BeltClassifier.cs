using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BeltClassifier : Belt
{
    //구분용 벨트 번호
    private static int _beltClassifierNum = 0;

    //이동 가능한 다음 벨트의 방향과 벨트 인스턴스
    public List<int> nextBeltDirection { get; set; } = new List<int>();
    public List<Belt> nextBeltList;

    //현재 가리키는 벨트, 방향의 인덱스값
    private int nextBeltIdx = 0;

    protected override void Start()
    {
        gameObject.name = $"Classifier {_beltClassifierNum++}";
        base.Start();

        beltAnimator.SetTrigger("isClassifier");
    }

    protected override void Update()
    {
        base.Update();

        //nextBelt, nextBelt의 prevBelt 지정
        if (nextBeltList.Count == 0)
        {
            foreach (var dir in nextBeltDirection)
            {
                Vector3 vec = Quaternion.Euler(0, 0, dir) * transform.right;
                nextBeltList.Add(FindNextBelt(vec));
            }
            //초기 방향 설정
            transform.rotation = Quaternion.Euler(0, 0, nextBeltDirection[nextBeltIdx]);
        }
        else if (nextBeltList[0].prevBelt == null)
        {
            foreach (var belt in nextBeltList)
            {
                belt.prevBelt = this;
            }
        }

        //터치 이벤트 실행 조건
        if (Input.GetMouseButtonDown(0) && GameManager.Instance.GetGameProgress() == 1
            && !GameManager.Instance.GetIsPause())
        {
            //화면 상의 좌표를 가져와서 월드 좌표로 변환
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            //좌표의 오브젝트 찾기
            Collider2D hit = Physics2D.OverlapPoint(pos);

            //클릭됐을 경우 방향 전환
            if (hit != null && hit.gameObject == gameObject)
            {
                OnTouchDown();
            }
        }

        //내 담당 박스가 없을 때만 실질적으로 nextBelt 변경
        //isBoxOn은 이전 벨트에 있는지까지 고려되므로 조건에 적합하지 않음
        if (boxItem == null)
            nextBelt = nextBeltList[nextBeltIdx];
    }

    //터치 이벤트
    private void OnTouchDown()
    {
        nextBeltIdx = (nextBeltIdx + 1) % (nextBeltList.Count);
        transform.rotation = Quaternion.Euler(0, 0, nextBeltDirection[nextBeltIdx]);

        SoundManager.Instance.PlaySfx(SoundManager.Sfx.classifier);
    }
}
