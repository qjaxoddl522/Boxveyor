using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BeltMapManager : MonoBehaviour
{
    public int row = 9; //세로
    public int col = 5; //가로
    private List<int>[,] beltMap; //벨트 맵

    void Start()
    {
        GenerateBeltMap();
        DebugBeltMap();
    }

    private void GenerateBeltMap()
    {
        beltMap = new List<int>[row, col];

        //리스트로 초기화
        for (int i = 0; i < beltMap.GetLength(0); i++)
            for (int j = 0; j < beltMap.GetLength(1); j++)
                //기본값 빈 리스트
                beltMap[i, j] = new List<int>();

        //시작지점 정하기: 100
        beltMap[0, Random.Range(0, beltMap.GetLength(1))].Add(100);

        //도착지점 정하기: 101
        beltMap[beltMap.GetLength(0) - 1, Random.Range(0, beltMap.GetLength(1))].Add(101);
    }

    private void DebugBeltMap()
    {
        for (int i = 0; i < beltMap.GetLength(0); i++)
        {
            List<string> rowContents = new List<string>();
            for (int j = 0; j < beltMap.GetLength(1); j++)
            {
                rowContents.Add(string.Join(", ", beltMap[i, j]));
            }
            Debug.Log(string.Join(" | ", rowContents));
        }
    }
}
