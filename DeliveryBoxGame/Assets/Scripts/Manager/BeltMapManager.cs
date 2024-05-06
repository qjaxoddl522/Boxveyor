using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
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
    private int[] _dr = { 0, 180, 270 }; //오른쪽, 왼쪽, 아래

    //배치할 프리팹
    [SerializeField] private GameObject beltPrefab;
    [SerializeField] private GameObject panelPrefab;
    [SerializeField] private GameObject classifierPrefab;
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

        switch (GameManager.gameLevel) 
        {
            //레벨 1
            case 1:
                {
                    //분류기 배치
                    int[] cls;
                    cls = AssignClassifier(1, 3, 3, 6, 2);

                    //시작 지점 설정
                    int stx = Random.Range(0, width), sty = 0;
                    beltMap[stx, sty].AddRange(new int[] { 2, 270 });

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, sty+1, cls[0], cls[1]))
                        Debug.Log("시작지점 ~ 분류기 벨트 생성 중단됨");

                    break;
                }
        }
    }

    private int[] AssignClassifier(int x1, int y1, int x2, int y2, int rotNum) //(x y 범위, 분류기 방향의 수(2 또는 3))
    {
        int cx, cy;
        while (true)
        {
            cx = Random.Range(x1, x2 + 1);
            cy = Random.Range(y1, y2 + 1);

            if (beltMap[cx, cy].Count == 0){
                beltMap[cx, cy].AddRange(new int[] { 4, rotNum });
                break;
            }
        }
        return new int[] { cx, cy };
    }

    //false를 반환할 경우 경로 설정이 정상적으로 종료되지 않았음을 의미
    private bool AssignBelt(int x, int y, int aimx, int aimy) //(x, y, 방향, 목표지점x, 목표지점y)
    {
        //목표지점이면 백트래킹 종료
        if (x == aimx && y == aimy)
        {
            //beltMap[x, y].AddRange(new int[] { 3, 270 });
            path.Add(Tuple.Create(x, y, 270));
            return true;
        }

        List<int> order = new List<int>(); //_d*의 인덱스 순서
        //order = ShuffleArray(Enumerable.Range(0, _dr.Length).ToList()); //오른쪽, 왼쪽, 아래 중 랜덤

        //목표지점에 가까워지는 방향을 추가한 후 순서를 섞음
        //목표지점이 현재보다 오른쪽에 있으면 오른쪽 추가
        if (x < aimx)
            order.Add(0);
        //목표지점이 현재보다 왼쪽에 있으면 왼쪽 추가
        if (x > aimx)
            order.Add(1);
        //목표지점이 현재보다 아래에 있으면 아래 추가
        if (y < aimy)
            order.Add(2);
        order = ShuffleArray(order);
        
        foreach (int i in order)
        {
            int nx = x + _dx[i];
            int ny = y + _dy[i];
            int nrot = _dr[i];
            
            //다음 위치 유효칸 확인
            if (IsValid(nx, ny, aimx, aimy))
            {
                beltMap[x, y].AddRange(new int[] { 1, nrot });
                path.Add(Tuple.Create(x, y, nrot));

                if (AssignBelt(nx, ny, aimx, aimy))
                    //올바른 경로면 지우는 과정 생략
                    return true;

                beltMap[x, y] = new List<int>();
                path.RemoveAt(path.Count - 1);
            }
        }
        return false;
    }

    //배열 뒤섞기 (Fisher-Yates shuffle)
    private List<int> ShuffleArray(List<int> arr)
    {
        for (int i = arr.Count - 1; i > 0; i--)
        {
            int r = Random.Range(0, i + 1);
            (arr[r], arr[i]) = (arr[i], arr[r]);
        }
        return arr;
    }

    //유효칸 확인
    private bool IsValid(int x, int y, int aimx, int aimy)
    {
        //배열 바깥칸
        if (x < 0 || y < 0 || x >= width || y >= height)
            return false;
        //방문한 적 있고 목표 지점이 아님
        if (beltMap[x, y].Count > 0 && !(x == aimx && y == aimy))
            return false;

        return true;
    }

    private void PlaceBeltMap()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (beltMap[x, y].Count > 0)
                {
                    var pos = new Vector3(x - (width / 2), -y + (height / 2), 0);
                    if (beltMap[x, y][0] <= 3) //일반, 시작, 도작 벨트
                    {
                        var rot = Quaternion.Euler(0, 0, beltMap[x, y][1]);
                        Instantiate(beltPrefab, pos, rot, beltManager.transform);

                        //시작 지점(위쪽에 박스 생성 벨트)
                        if (beltMap[x, y][0] == 2)
                        {
                            pos = new Vector3(x - (width / 2), -y + (height / 2) + 1, 0);
                            var startBelt = Instantiate(beltPrefab, pos, rot, beltManager.transform);
                            boxManager.startBelt.Add(startBelt.GetComponent<Belt>());
                        }

                        //도착 지점(아래쪽에 박스 삭제 벨트)
                        else if (beltMap[x, y][0] == 3)
                        {
                            pos = new Vector3(x - (width / 2), -y + (height / 2) - 1, 0);
                            var endBelt = Instantiate(beltPrefab, pos, rot, beltManager.transform);
                            boxManager.endBelt.Add(endBelt.GetComponent<Belt>());
                        }
                    }
                    else if (beltMap[x, y][0] == 4) //분류기
                    {
                        var classifier = Instantiate(classifierPrefab, pos, Quaternion.identity, beltManager.transform);
                        //beltMap[x, y][1] 선택 각도의 수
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
