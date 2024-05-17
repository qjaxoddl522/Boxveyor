using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;

public class DialogData : MonoBehaviour
{
    //csv원본 파일
    [SerializeField] private TextAsset csvFile;

    private Dictionary<int, string[]> talkData = new Dictionary<int, string[]>();
    [SerializeField] private Sprite[] portraitData;

    void Awake()
    {
        ReadCSVData();
    }

    void ReadCSVData()
    {
        //불러오면서 마지막줄 공백 제거
        string csvRawText = csvFile.text.Substring(0, csvFile.text.Length - 1);

        //키 값(talkID)에 집어넣을 대사 내용
        int talkID = 0;
        List<string> talkStringList = new List<string>();

        string[] rows = csvRawText.Split('\n');
        //맨 윗줄은 제외
        for (int i = 1; i < rows.Length; i++)
        {
            //콤마로 분리된 배열
            string[] rowValues = rows[i].Split(',');

            if (!string.IsNullOrWhiteSpace(rowValues[0]))
                talkID = int.Parse(rowValues[0]);

            //빈 행에 도달하면 데이터 추가 후 리스트 초기화
            if (string.IsNullOrWhiteSpace(rowValues[2]))
            {
                talkData.Add(talkID, talkStringList.ToArray());
                talkStringList.Clear();
            }
            //대사가 빈 행에 도달할 때까지 대사 추가
            else
            {
                talkStringList.Add($"{rowValues[2]}|{rowValues[1]}");
            }
        }
        //마지막 대화는 따로 추가
        talkData.Add(talkID, talkStringList.ToArray());
        talkStringList.Clear();
    }

    public string getTalkData(int id, int talkIndex)
    {
        //마지막 대사면 null리턴
        if (talkIndex == talkData[id].Length)
            return null;
        return talkData[id][talkIndex];
    }

    public Sprite getPortrait(int id)
    {
        return portraitData[id];
    }
}
