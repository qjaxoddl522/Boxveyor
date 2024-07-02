using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class BeltEnd : BeltNormal
{
    [SerializeField] private SpriteRenderer screen;
    [SerializeField] private Sprite[] screenSprite;
    [SerializeField] private Sprite[] exitSprite;

    private SpriteRenderer exitSpriteRenderer;
    //Screen 스프라이트
    public int screenSpr;

    //정답으로 인정되는 박스 ID 배열
    public int[] allowedBoxIDArray;

    private void Awake()
    {
        exitSpriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }

    protected override void Start()
    {
        base.Start();

        if (GameManager.Instance.isIngameScene)
        {
            //정답 박스 ID 중 하나를 출구 스프라이트로 지정
            screenSpr = allowedBoxIDArray[Random.Range(0, allowedBoxIDArray.Length)];
            if (screenSpr < 10)
            {
                screen.sprite = boxManager.patternNormalSprite[screenSpr];
            }
            else if (screenSpr < 20)
            {
                screen.sprite = boxManager.patternHidedSprite[screenSpr - 10];
            }
            else if (screenSpr < 30)
            {
                screen.sprite = boxManager.patternNormalSprite[boxManager.patternNormalSprite.Length - 1];
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        //(이전 벨트에 의해)현재 올라간 박스가 있는지
        if (boxItem != null)
        {
            //인게임 씬일 때만 판단, 게임이 진행중인지
            if (GameManager.Instance.isIngameScene && GameManager.Instance.GetGameProgress() == 1)
            {
                if (allowedBoxIDArray.Contains(boxItem.boxID))
                { //성공
                    CancelInvoke("SpriteRestore");
                    exitSpriteRenderer.sprite = exitSprite[1];
                    Invoke("SpriteRestore", 1f);

                    GameManager.Instance.SetBoxScore(1, false);
                    SoundManager.Instance.PlaySfx(SoundManager.Sfx.success);
                }
                else
                { //실패
                    SaveManager.Instance.SetLife(-1, false);
                    SoundManager.Instance.PlaySfx(SoundManager.Sfx.fail);

                    CancelInvoke("SpriteRestore");
                    exitSpriteRenderer.sprite = exitSprite[2];

                    //게임 오버
                    if (SaveManager.Instance.GetLifeNum() <= 0)
                    {
                        GameManager.Instance.SetGameProgress(2);
                        GameManager.Instance.SetBeltSpeed(0);
                        if (!SaveManager.Instance.isEndless)
                            GameManager.Instance.Invoke("GameOver_Classic", GameManager.Instance.gameEndInvokeTime);
                        else
                            GameManager.Instance.Invoke("GameOver_Endless", GameManager.Instance.gameEndInvokeTime);

                        //배경음 정지
                        SoundManager.Instance.FadeOutBgm(GameManager.Instance.gameEndInvokeTime);

                        //출구 고장 이펙트
                        GameObject effect = Instantiate(GameManager.Instance.smokeEffectPrefab, GameManager.Instance.effectGroup);
                        float distance = 0.5f;
                        effect.transform.position = transform.position - transform.right * distance;
                        exitSpriteRenderer.transform.DOShakePosition(1f, 0.05f, 10, 90, false, false).SetLoops(-1);
                    }
                    else
                    {
                        Invoke("SpriteRestore", 1f);
                    }
                }

                //스테이지 클리어
                if (FindObjectsOfType<BoxItem>().Length == 1 && SaveManager.Instance.GetLifeNum() > 0)
                {
                    GameManager.Instance.SetGameProgress(2);
                    if (!SaveManager.Instance.isEndless)
                        GameManager.Instance.Invoke("GameClear_Classic", GameManager.Instance.gameEndInvokeTime);
                    else
                        GameManager.Instance.Invoke("GameClear_Endless", GameManager.Instance.gameEndInvokeTime);

                    //배경음 정지
                    SoundManager.Instance.FadeOutBgm(GameManager.Instance.gameEndInvokeTime);
                }
            }
            boxManager.boxPool.Release(boxItem);
            isBoxOn = false;
            boxItem = null;
        }
    }

    //변경된 스프라이트 복구
    private void SpriteRestore()
    {
        exitSpriteRenderer.sprite = exitSprite[0];
    }
}
