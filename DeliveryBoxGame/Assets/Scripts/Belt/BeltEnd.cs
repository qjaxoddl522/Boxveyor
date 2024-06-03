using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BeltEnd : BeltNormal
{
    [SerializeField] private SpriteRenderer screen;
    [SerializeField] private Sprite[] screenSprite;

    //Screen 스프라이트
    public int exitSpr;

    //정답으로 인정되는 박스 ID 배열
    public int[] allowedBoxIDArray;

    protected override void Start()
    {
        base.Start();

        if (GameManager.Instance.isIngame)
        {
            //정답 박스 ID 중 하나를 출구 스프라이트로 지정
            exitSpr = allowedBoxIDArray[Random.Range(0, allowedBoxIDArray.Length)];
            if (exitSpr < 10)
            {
                screen.sprite = boxManager.patternNormalSprite[exitSpr];
            }
            else if (exitSpr < 20)
            {
                screen.sprite = boxManager.patternHidedSprite[exitSpr - 10];
            }
            else if (exitSpr < 30)
            {
                screen.sprite = boxManager.patternNormalSprite[boxManager.patternNormalSprite.Length - 1];
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        //(이전 벨트에 의해)현재 올라간 박스가 있음
        if (boxItem != null)
        {
            if (GameManager.Instance.isIngame)
            {
                if (allowedBoxIDArray.Contains(boxItem.boxID))
                { //성공
                    
                }
                else
                { //실패
                    GameManager.Instance.controlLife(-1);
                }
            }

            boxManager.boxPool.Release(boxItem);
            isBoxOn = false;
            boxItem = null;
        }
    }
}
