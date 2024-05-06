using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeltNormal : Belt
{
    private static int _beltNormalNum = 0; //구분용 벨트 번호

    private bool prevBeltFlag = false; //이전 벨트를 찾았는지에 대한 플래그 변수

    protected override void Start()
    {
        gameObject.name = $"Belt {_beltNormalNum++}";
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        //Debug.DrawRay(transform.position, transform.right, new Color(0, 1, 0));
        if (nextBelt == null)
            nextBelt = FindNextBelt(transform.right);
        else if (nextBelt.prevBelt == null)
            nextBelt.prevBelt = this;

        //코너 벨트 스프라이트 관리
        if (prevBelt != null && !prevBeltFlag)
        {
            //이전 벨트와의 각도차
            int angle = (int)(transform.rotation.eulerAngles.z - prevBelt.transform.rotation.eulerAngles.z);
            if (angle == 90 || angle == -270)
            {
                beltAnimator.SetTrigger("isCorner");
            }
            if (angle == -90 || angle == 270)
            {
                beltAnimator.SetTrigger("isCorner");
                transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * -1, transform.localScale.z);
            }
            prevBeltFlag = true; //한 번만 실행되어야 함
        }
    }
}
