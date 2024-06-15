using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarknessManager : MonoBehaviour
{
    private Image darkImage;
    public bool isDark { get; private set; }

    Sequence fadeSequence;

    private static DarknessManager instance;
    public static DarknessManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        darkImage = transform.GetChild(0).GetComponent<Image>();
        isDark = false;
    }

    void Update()
    {
        if (fadeSequence != null && fadeSequence.IsActive())
        {
            if (GameManager.Instance.GetIsPause())
            {
                if (fadeSequence.IsPlaying())
                    fadeSequence.Pause();
            }
            else
            {
                if (!fadeSequence.IsPlaying())
                    fadeSequence.Play();
            }
        }
    }

    //암전시키는 메서드
    public void Darkness(float duration)
    {
        //기존 시퀀스가 있다면 종료
        if (fadeSequence != null)
        {
            fadeSequence.Kill();
            fadeSequence = null;
        }

        if (!isDark)
        {
            isDark = true;

            fadeSequence = DOTween.Sequence();
            fadeSequence.Append(darkImage.DOFade(1, 1).SetEase(Ease.InBounce));
            fadeSequence.AppendInterval(duration);
            fadeSequence.Append(darkImage.DOFade(0, 1).SetEase(Ease.InBounce)).OnComplete(() =>
            {
                isDark = false;
            });
        }
    }
}
