using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CsvReader : MonoBehaviour
{
    public static Dictionary<int, string[]> ReadCsvData(string csvFileName)
    {
        //Resources 폴더에서 파일 불러오기
        TextAsset csvFile = Resources.Load<TextAsset>(csvFileName);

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
