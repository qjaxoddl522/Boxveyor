using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool isIngameScene; //메인화면과 인게임 구분

    [SerializeField] private int gameLevel; //게임 ID(n일차에 따라 변화)
    public void SetGameLevel(int n, bool isSet = true)
    {
        if (isSet)
            gameLevel = n;
        else
            gameLevel += n;
    }
    public int GetGameLevel() { return gameLevel; }

    [SerializeField] private float beltSpeed; //벨트 속도
    public void SetBeltSpeed(float n)
    {
        DOTween.To(() => beltSpeed, x => beltSpeed = x, n, Mathf.Abs(beltSpeed - n) * 2);
    }
    public float GetBeltSpeed() { return beltSpeed; }

    private int boxNum; //남은 박스 수
    public void SetBoxNum(int n, bool isSet = true)
    {
        if (isSet)
        {
            boxNum = n;
        }
        else
        {
            boxNum += n;
        }
        boxNumText.text = boxNum.ToString();
    }
    public int GetBoxNum() { return boxNum; }

    //이번 맵에서 분류한 박스의 수
    private int boxScore = 0;
    public void SetBoxScore(int n, bool isSet = true)
    {
        if (isSet)
        {
            boxScore = n;
        }
        else
        {
            boxScore += n;
        }
    }
    public int GetBoxScore() { return boxScore; }

    private int gameProgress = 0; //게임이 진행중인지 확인(0=시작 전, 1=진행중, 2=종료)
    public void SetGameProgress(int n) { gameProgress = n; }
    public int GetGameProgress() { return gameProgress; }

    public Image[] lifeImage; //생명 이미지
    public Sprite[] lifeSprite; //생명 스프라이트(생존?, 실패)
    public TextMeshProUGUI boxNumText; //남은 박스 텍스트

    //이펙트 관련
    public Camera cam; //화면 흔들림 효과 용도
    public Image damgeEffectImage; //피격 이펙트 이미지
    public Transform effectGroup;
    public GameObject effectPrefab;

    public GameStartManager gameStartManager;
    public GameObject gameclearUI;
    public GameObject gameoverUI;

    //벨트에서 사용할 상대 위치에 따른 각도
    public List<(Vector2, int)> angleTable = new List<(Vector2, int)>()
    {
        (new Vector2(0, 1), 90),
        (new Vector2(0, -1), 270),
        (new Vector2(1, 0), 0),
        (new Vector2(-1, 0), 180)
    };

    private static GameManager instance;
    public static GameManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        Application.targetFrameRate = 60;

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            //이미 gameManager가 존재하면 새로 생성한 gameManager는 삭제
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    //게임 레벨 설정
    public void GameSetting()
    {
        //생명 이미지 갱신
        RefreshLifeImage();

        //게임 레벨 설정
        int day = SaveManager.Instance.GetDay();
        if (day <= 1)
            Instance.SetGameLevel(100);
        else if (day <= 2)
            Instance.SetGameLevel(200);
        else if (day <= 3)
            Instance.SetGameLevel(300);
    }

    //게임을 시작할 때 처리
    public void GameStart()
    {
        Instance.SetBeltSpeed(1);
    }

    public void GameClear()
    {
        gameclearUI.SetActive(true);

        //클리어 UI 정의
        Image gcImage = gameclearUI.transform.GetChild(0).GetComponent<Image>();

        Transform gcTotalScore = gameclearUI.transform.GetChild(1);
        Image gcTotalScoreImage = gcTotalScore.GetChild(0).GetComponent<Image>();
        TextMeshProUGUI gcTotalScoreText = gcTotalScore.GetChild(1).GetComponent<TextMeshProUGUI>();

        Transform gcScore = gameclearUI.transform.GetChild(2);
        TextMeshProUGUI gcScoreText = gcScore.GetComponent<TextMeshProUGUI>();

        Transform goNext = gameclearUI.transform.GetChild(3);
        Transform goMain = gameclearUI.transform.GetChild(4);

        //수치 설정
        int originTotalScore = SaveManager.Instance.GetBoxScoreTotal();
        int score = GetBoxScore();
        int totalScore = originTotalScore + score;
        SaveManager.Instance.SetBoxScoreTotal(totalScore);
        gcTotalScoreText.text = originTotalScore.ToString();
        gcScoreText.text = "+" + score.ToString();

        //위치, 투명도 설정
        gcImage.color = AlphaZero(gcImage.color);

        gcTotalScoreImage.color = AlphaZero(gcTotalScoreImage.color);
        gcTotalScoreText.color = AlphaZero(gcTotalScoreText.color);

        gcScoreText.color = AlphaZero(gcScoreText.color);
        
        Image gcNextImage = goNext.GetComponent<Image>();
        Image gcMainImage = goMain.GetComponent<Image>();
        gcNextImage.color = AlphaZero(gcNextImage.color);
        gcMainImage.color = AlphaZero(gcMainImage.color);

        float textFadeTime = 1f;
        //시퀀스
        Sequence seq = DOTween.Sequence();
        //어두워짐
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           //게임 클리어 이미지 등장
           .Append(gcImage.DOFade(1, 1f))
           //점수 등장
           .Append(gcTotalScoreImage.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(gcTotalScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(gcScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           //버튼 등장, 점수 더하기
           .Append(gcNextImage.DOFade(1, 0.5f))
           .Join(gcMainImage.DOFade(1, 0.5f))
           .Join(gcScoreText.DOFade(0, textFadeTime).SetDelay(1f))
           .Join(gcScore.DOMoveY(gcTotalScore.position.y, textFadeTime))
           .Join(DOVirtual.Float(originTotalScore, totalScore, textFadeTime, value =>
           {
               gcTotalScoreText.text = Mathf.RoundToInt(value).ToString();
           }));

        //게임 날짜 +1
        SaveManager.Instance.SetDay(1, false);
    }

    //생명 감소 이펙트
    public void DamageEffect()
    {
        damgeEffectImage.DOFade(1, 0f);
        damgeEffectImage.DOFade(0, 2f);
        cam.transform.DOShakePosition(1f, 0.1f);
    }

    //생명 이미지 갱신
    public void RefreshLifeImage()
    {
        int lifeNum = SaveManager.Instance.GetLifeNum();
        //살아있는 생명
        for (int i = 0; i < lifeNum; i++)
        {
            lifeImage[i].sprite = lifeSprite[0];
        }

        //실패한 생명
        for (int i = lifeImage.Length - 1; i >= lifeNum; i--)
        {
            lifeImage[i].sprite = lifeSprite[1];
        }
    }

    public void GameOver()
    {
        gameoverUI.SetActive(true);

        //게임오버 UI 정의
        RectTransform goRect = gameoverUI.transform.GetChild(0).GetComponent<RectTransform>();

        Transform goFired = gameoverUI.transform.GetChild(1);
        TextMeshProUGUI goFiredTextBack = goFired.GetChild(0).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI goFiredTextFront = goFired.GetChild(1).GetComponent<TextMeshProUGUI>();

        Transform goScore = gameoverUI.transform.GetChild(2);
        Image goScoreImage = goScore.GetChild(0).GetComponent<Image>();
        TextMeshProUGUI goScoreText = goScore.GetChild(1).GetComponent<TextMeshProUGUI>();

        Transform goBestScore = gameoverUI.transform.GetChild(3);
        TextMeshProUGUI goBestScoreNewText = goBestScore.GetChild(0).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI goBestScoreText = goBestScore.GetChild(1).GetComponent<TextMeshProUGUI>();

        Transform goRetry = gameoverUI.transform.GetChild(4);
        Transform goMain = gameoverUI.transform.GetChild(5);

        //수치 설정
        int totalScore = SaveManager.Instance.GetBoxScoreTotal();
        int bestScore = 0;
        bool isNewRecord = (totalScore > bestScore);
        goScoreText.text = totalScore.ToString();
        goBestScoreText.text = "BEST " + Mathf.Max(totalScore, bestScore).ToString();
        if (isNewRecord)
        {
            //최고 점수 갱신 코드 작성
        }

        //게임 수치 초기화
        SaveManager.Instance.InitGame();

        //위치, 투명도 설정
        Vector3 goPosition = goRect.anchoredPosition;
        goRect.anchoredPosition = new Vector3(0, 100, 0);

        goFiredTextBack.color = AlphaZero(goFiredTextBack.color);
        goFiredTextFront.color = AlphaZero(goFiredTextFront.color);

        goScoreImage.color = AlphaZero(goScoreImage.color);
        goScoreText.color = AlphaZero(goScoreText.color);
        goScore.transform.localScale = Vector3.one * 3;

        goBestScoreNewText.color = AlphaZero(goBestScoreNewText.color);
        goBestScoreText.color = AlphaZero(goBestScoreText.color);
        if (isNewRecord) { goBestScore.transform.localScale = Vector3.one * 3; } else { goBestScoreNewText.gameObject.SetActive(false); }

        Image goRetryImage = goRetry.GetComponent<Image>();
        Image goMainImage = goMain.GetComponent<Image>();
        goRetryImage.color = AlphaZero(goRetryImage.color);
        goMainImage.color = AlphaZero(goMainImage.color);

        float textFadeTime = 1f;
        //시퀀스 
        Sequence seq = DOTween.Sequence();
        //어두워짐
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           //게임 오버 이미지 내려옴
           .Append(goRect.DOAnchorPos(goPosition, 1.5f).SetEase(Ease.OutBounce))
           //해고되었다 텍스트 등장
           .Append(goFiredTextBack.DOFade(1, textFadeTime)).Join(goFiredTextFront.DOFade(1, textFadeTime))
           //점수 텍스트 등장
           .Append(goScoreImage.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(goScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(goScore.transform.DOScale(1, textFadeTime).SetEase(Ease.InCubic))
           //최고 점수 텍스트 등장
           .Append(goBestScoreNewText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(goBestScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic));

        //기록 갱신이면 scale효과 추가
        if (isNewRecord) { seq.Join(goBestScore.DOScale(1, textFadeTime).SetEase(Ease.InCubic)); }

        seq.Append(goRetryImage.DOFade(1, 0.5f))
           .Join(goMainImage.DOFade(1, 0.5f));
    }

    private Color AlphaZero(Color c)
    {
        c.a = 0;
        return c;
    }

    public Dictionary<int, string[]> ReadCSVData(TextAsset csvFile)
    {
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
