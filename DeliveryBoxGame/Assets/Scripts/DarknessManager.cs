using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DarknessManager : MonoBehaviour
{
    private Image darkImage;
    public bool isDark { get; private set; }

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

    //암전시키는 메서드
    public void Darkness(float duration)
    {
        if (!isDark)
        {
            isDark = true;

            darkImage.DOFade(1, 1).SetEase(Ease.InBounce).OnComplete(() =>
            {
                Sequence sequence = DOTween.Sequence();
                sequence.AppendInterval(duration);
                sequence.Append(darkImage.DOFade(0, 1).SetEase(Ease.InBounce)).OnComplete(() =>
                {
                    isDark = false;
                });
            });
        }
    }
}
