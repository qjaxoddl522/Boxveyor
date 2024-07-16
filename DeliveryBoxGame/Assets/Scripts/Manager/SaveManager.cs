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
            GameData loadedData = JsonUtility.FromJson<GameData>(jsonData);

            gameData = new GameData();
            gameData.MergeData(loadedData);
            gameData.CheckNewStage();

            Debug.Log("불러옴: " + savePath);
        }
        else
        {
            gameData = new GameData();

            Debug.LogWarning("세이브 파일이 없어 새로 생성: " + savePath);
        }
        SaveGame();
    }

    //==========================================================

    //상수
    public const int stageNum = 24;
    public const int addtionalEndlessStageNum = 3; //엔드리스용 추가 스테이지 수
    public const int maxLifeNum = 3;

    //광고 스택
    public int adStack;
    public int adStackMax = 3;

    /* 인게임 내용 */
    //진행할 레벨 ID
    [SerializeField] private int gameLevel;
    public void SetGameLevel(int n, bool isSet = true)
    {
        if (isSet)
            gameLevel = n;
        else
            gameLevel += n;
    }
    public int GetGameLevel() { return gameLevel; }

    /* 엔드리스에서 사용 */
    //엔드리스 스테이지인지 확인
    public bool isEndless = false;

    //날짜에 기반한 스테이지 선정
    public int GetStage_Endless(int day)
    {
        if ((day * 9) <= stageNum)
            return (day * 9);
        else if ((day * 9) % stageNum < 9) //9스테이지 단위가 없으면 마지막 스테이지
            return stageNum;
        return 100 + Random.Range(0, addtionalEndlessStageNum);
    }

    //게임 진행 날 수(엔드리스)
    private int day_endless = 1;
    public void SetDay_Endless(int n, bool isSet = true)
    {
        if (isSet)
            day_endless = n;
        else
            day_endless += n;
    }
    public int GetDay_Endless() { return day_endless; }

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
    public int GetLife() { return lifeNum; }

    //지금까지 분류한 박스의 수(엔드리스)
    private int boxScoreTotal_endless = 0;
    public void SetBoxScoreTotal_Endless(int n, bool isSet = true) 
    {
        if (isSet)
            boxScoreTotal_endless = n;
        else
            boxScoreTotal_endless += n;
    }
    public int GetBoxScoreTotal_Endless() { return boxScoreTotal_endless; }

    private static SaveManager instance;
    public static SaveManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        Application.targetFrameRate = 60;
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

    void Start()
    {
        adStack = adStackMax - 2;

        //게임 상태 복원
        SetBoxScoreTotal_Endless(gameData.boxScoreTotal_endless);
        SetDay_Endless(gameData.day_endless);

        SoundManager.Instance.SetBgmVolume(float.Parse(gameData.bgmVolume));
        SoundManager.Instance.SetSfxVolume(float.Parse(gameData.sfxVolume));
    }

    //데이터를 게임에 동기화
    public void SyncDataToGame_Endless(bool isLifeImageRefresh)
    {
        SetBoxScoreTotal_Endless(gameData.boxScoreTotal_endless);
        SetLife(gameData.life_endless, true, isLifeImageRefresh);
        SetDay_Endless(gameData.day_endless);
    }

    //게임을 데이터에 동기화
    public void SyncGameToData_Endless()
    {
        gameData.boxScoreTotal_endless = GetBoxScoreTotal_Endless();
        gameData.life_endless = GetLife();
        gameData.day_endless = GetDay_Endless();
    }
}

[System.Serializable]
public class GameData
{
    //스테이지 별 개수
    public int[] star;
    //페이지 위치 저장을 위해 사용
    public int lastPlayedStage;

    //엔드리스 데이터
    public int boxScoreTotal_endless;
    public int life_endless;
    public int day_endless;

    public int boxHighScore_endless;
    public int dayHighScore_endless;

    //설정
    public string bgmVolume; //부동소수점 저장 방지를 위해 문자열 저장
    public string sfxVolume;

    //초기값
    public GameData()
    {
        star = Enumerable.Repeat(-1, SaveManager.stageNum).ToArray();
        star[0] = 0;
        lastPlayedStage = 0;

        InitEndlessData();

        boxHighScore_endless = 0;
        dayHighScore_endless = 0;

        bgmVolume = "1";
        sfxVolume = "1";
    }

    public void InitEndlessData()
    {
        boxScoreTotal_endless = 0;
        life_endless = SaveManager.maxLifeNum;
        day_endless = 1;
    }

    //일반화된 배열 크기 갱신
    public int[] UpdateDataSize(int[] originalArray, int newSize, int defaultValue)
    {
        int[] newArray = new int[newSize];
        for (int i = 0; i < newSize; i++)
        {
            if (i < originalArray.Length)
            {
                newArray[i] = originalArray[i];
            }
            else
            {
                newArray[i] = defaultValue;
            }
        }
        return newArray;
    }

    public void MergeData(GameData loadedData)
    {
        //스테이지 데이터 병합
        star = UpdateDataSize(loadedData.star, SaveManager.stageNum, -1);
        lastPlayedStage = loadedData.lastPlayedStage;

        //나머지 데이터 병합
        boxScoreTotal_endless = loadedData.boxScoreTotal_endless;
        life_endless = loadedData.life_endless;
        day_endless = loadedData.day_endless;

        boxHighScore_endless = loadedData.boxHighScore_endless;
        dayHighScore_endless = loadedData.dayHighScore_endless;

        bgmVolume = loadedData.bgmVolume;
        sfxVolume = loadedData.sfxVolume;
    }

    // 업데이트 후 새로운 스테이지가 존재할 경우 해금 처리
    public void CheckNewStage()
    {
        for (int i = SaveManager.stageNum - 1; i > 0; i--)
        {
            if (star[i-1] > 0 && star[i] == -1)
            {
                star[i] = 0;
                break;
            }
        }
    }
}