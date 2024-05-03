using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random; //System의 Random과 겹치는 오류가 발생하여 정정함

public class BeltMapManager : MonoBehaviour
{
    public int width; //가로
    public int height; //세로

    //{벨트의 종류, 벨트의 종류에 따른 추가 정보들(다음 벨트의 방향 등), …}
    //벨트의 종류: 일반 벨트(1) or 시작 지점(2) or 도착 지점(3) or 갈림길이 있는 벨트(4) or 패널이 있는 벨트(5)
    private List<int>[,] beltMap;

    //튜플 형태의 경로를 담는 리스트 {x, y, 방향}
    private List<Tuple<int, int, int>> path = new List<Tuple<int, int, int>>();

    private int[] _dx = { 1, -1, 0 };
    private int[] _dy = { 0, 0, 1 };
    private int[] _dr = { 0, 180, 270 };

    //배치할 프리팹
    [SerializeField] private GameObject beltPrefab;
    [SerializeField] private GameObject panelPrefab;
    public BeltManager beltManager;
    public BoxManager boxManager;

    void Awake()
    {
        GenerateBeltMap();
        DebugBeltMap();
        PlaceBeltMap();
    }

    private void GenerateBeltMap()
    {
        beltMap = new List<int>[width, height];
        
        //리스트로 초기화
        for (int i = 0; i < beltMap.GetLength(0); i++)
            for (int j = 0; j < beltMap.GetLength(1); j++)
                //기본값 빈 리스트
                beltMap[i, j] = new List<int>();

        //시작지점 정하기
        int xStart = Random.Range(0, width), yStart = 0;

        //정상적인 경로 생성 확인
        if (Backtracking(xStart, yStart, 270))
        {
            //벨트 시작지점 설정
            beltMap[xStart, yStart][0] = 2;
        }
    }

    //false를 반환할 경우 경로 설정이 정상적으로 종료되지 않았음을 의미
    private bool Backtracking(int x, int y, int rot) //(x, y, 방향)
    {
        //도착지점(가장 아랫부분)이면 백트래킹 종료
        if (y == height - 1)
        {
            beltMap[x, y].AddRange(new int[] { 3, 270 });
            path.Add(Tuple.Create(x, y, 270));
            return true;
        }

        int[] order;
        if (path.Count > 0)
            order = ShuffleArray(Enumerable.Range(0, _dx.Length).ToArray());
        else
            order = new int[] { _dx.Length - 1 }; //마지막 인덱스가 아래방향
        foreach (int i in order)
        {
            int nx = x + _dx[i];
            int ny = y + _dy[i];
            int nrot = _dr[i];

            //다음 위치 유효칸 확인
            if (IsValid(nx, ny))
            {
                beltMap[x, y].AddRange(new int[] { 1, nrot });
                path.Add(Tuple.Create(x, y, nrot));

                if (Backtracking(nx, ny, nrot))
                    //올바른 경로면 지우는 과정을 생략함
                    return true;

                beltMap[x, y] = new List<int>();
                path.RemoveAt(path.Count - 1);
            }
        }
        return false;
    }

    //배열 뒤섞기 (Fisher-Yates shuffle)
    private int[] ShuffleArray(int[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            (arr[r], arr[i]) = (arr[i], arr[r]);
        }
        return arr;
    }

    //유효칸 확인
    private bool IsValid(int x, int y)
    {
        //배열 바깥칸
        if (x < 0 || y < 0 || x >= width || y >= height)
            return false;
        //방문한 적 있는 칸
        if (beltMap[x, y].Count > 0)
            return false;

        return true;
    }

    private void PlaceBeltMap()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (beltMap[x, y].Count > 0)
                    if (beltMap[x, y][0] <= 3)
                    {
                        var pos = new Vector3(x - (width / 2), -y + (height / 2), 0);
                        var rot = Quaternion.Euler(0, 0, beltMap[x, y][1]);
                        Instantiate(beltPrefab, pos, rot, beltManager.transform);

                        //시작 지점
                        if (beltMap[x, y][0] == 2)
                        {
                            pos = new Vector3(x - (width / 2), -y + (height / 2) + 1, 0);
                            var startBelt = Instantiate(beltPrefab, pos, rot, beltManager.transform);
                            boxManager.startBelt.Add(startBelt.GetComponent<Belt>());
                        }

                        //도착 지점
                        else if (beltMap[x, y][0] == 3)
                        {
                            pos = new Vector3(x - (width / 2), -y + (height / 2) - 1, 0);
                            var endBelt = Instantiate(beltPrefab, pos, rot, beltManager.transform);
                            boxManager.endBelt.Add(endBelt.GetComponent<Belt>());
                        }
                    }
    }

    private void DebugBeltMap()
    {
        Debug.Log(string.Join(" ", path));
        for (int i = 0; i < beltMap.GetLength(1); i++)
        {
            List<string> rowContents = new List<string>();
            for (int j = 0; j < beltMap.GetLength(0); j++)
            {
                rowContents.Add(string.Join(", ", beltMap[j, i]));
            }
            Debug.Log(string.Join(" | ", rowContents));
        }
    }
}
