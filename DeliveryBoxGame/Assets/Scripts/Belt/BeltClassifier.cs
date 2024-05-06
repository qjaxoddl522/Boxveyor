using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeltClassifier : Belt
{
    private static int _beltClassifierNum = 0; //구분용 벨트 번호

    private List<int> nextBeltDirection = new List<int>(); //이동 가능한 다음 벨트의 각도
    //private int nextDirectionIdx = 0; //다음 벨트 방향 인덱스(nextBeltDirection에 사용)

    protected override void Start()
    {
        gameObject.name = $"Classifier {_beltClassifierNum++}";
        base.Start();

        beltAnimator.SetTrigger("isClassifier");
        Debug.Log("nextBeltDirection : " + string.Join(", ", nextBeltDirection));
    }

    protected override void Update()
    {
        base.Update();
    }
}
