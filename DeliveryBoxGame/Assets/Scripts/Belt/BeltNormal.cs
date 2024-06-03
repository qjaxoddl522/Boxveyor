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

        //코너 벨트 애니메이션 관리
        if (prevBelt != null && !prevBeltFlag)
        {
            //이전 벨트의 각도
            int prevBeltAngle = getPrevBeltAngle(prevBelt.transform.position.x, prevBelt.transform.position.y);

            //이전 벨트와의 각도 차
            int angle = (int)(transform.rotation.eulerAngles.z - prevBeltAngle);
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

    private int getPrevBeltAngle(float prevx, float prevy)
    {
        float myx = transform.position.x; float myy = transform.position.y;

        //좌표차
        Vector2 coorDiff = new Vector2((int)myx - prevx, (int)myy - prevy);
        //리스트에서 주어진 좌표차에 대응하는 각도 찾기
        int angle = GameManager.Instance.angleTable.Find(tuple => tuple.Item1 == coorDiff).Item2;

        return angle;
    }
}
