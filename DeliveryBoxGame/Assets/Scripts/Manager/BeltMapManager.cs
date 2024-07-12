using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random; //System의 Random과 겹치는 오류가 발생하여 정정함

public class BeltMapManager : MonoBehaviour
{
    public const int width = 5; //가로
    public const int height = 9; //세로

    //{벨트의 종류, 벨트의 종류에 따른 추가 정보들(다음 벨트의 방향 등), …}
    //벨트의 종류: 일반 벨트(1) or 시작 지점(2) or 도착 지점(3) or 패널이 있는 벨트(4) or 분류기(5)
    private List<int>[,] beltMap;

    //현재 설치중인 벨트 경로(패널을 설치하기 위함)
    List<int[]> path = new List<int[]>();

    private int[] _dx = { -1, 0, 1 };
    private int[] _dy = { 0, 1, 0 };
    private int[] _dr = { 180, 270, 0 }; //왼쪽, 아래, 오른쪽

    //배치할 프리팹
    [SerializeField] private GameObject beltPrefab;
    [SerializeField] private GameObject beltStartPrefab;
    [SerializeField] private GameObject beltEndPrefab;
    [SerializeField] private GameObject panelPrefab;
    [SerializeField] private GameObject classifierPrefab;
    public GameObject beltManager;
    public BoxManager boxManager;

