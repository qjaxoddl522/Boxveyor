using DG.Tweening;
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
        InitGame(true);
    }

    //게임 수치 초기화
    public void InitGame(bool isLifeRefresh = false)
    {
        SetBoxScoreTotal(0);
        SetLife(maxLifeNum, true, isLifeRefresh);
        SetDay(1);
    }

    public Dictionary<int, string[]> ReadCSVData(TextAsset csvFile)
    {
        //불러오면서 마지막줄 공백 제거
        string csvRawText = csvFile.text.Substring(0, csvFile.text.Length - 1);

        //키 값(talkID)에 집어넣을 대사 내용
        Dictionary<int, string[]> data = new Dictionary<int, string[]>();
        int talkID = 0;
        List<string> stringList = new List<string>();

        string[] rows = csvRawText.Split('\n');

        //맨 윗줄은 제외
        for (int i = 1; i < rows.Length; i++)
        {
            //콤마 분리 배열
            string[] rowValues = rows[i].Split(',');

            if (!string.IsNullOrWhiteSpace(rowValues[0]))
                talkID = int.Parse(rowValues[0]);

            //대사가 빈 행에 도달하면 데이터 추가 후 리스트 초기화
            if (string.IsNullOrWhiteSpace(rowValues[rowValues.Length - 1]))
            {
                data.Add(talkID, stringList.ToArray());
                stringList.Clear();
            }
            //대사가 빈 행에 도달할 때까지 대사 추가
            else
            {
                //초상화가 포함된 대사
                if (rowValues.Length > 2)
                    stringList.Add($"{rowValues[2].Replace(";", ",")}|{rowValues[1]}");
                else
                    stringList.Add(rowValues[1].Replace(";", ","));
            }
        }
        //마지막 대화는 따로 추가
        data.Add(talkID, stringList.ToArray());

        return data;
    }
}
