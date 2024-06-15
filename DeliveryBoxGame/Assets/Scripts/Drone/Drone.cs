using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drone : MonoBehaviour
{
    //기체의 transform
    private Transform bodyTransform;
    //기체 애니메이터
    private Animator bodyAnimator;
    //폭탄의 transform
    private Transform bombTransform;

    /* 이동 */
    //속력
    public float droneSpeed;
    //첫 위치와 목표 x좌표
    private float originalX;
    private float targetX;
    //폭탄 목표 x좌표 (존재하지 않을 경우 -99)
    public float bombTargetX;
    //시퀀스
    Sequence moveSequence;

    //살아있는지 (혹은 폭발중)
    private bool isAlive = true;

    /* 파괴 */
    //이 시간동안 터치하면 파괴됨
    [SerializeField] private float touchDelay;
    private bool isPressing = false;
    private float pressStartTime;

    /* 폭탄 */
    //폭탄 떨구기 전 대기시간
    [SerializeField] private float bombDelay;

    /* 부유 */
    Sequence floatSequence;
    //위로 부유하는 거리
    private float floatDistance = 0.2f;
    //부유하는 데 걸리는 시간
    private float floatDuration = 2.0f;

    void Awake()
    {
        bodyTransform = transform.GetChild(0).transform;
        bodyAnimator = bodyTransform.GetComponent<Animator>();
        bombTransform = bodyTransform.GetChild(0).transform;

        moveSequence = DOTween.Sequence();
        floatSequence = DOTween.Sequence();
    }

    void Start()
    {
        originalX = transform.position.x;
        targetX = transform.position.x * -1;

        //일반 드론
        if (bombTargetX == -99)
        {
            //일반 드론은 폭탄을 들고 있을 수도 아닐 수도 있다
            bombTransform.gameObject.SetActive(Random.Range(0, 2) == 0);
            moveSequence.Append(transform.DOMoveX(targetX, Mathf.Abs(targetX - originalX) / droneSpeed)
                .SetEase(Ease.Linear)
                .OnComplete(PoolDestroy));
        }
        //폭탄 드론
        else
        {
            //첫 번째 이동
            moveSequence.Append(transform.DOMoveX(bombTargetX, Mathf.Abs(bombTargetX - originalX) / droneSpeed).SetEase(Ease.Linear));
            //지연 추가
            moveSequence.AppendInterval(bombDelay);
            //폭탄 떨어뜨리기 콜백
            moveSequence.AppendCallback(DropBomb);
            //두 번째 이동
            moveSequence.Append(transform.DOMoveX(targetX, Mathf.Abs(bombTargetX - targetX) / droneSpeed)
                .SetEase(Ease.Linear)
                .OnComplete(PoolDestroy));
        }
        Floating();
    }

    void Update()
    {
        if (isAlive)
        {
            //일시 정지에 따른 정지
            if (GameManager.Instance.GetIsPause())
            {
                if (moveSequence.IsPlaying())
                    moveSequence.Pause();
                if (floatSequence.IsPlaying())
                    floatSequence.Pause();
            }
            else
            {
                if (!moveSequence.IsPlaying())
                    moveSequence.Play();
                if (!floatSequence.IsPlaying())
                    floatSequence.Play();
            }
        }
    }

    private void OnTouchDown(Vector2 position, Collider2D collider)
    {
        if (collider != null && collider.gameObject == gameObject)
        {
            //터치 시작 전 조건 확인
            if (!GameManager.Instance.GetIsPause() && GameManager.Instance.GetGameProgress() == 1)
            {
                isPressing = true;
                pressStartTime = Time.time;
            }
        }
    }

    private void OnTouching(Vector2 position, Collider2D collider)
    {
        if (collider != null && collider.gameObject == gameObject)
        {
            if (!GameManager.Instance.GetIsPause() && GameManager.Instance.GetGameProgress() == 1)
            {
                //지속 시간동안 눌렀으면
                if (pressStartTime + touchDelay <= Time.time && isPressing && isAlive)
                {
                    ExplodeDrone();
                }
            }
            else
            {
                isPressing = false;
            }
        }
    }

    private void OnTouchUp(Vector2 position, Collider2D collider)
    {
        isPressing = false;
    }

    //폭탄 떨어지는 메서드 실행
    private void DropBomb()
    {
        bombTransform.parent = null;
        DroneBomb bomb = bombTransform.GetComponent<DroneBomb>();
        bomb.Drop(transform.GetChild(1).transform.position.y);
    }

    //부유
    private void Floating()
    {
        Vector3 originalBodyLocalPosition = bodyTransform.localPosition;

        //위로 이동하는 트위너
        Tweener floatUp = bodyTransform.DOLocalMoveY(originalBodyLocalPosition.y + floatDistance, floatDuration).SetEase(Ease.InOutSine);
        //아래로 이동하는 트위너
        Tweener floatDown = bodyTransform.DOLocalMoveY(originalBodyLocalPosition.y, floatDuration).SetEase(Ease.InOutSine);

        //시퀀스 반복
        floatSequence.Append(floatUp)
                     .Append(floatDown)
                     .SetLoops(-1, LoopType.Restart);
    }

    public void ExplodeDrone()
    {
        SoundManager.Instance.PlaySfx(SoundManager.Sfx.droneExplode);
        bodyAnimator.SetTrigger("explode");
        if (bombTransform.parent == bodyTransform) { bombTransform.gameObject.SetActive(false); }

        moveSequence.Pause();
        floatSequence.Pause();
        isAlive = false;
    }

    //애니메이션이 끝나면 오브젝트 풀로 되돌리기
    public void PoolDestroy()
    {
        moveSequence.Kill();
        floatSequence.Kill();
        Destroy(gameObject);
    }

    void OnEnable()
    {
        if (TouchManager.Instance != null)
        {
            TouchManager.Instance.OnTouchDown += OnTouchDown;
            TouchManager.Instance.OnTouching += OnTouching;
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
        TouchManager.Instance.OnTouching -= OnTouching;
        TouchManager.Instance.OnTouchUp -= OnTouchUp;
    }
}
