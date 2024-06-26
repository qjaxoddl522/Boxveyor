using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    /* 세이브 관련 */
    //==========================================================
    private string savePath;
    public GameData gameData;

    [ContextMenu("SaveData To Json")]
    public void SaveGame()
    {
        if (gameData == null)
        {
            Debug.LogError("gameData가 비어있음");
            return;
        }

        //JSON으로 포맷팅된 문자열 생성
        string jsonData = JsonUtility.ToJson(gameData, true);
        //파일 생성, 저장
        File.WriteAllText(savePath, jsonData);

        Debug.Log("저장됨: " + savePath);
    }

    private void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string jsonData = File.ReadAllText(savePath);
            gameData = JsonUtility.FromJson<GameData>(jsonData);

            Debug.Log("불러옴: " + savePath);
        }
        else
        {
            Debug.LogWarning("세이브 파일이 없어 새로 생성: " + savePath);
            gameData = new GameData();
            SaveGame();
        }

        //게임 상태 복원
        SetBoxScoreTotal_Endless(gameData.boxScoreTotal_endless);
        SetDay_Endless(gameData.day_endless);
    }

    //==========================================================

    //스테이지 수
    public const int stageNum = 10;

    /* 인게임 내용 */
    [SerializeField] private int gameLevel; //진행할 레벨 ID
    public void SetGameLevel(int n, bool isSet = true)
    {
        if (isSet)
            gameLevel = n;
        else
            gameLevel += n;
    }
    public int GetGameLevel() { return gameLevel; }

    //게임 진행 날 수(엔드리스)
    private int day_endless = 1;
    public void SetDay_Endless(int n, bool isSet = true)
    {
        if (isSet)
            day_endless = n;
        else
            day_endless += n;
    }
    public int GetDay() { return day_endless; }

    public int maxLifeNum { get; } = 3;
    //남은 생명 수(엔드리스)
    private int lifeNum;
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
    private int boxScoreTotal_endless = 0;
    public void SetBoxScoreTotal_Endless(int n, bool isSet = true) 
    {
        if (isSet)
            boxScoreTotal_endless = n;
        else
            boxScoreTotal_endless += n;
    }
    public int GetBoxScoreTotal() { return boxScoreTotal_endless; }

    private static SaveManager instance;
    public static SaveManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "Data.json");

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);

            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //엔드리스 게임 수치 초기화
    public void InitGame_Endless(bool isLifeRefresh = false)
    {
        SetBoxScoreTotal_Endless(0);
        SetLife(maxLifeNum, true, isLifeRefresh);
        SetDay_Endless(1);
    }
}

[System.Serializable]
public class GameData
{
    //스테이지 별 개수
    public int[] star;

    //엔드리스 데이터
    public int boxScoreTotal_endless;
    public int day_endless;

    //설정
    public float sfxVolume;
    public float bgmVolume;

    //초기값
    public GameData()
    {
        star = Enumerable.Repeat(-1, SaveManager.stageNum).ToArray();
        star[0] = 0;

        boxScoreTotal_endless = 0;
        day_endless = 1;

        sfxVolume = 0.5f;
        bgmVolume = 0.5f;
    }
}