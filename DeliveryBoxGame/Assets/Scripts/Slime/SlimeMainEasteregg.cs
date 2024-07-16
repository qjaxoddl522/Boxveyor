using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SlimeMainEasteregg : MonoBehaviour
{
    private float speed = 1.1f;

    private Animator animator;
    private float targetX;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        targetX = transform.position.x * -1;
    }

    void Update()
    {
        //목표 지점에 거의 도달했는지 확인
        if (Mathf.Abs(transform.position.x - targetX) > 0.1f)
        {
            float newX = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
        else
        {
            animator.SetTrigger("Melt");
        }
    }

    //터치 이벤트
    private void OnTouchDown(Vector2 position, Collider2D collider)
    {
        //터치 시 사라지며 업적 달성
        if (collider != null && collider.gameObject == gameObject)
        {
            targetX = transform.position.x;
            GPGSManager.UnlockAchievement(GPGSIds.achievement_7);
        }
    }

    private void MeltEnd()
    {
        Destroy(gameObject);
    }

    private void OnEnable()
    {
        TouchManager.Instance.OnTouchDown += OnTouchDown;
    }

    private void OnDisable()
    {
        TouchManager.Instance.OnTouchDown -= OnTouchDown;
    }
}
