using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DialogData : MonoBehaviour
{
    //csv 파일
    [SerializeField] private TextAsset talkDataCsvFile;
    private Dictionary<int, string[]> talkData = new Dictionary<int, string[]>();
    [SerializeField] private Sprite[] portraitData;

    void Start()
    {
        talkData = GameManager.Instance.ReadCSVData(talkDataCsvFile);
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
