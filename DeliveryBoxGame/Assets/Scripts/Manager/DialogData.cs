using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogData : MonoBehaviour
{
    Dictionary<int, string[]> talkData;
    public Sprite[] portraitData;

    void Awake()
    {
        talkData = new Dictionary<int, string[]>();
        GenerateData();
    }

    void GenerateData()
    {
        //튜토리얼 관련
        talkData.Add(0, new string[] {
            "뜌따... 뜌우따이 뜌따따 우땨야! 뜌따... 뜌우따이 뜌따따 우땨야!|0",
            "Unity 고수가 될거야!|1"
        });

        //주의사항 관련
        talkData.Add(100, new string[]
        {
            "이것은 주의사항 대사",
            "오늘의 주의사항은 없음!"
        });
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