    public void GenerateBeltMap(int stageID)
    {
        GameManager.GameInfo gameInfo = GameManager.Instance.gameInfo;

        beltMap = new List<int>[width, height];
        
        //리스트로 초기화
        for (int i = 0; i < beltMap.GetLength(0); i++)
            for (int j = 0; j < beltMap.GetLength(1); j++)
                //기본값 빈 리스트
                beltMap[i, j] = new List<int>();

        //분류기의 위치 리스트
        List<int[]> cls = new List<int[]>();

        //도착 지점 리스트를 분류기별로 구분 [x, y, 패널이 필요한 벨트 여부]
        Dictionary<int, List<int[]>> endPointDict = new Dictionary<int, List<int[]>>();

        switch (stageID)
        {
            case 1: //2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(10);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 0, 1 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 2: //2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(15);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 1, 2 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 2 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 3: //3방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(20);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.2f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 2, 3, 4 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 2 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 3 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 1, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 4: //벨트 속도 증가 + 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(25);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값
                    gameInfo.AppendBeltSpeedQueue(15, 1.5f);

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 0, 4 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 5: //벨트 속도 증가 + 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값
                    gameInfo.AppendBeltSpeedQueue(20, 1.3f);
                    gameInfo.AppendBeltSpeedQueue(10, 1.6f);

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 0, 4 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 6: //3방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(25);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 0, 1, 2 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 2 }, 270));

                    //3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 1, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 7: //벨트 속도 증가 + 3방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(35);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 1.3f);
                    gameInfo.AppendBeltSpeedQueue(20, 1.6f);

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 1, 2, 3 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 2 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 3 }, 270));

                    //3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 1, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 8: //2방향 분류 + 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(35);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 0, 1 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 1 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 0))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 3, 4 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 3 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }
            case 9: //2방향 분류 + 2방향 분류 + 벨트 속도 증가
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(40);
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.5f;
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 1.1f);
                    gameInfo.AppendBeltSpeedQueue(20, 1.2f);
                    gameInfo.AppendBeltSpeedQueue(10, 1.3f);

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 0, 1 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 1 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 3, 4 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 3 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }
            case 10: //스캔 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(20);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 10, 11 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 3))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 11: //스캔 3방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(25);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.2f); //초기값

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 10, 11, 12 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 1, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 2))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 12: //벨트 속도 증가 + 스캔 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(25);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값
                    gameInfo.AppendBeltSpeedQueue(15, 1.5f);

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 10, 11 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 3))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 13: //벨트 속도 증가 + 스캔 3방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.2f); //초기값
                    gameInfo.AppendBeltSpeedQueue(20, 1.7f);

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 10, 11, 12 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 1, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 3))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 14: //불량확인 2방향 분류 + 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.5f); //초기값

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 0, 1 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 3, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 5, 2, 6, new int[] { 0, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 0 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 15: //불량확인 2방향 분류 + 스캔 2방향 분류
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.7f); //초기값

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 10, 11 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 2, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 6, 2, 6, new int[] { 0, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가 + 스캐너
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 3 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 16: //불량확인 2방향 분류 + 스캔 2방향 분류 + 벨트 속도 증가
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(40);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.5f); //초기값
                    gameInfo.AppendBeltSpeedQueue(20, 1.8f);

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 10, 12 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 2, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 6, 2, 6, new int[] { 0, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가 + 스캐너
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 3 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 17: //불량확인 2방향 분류 + 스캔 3방향 분류 + 벨트 속도 증가
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(45);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 1.5f);
                    gameInfo.AppendBeltSpeedQueue(15, 1.7f);

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 10, 11, 12 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 2, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 5, 2, 6, new int[] { 0, 1, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가 + 스캐너
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 3 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 18: //불량확인 2방향 분류 + 2방향 분류 + 스캔 2방향 분류 + 벨트 속도 증가 + 박스 간격 축소
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(50);
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.5f;
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값
                    gameInfo.AppendBeltSpeedQueue(40, 1.5f);
                    gameInfo.AppendBeltSpeedQueue(30, 1.7f);

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 10, 11 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 10 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 11 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 스캐너 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 2))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 20, 2, 3 }, 3, 4);

                    //도착 지점 생성 2 (우측)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width - 1, 3, width - 1, 4, new int[] { 20 }, 0));

                    //도착 지점 생성 2
                    endPointDict[2] = new List<int[]>();
                    endPointDict[2].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 2 }, 270));
                    endPointDict[2].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 3 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 2, 3, 2, new int[] { 1, 2 }));
                    int cl1x = cls[1][0]; int cl1y = cls[1][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 5, 3, 6, new int[] { 1, 2 }));
                    int cl2x = cls[2][0]; int cl2y = cls[2][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가
                    endPointDict[1].Add(new int[] { cl2x, cl2y, 0 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[1]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[2]);

                    break;
                }
            case 19: //벨트 속도 증가 + 2방향 분류 + 드론
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.5f); //초기값
                    gameInfo.AppendBeltSpeedQueue(15, 1.8f);
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 10;
                    gameInfo.bombDroneSpawnInterval = 10;

                    //시작 지점 생성
                    int stx = AssignStartPoint(new int[] { 0, 4 });

                    //도착 지점 생성(하단)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 3, 5, new int[] { 0, 2 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    break;
                }
            case 20: //불량확인 2방향 분류 + 2방향 분류 + 드론
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(30);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 8;
                    gameInfo.bombDroneSpawnInterval = 8;

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 1, 2 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 2 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 3, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 5, 2, 6, new int[] { 0, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 0 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 21: //불량확인 2방향 분류 + 스캔 3방향 분류 + 벨트 속도 증가 + 드론
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(35);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.1f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 1.3f);
                    gameInfo.AppendBeltSpeedQueue(25, 1.5f);
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 8;
                    gameInfo.bombDroneSpawnInterval = 8;

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 10, 11, 12 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 2, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 5, 2, 6, new int[] { 0, 1, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가 + 스캐너
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 3 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 22: //2방향 분류 + 2방향 분류 + 드론
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(35);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.2f); //초기값
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 8;
                    gameInfo.bombDroneSpawnInterval = 8;

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 3, 4 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 3 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 0))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 1, 2 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 2 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }
            case 23: //2방향 분류 + 스캔 2방향 분류 + 드론 + 박스 간격 축소
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(35);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.0f); //초기값
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.8f;
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 8;
                    gameInfo.bombDroneSpawnInterval = 8;

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 1, 2 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 1 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 2 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 0))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 10, 11 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 11 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 3))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }
            case 24: //2방향 분류 + 2방향 분류 + 드론 + 박스 간격 축소 + 벨트 속도 증가
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(40);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.2f); //초기값
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.8f;
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 10;
                    gameInfo.bombDroneSpawnInterval = 10;

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 3, 4 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 3 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 4 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly, 0))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 1, 2 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 1 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 2 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }

            case 100: //2방향 분류 + 스캔 2방향 분류 + 스캔 2방향 분류 + 벨트 속도 증가
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(50);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.3f); //초기값
                    gameInfo.AppendBeltSpeedQueue(40, 1.5f);
                    gameInfo.AppendBeltSpeedQueue(30, 1.7f);

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 2, 3 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 2 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 3 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 10, 11, 12 }, 3, 4);

                    //도착 지점 생성 2 (우측)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width - 1, 3, width - 1, 4, new int[] { 10 }, 0));

                    //도착 지점 생성 2
                    endPointDict[2] = new List<int[]>();
                    endPointDict[2].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[2].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 3, 3, 4, new int[] { 1, 2 }));
                    int cl1x = cls[1][0]; int cl1y = cls[1][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y, 2))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 5, 3, 6, new int[] { 1, 2 }));
                    int cl2x = cls[2][0]; int cl2y = cls[2][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가
                    endPointDict[1].Add(new int[] { cl2x, cl2y, 0 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[1]);

                    //두 번째 2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[2]);

                    break;
                }
            case 101: //불량확인 2방향 분류 + 스캔 3방향 분류 + 벨트 속도 증가 + 박스 간격 축소
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(50);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.7f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 2.0f);
                    gameInfo.AppendBeltSpeedQueue(10, 2.3f);
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.5f;

                    //시작 지점 설정
                    int stx = AssignStartPoint(new int[] { 20, 10, 11, 12 });

                    //도착 지점 생성(우측)
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(width - 1, 3, width - 1, 5, new int[] { 20 }, 0));

                    //도착 지점 생성(하단)
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 10 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 11 }, 270));
                    endPointDict[1].Add(AssignEndPoint(0, height - 1, width - 1, height - 1, new int[] { 12 }, 270));

                    //첫 번째 2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 2, 3, 2, new int[] { 0, 2 }));
                    int cl1x = cls[0][0]; int cl1y = cls[0][1];

                    //시작 지점 ~ 첫 번째 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, cl1x, cl1y))
                        Debug.Log("시작 지점 ~ 분류기1 벨트 생성 중단됨");

                    //두 번째 3방향 분류기 배치
                    cls.Add(AssignClassifier(1, 5, 2, 6, new int[] { 0, 1, 2 }));
                    int cl2x = cls[1][0]; int cl2y = cls[1][1];

                    //첫 번째 분류기 출구와 이을 두 번째 분류기 입구 추가 + 스캐너
                    endPointDict[0].Add(new int[] { cl2x, cl2y, 3 });

                    //첫 번째 2방향 분류기 ~ 도착 지점 + 두 번째 분류기 벨트 생성
                    AssignClassifierEndToOther(cl1x, cl1y, endPointDict[0]);

                    //두 번째 3방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(cl2x, cl2y, endPointDict[1]);

                    break;
                }
            case 102: //2방향 분류 + 2방향 분류 + 벨트 속도 증가 + 박스 간격 축소 + 드론
                {
                    /* 게임 정보 설정 */
                    //박스 수 설정
                    GameManager.Instance.SetBoxNum(45);
                    //큐에 삽입(boxNum 내림차순)
                    gameInfo.AppendBeltSpeedQueue(-1, 1.5f); //초기값
                    gameInfo.AppendBeltSpeedQueue(30, 1.7f);
                    gameInfo.AppendBeltSpeedQueue(15, 2.0f);
                    //박스 간격 설정
                    GameManager.Instance.boxInterval = 2.8f;
                    //드론 생성 주기 설정
                    gameInfo.normalDroneSpawnInterval = 9;
                    gameInfo.bombDroneSpawnInterval = 9;

                    //시작 지점 생성 1
                    int stx = AssignStartPoint(new int[] { 0, 1 }, 0, 1);

                    //도착 지점 생성 1
                    endPointDict[0] = new List<int[]>();
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 0 }, 270));
                    endPointDict[0].Add(AssignEndPoint(0, height - 1, width / 2, height - 1, new int[] { 1 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(1, 4, 1, 5, new int[] { 0, 1 }));
                    int clx = cls[0][0]; int cly = cls[0][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[0]);

                    //시작 지점 생성 2
                    stx = AssignStartPoint(new int[] { 2, 3 }, 3, 4);

                    //도착 지점 생성 2
                    endPointDict[1] = new List<int[]>();
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 2 }, 270));
                    endPointDict[1].Add(AssignEndPoint(width / 2, height - 1, width - 1, height - 1, new int[] { 3 }, 270));

                    //2방향 분류기 배치
                    cls.Add(AssignClassifier(3, 4, 3, 5, new int[] { 1, 2 }));
                    clx = cls[1][0]; cly = cls[1][1];

                    //시작 지점 ~ 분류기 벨트 생성
                    if (!AssignBelt(stx, 1, clx, cly))
                        Debug.Log("시작 지점 ~ 분류기 벨트 생성 중단됨");

                    //2방향 분류기 ~ 도착 지점 벨트 생성
                    AssignClassifierEndToOther(clx, cly, endPointDict[1]);

                    break;
                }
        }
    }

    //시작 지점 생성
    private int AssignStartPoint(int[] boxIDArray, int startX = 0, int endX = width - 1)
    {
        int stx, sty = 0;
        while (true)
        {
            stx = Random.Range(startX, endX + 1);
            //지정된 자리에 시작점이 없을 경우에만 생성
            if (beltMap[stx, sty].Count == 0)
            {
                beltMap[stx, sty].AddRange(new int[] { 2, 270 });
                beltMap[stx, sty].AddRange(boxIDArray);
                return stx;
            }
        }
    }

    //분류기 출구 ~ 다른 분류기 또는 출구
    //(분류기 x, y좌표, 목적지 좌표 리스트)
    private void AssignClassifierEndToOther(int clx, int cly, List<int[]> endPoint)
    {
        //x좌표 오름차순 후 같으면 y좌표 내림차순 정렬
        Comparison<int[]> comp = (x, y) =>//좌측출구일 경우 y좌표 오름차순 정렬해야함
        {
            int result = x[0].CompareTo(y[0]);
            if (result == 0)
                result = y[1].CompareTo(x[1]);
            return result;
        };
        endPoint.Sort(comp);

        //벨트 생성 순서 정렬
        int[] beltOrderIndex = Enumerable.Range(0, endPoint.Count).ToArray();
        int[] diff = new int[endPoint.Count]; //각 endPoint와의 거리
        for (int i = 0; i < endPoint.Count; i++)
            diff[i] = Mathf.Abs(clx - endPoint[i][0]) + Mathf.Abs(cly - endPoint[i][1]);
        Array.Sort(diff, beltOrderIndex); //diff 배열대로 beltOrderIndex 정렬(내림차순)

        //분류기 ~ 도착 지점 벨트 생성
        foreach (int i in beltOrderIndex)
        {
            int nx = clx + _dx[beltMap[clx, cly][i + 1]];
            int ny = cly + _dy[beltMap[clx, cly][i + 1]];
            if (!AssignBelt(nx, ny, endPoint[i][0], endPoint[i][1], endPoint[i][2]))
            {
                Debug.Log("분류기 ~ " + i + "번 도착 지점 벨트 생성 중단됨");
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    //도착 지점 생성 후 정보가 담긴 리스트 반환
    //(x범위, y범위, 이 endPoint에서 성공처리되는 박스ID 배열, 출구 스프라이트, 출구 방향)
    private int[] AssignEndPoint(int x1, int y1, int x2, int y2, int[] SuccessBoxArray, int endDir)
    {
        int edx, edy;
        while (true)
        {
            edx = Random.Range(x1, x2 + 1);
            edy = Random.Range(y1, y2 + 1);
            if (beltMap[edx, edy].Count == 0)
            {
                beltMap[edx, edy].AddRange(new int[] { 3, endDir});
                beltMap[edx, edy].AddRange(SuccessBoxArray);

                return new int[] { edx, edy, 0 };
            }
        }
    }

    private int[] AssignClassifier(int x1, int y1, int x2, int y2, int[] rot) //(x y 범위, 분류기 방향)
    {
        //분류기 위치 지정
        int cx, cy;
        while (true)
        {
            cx = Random.Range(x1, x2 + 1);
            cy = Random.Range(y1, y2 + 1);

            if (beltMap[cx, cy].Count == 0) {
                beltMap[cx, cy].Add(5);
                break;
            }
        }

        //분류기 출구 추가
        beltMap[cx, cy].AddRange(rot);

        //분류기 주변 벨트 생성 방지
        foreach (int i in rot)
            beltMap[cx + _dx[i], cy + _dy[i]].Add(999); //더미 값 추가하여 벨트 배치 방지

        return new int[] { cx, cy };
    }

    //false를 반환할 경우 경로 설정이 정상적으로 종료되지 않았음을 의미
    private bool AssignBelt(int x, int y, int aimx, int aimy, int scanner = 0) //(x, y, 방향, 목표지점x, 목표지점y, 스캐너의 거리)
    {
        //목표지점이면 백트래킹 종료
        if (x == aimx && y == aimy)
        {
            //스캐너가 필요한 경로일 경우 벨트를 변경한다
            if (scanner > 0) 
            {
                int[] panelLoc = path[path.Count - scanner];
                beltMap[panelLoc[0], panelLoc[1]][0] = 4;
            }
            path.Clear();
            return true;
        }

        List<int> order = new List<int>(); //_d*의 인덱스 순서

        //목표지점에 가까워지는 방향을 추가한 후 순서를 섞음
        //목표지점이 현재보다 왼쪽에 있으면 왼쪽 추가
        if (x > aimx)
            order.Add(0);
        //목표지점이 현재보다 아래에 있으면 아래 추가
        if (y < aimy)
            order.Add(1);
        //목표지점이 현재보다 오른쪽에 있으면 오른쪽 추가
        if (x < aimx)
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
                beltMap[x, y] = new List<int> { 1, nrot };
                path.Add(new int[] { x, y });

                if (AssignBelt(nx, ny, aimx, aimy, scanner))
                    //올바른 경로면 지우는 과정 생략
                    return true;

                beltMap[x, y].Clear();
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

    //beltMap의 정보를 기반으로 배치
    public void PlaceBeltMap()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (beltMap[x, y].Count > 0)
                {
                    var pos = new Vector3(x - (width / 2), -y + (height / 2), 0);
                    var type = beltMap[x, y][0];
                    if (type <= 4) //일반, 시작, 도작 벨트, 패널이 있는 벨트
                    {
                        var rot = Quaternion.Euler(0, 0, beltMap[x, y][1]);
                        var posBelt = Instantiate(beltPrefab, pos, rot, beltManager.transform).GetComponent<BeltNormal>();

                        //시작 지점(위쪽에 박스 생성 벨트)
                        if (type == 2)
                        {
                            pos = new Vector3(x - (width / 2), -(y - (height / 2) - 1), 0);
                            var startBelt = Instantiate(beltStartPrefab, pos, rot, beltManager.transform).GetComponent<BeltStart>();
                            startBelt.createBoxIDArray = beltMap[x, y].Skip(2).ToArray();
                            boxManager.startBeltList.Add(startBelt);
                        }

                        //도착 지점(진행 방향으로 박스 삭제 벨트)
                        else if (type == 3)
                        {
                            int idx = Array.IndexOf(_dr, beltMap[x, y][1]); //진행 방향의 인덱스를 찾아 pos에 반영
                            pos = new Vector3(x - (width / 2) + _dx[idx], -(y - (height / 2) + _dy[idx]), 0);
                            var endBelt = Instantiate(beltEndPrefab, pos, rot, beltManager.transform).GetComponent<BeltEnd>();
                            //더미값(999)과 기본 정보를 제외
                            endBelt.allowedBoxIDArray = beltMap[x, y].Where(i => i != 999).Skip(2).ToArray();
                        }

                        //패널 추가
                        else if (type == 4)
                        {
                            var panel = Instantiate(panelPrefab, pos, Quaternion.identity, beltManager.transform).GetComponent<Panel>();
                        }
                    }
                    else if (type == 5) //분류기
                    {
                        var classifier = Instantiate(classifierPrefab, pos, Quaternion.identity, beltManager.transform).GetComponent<BeltClassifier>();
                        classifier.nextBeltDirection = beltMap[x, y].Skip(1).Select(idx => _dr[idx]).ToList();
                    }
                }
    }

    public void DebugBeltMap()
    {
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
