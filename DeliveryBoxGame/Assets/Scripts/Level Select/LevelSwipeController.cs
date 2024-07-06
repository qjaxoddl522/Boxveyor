using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelSwipeController : MonoBehaviour
{
    [Header("Page Setting")]
    [SerializeField] private int maxPage;
    private int currentPage;
    private Vector3 targetPos;
    [SerializeField] private Vector3 pageStep; //한 페이지의 길이
    [SerializeField] private RectTransform levelPagesRect;

    [Header("Page Tween")]
    [SerializeField] private float tweenTime;
    [SerializeField] private Ease easeType; //페이지 드래그시 필요한 최소 길이

    private float dragDistance;
    private Vector3 pressPosition;

    [Header("Bar")]
    [SerializeField] private Image[] barImage;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color notSelectedColor;

    [Header("Arrow")]
    [SerializeField] private Button prevBtn;
    [SerializeField] private Button nextBtn;

    void Awake()
    {
        dragDistance = Screen.width / 10;

        currentPage = SaveManager.Instance.gameData.lastPlayedStage / 9 + 1;
        levelPagesRect.localPosition += (currentPage - 1) * pageStep;
        targetPos = levelPagesRect.localPosition;
        UpdateBar();
        UpdateArrow();
    }

    //지정 페이지로 이동
    public void SelectPage(int page)
    {
        targetPos += (page - currentPage) * pageStep;
        currentPage = page;
        MovePage();
    }

    //이전 페이지로 이동
    public void Previous()
    {
        if (currentPage > 1)
        {
            targetPos -= pageStep;
            currentPage--;
            MovePage();
        }
    }

    //다음 페이지로 이동
    public void Next()
    {
        if (currentPage < maxPage)
        {
            targetPos += pageStep;
            currentPage++;
            MovePage();
        }
    }

    public void MovePage()
    {
        levelPagesRect.DOLocalMove(targetPos, tweenTime).SetEase(easeType);
        UpdateBar();
        UpdateArrow();
    }

    private void UpdateBar()
    {
        foreach (var item in barImage)
        {
            item.color = notSelectedColor;
        }
        barImage[currentPage - 1].color = selectedColor;
    }

    private void UpdateArrow()
    {
        prevBtn.interactable = currentPage != 1 ? true : false;
        nextBtn.interactable = currentPage != maxPage ? true : false;
    }

    private void OnTouchDown(Vector2 position, Collider2D collider)
    {
        pressPosition = position;
    }

    //뗄 때 스와이프 이동
    private void OnTouchUp(Vector2 position, Collider2D collider)
    {
        if (Mathf.Abs(position.x - pressPosition.x) > dragDistance)
        {
            if (position.x > pressPosition.x)
                Previous();
            else
                Next();
        }
        else
            MovePage();
    }

    void OnEnable()
    {
        if (TouchManager.Instance != null)
        {
            TouchManager.Instance.OnTouchDown += OnTouchDown;
            TouchManager.Instance.OnTouchUp += OnTouchUp;
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}이(가) TouchManager를 인식하지 못했습니다.");
        }
    }

    void OnDisable()
    {
        TouchManager.Instance.OnTouchDown -= OnTouchDown;
        TouchManager.Instance.OnTouchUp -= OnTouchUp;
    }
}
