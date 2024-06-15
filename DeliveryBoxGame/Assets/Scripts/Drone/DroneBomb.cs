using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DroneBomb : MonoBehaviour
{
    private Animator bombAnimator;
    private Tween dropTween;

    void Awake()
    {
        bombAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (dropTween != null && dropTween.IsActive())
        {
            //일시 정지에 따른 정지
            if (GameManager.Instance.GetIsPause())
            {
                if (dropTween.IsPlaying())
                    dropTween.Pause();
            }
            else
            {
                if (!dropTween.IsPlaying())
                    dropTween.Play();
            }
        }
    }

    //폭탄 떨어짐
    public void Drop(float targetY)
    {
        dropTween = transform.DOMoveY(targetY, 1).SetEase(Ease.InCubic).OnComplete(() =>
        {
            float darknessTime = GameManager.Instance.gameInfo.droneDarknessTime;
            //폭발 및 암전
            DarknessManager.Instance.Darkness(darknessTime);
            SoundManager.Instance.PlaySfx(SoundManager.Sfx.empExplode);
            bombAnimator.SetTrigger("explode");

            //드론 스폰 쿨타임 증가
            DroneSpawner.bombRemainTime += darknessTime;
            DroneSpawner.normalRemainTime += darknessTime;

            //모든 드론 파괴
            Drone[] drones = FindObjectsOfType<Drone>();
            foreach (Drone drone in drones)
            {
                drone.ExplodeDrone();
            }
        });
    }

    //애니메이션 종료 후 삭제
    public void DestoryBomb()
    {
        Destroy(gameObject);
    }
}
