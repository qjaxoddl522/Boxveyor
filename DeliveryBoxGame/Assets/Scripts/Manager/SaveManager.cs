using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    //게임 진행 날 수
    private int day = 1;
    public void SetDay(int n, bool isSet = true)
    {
        if (isSet)
            day = n;
        else
            day += n;
    }
    public int GetDay() { return day; }

    public int maxLifeNum { get; } = 3;
    private int lifeNum; //남은 생명 수
    public void SetLife(int n, bool isSet = true)
    {
        if (isSet)
        {
            lifeNum = n;
        }
        else
        {
            if (n < 0 && GameManager.Instance.isIngameScene)
            {
                GameManager.Instance.DamageEffect();
            }
            lifeNum += n;
        }
        if (GameManager.Instance.isIngameScene)
            GameManager.Instance.RefreshLifeImage();
    }
    public int GetLifeNum() { return lifeNum; }

    //지금까지 분류한 박스의 수(진행 중인 게임 제외)
    private int boxScoreTotal = 0;
    public void SetBoxScoreTotal(int n, bool isSet = true) 
    {
        if (isSet)
            boxScoreTotal = n;
        else
            boxScoreTotal += n;
    }
    public int GetBoxScoreTotal() { return boxScoreTotal; }

    private static SaveManager instance;
    public static SaveManager Instance
    {
        get { return instance; }
    }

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

    void Start()
    {
        InitGame();
    }

    //게임 수치 초기화
    public void InitGame()
    {
        SetBoxScoreTotal(0);
        SetLife(maxLifeNum);
        SetDay(1);
    }
}
