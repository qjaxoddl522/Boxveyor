using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private int gameLevel; //레벨 ID
    public void SetGameLevel(int n, bool isSet = true)
    {
        if (isSet)
            gameLevel = n;
        else
            gameLevel += n;
    }
    public int GetGameLevel() { return gameLevel; }

    //게임 진행 날 수(엔드리스)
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
    public void SetLife(int n, bool isSet = true, bool isRefresh = true)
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
        if (GameManager.Instance.isIngameScene && isRefresh)
            GameManager.Instance.RefreshLifeImage();
    }
    public int GetLifeNum() { return lifeNum; }

    //지금까지 분류한 박스의 수(진행 중인 게임 제외, 엔드리스)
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
        InitGame(true);
    }

    //게임 수치 초기화
    public void InitGame(bool isLifeRefresh = false)
    {
        SetBoxScoreTotal(0);
        SetLife(maxLifeNum, true, isLifeRefresh);
        SetDay(1);
    }
}
