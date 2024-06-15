using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchManager : MonoBehaviour
{
    private static TouchManager instance;
    public static TouchManager Instance
    {
        get { return instance; }
    }

    //대리자 클래스 선언 및 대리자 이름 할당
    public delegate void OnTouchEvent(Vector2 position, Collider2D collider);
    public event OnTouchEvent OnTouchDown;
    public event OnTouchEvent OnTouching;
    public event OnTouchEvent OnTouchUp;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        //터치 이벤트 처리 (모바일)
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                //터치 시작
                if (touch.phase == TouchPhase.Began)
                {
                    HandleTouchDown(touch.position);
                }
                //터치 종료
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    HandleTouchUp(touch.position);
                }
                //터치 중
                if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
                {
                    HandleTouching(touch.position);
                }
            }
        }

        //마우스 클릭 처리 (에디터 및 PC)
        //else if를 사용하지 않을 경우 터치할 때도 인식되어 메서드가 두 번씩 실행된다.
        else if (Input.GetMouseButtonDown(0))
        {
            HandleTouchDown(Input.mousePosition);
        }
        //클릭 종료
        else if (Input.GetMouseButtonUp(0))
        {
            HandleTouchUp(Input.mousePosition);
        }
        if (Input.GetMouseButton(0))
        {
            HandleTouching(Input.mousePosition);
        }
    }

    private void HandleTouchDown(Vector2 touchPosition)
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(touchPosition);
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        OnTouchDown?.Invoke(touchPosition, hitCollider); //OnTouchDown? : OnTouchDown이 null이 아닐 때만 이벤트 발생
    }

    private void HandleTouchUp(Vector2 touchPosition)
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(touchPosition);
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        OnTouchUp?.Invoke(touchPosition, hitCollider);
    }

    private void HandleTouching(Vector2 touchPosition)
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(touchPosition);
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        OnTouching?.Invoke(touchPosition, hitCollider);
    }

    //좌표를 충돌로 반환하는 메서드
    private Collider2D GetColliderAtPosition(Vector2 position)
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(position.x, position.y, Camera.main.nearClipPlane));
        return Physics2D.OverlapPoint(worldPosition);
    }
}
