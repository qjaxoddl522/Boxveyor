using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;
using Random = UnityEngine.Random;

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

    public float objSpawnIntervalRandomRange; //오브젝트 생성 주기 랜덤 범위
    public float boxSpawnInterval; //박스 생성 주기
    public float initBoxSpawnInterval; //초기 박스 생성 주기

    [SerializeField] private float beltSpeed; //벨트 속도
    public float initBeltSpeed; //초기 벨트 속도(박스 생성 주기와 맞추기 위함)
    public void SetBeltSpeed(float targetBeltSpeed)
    {
        //벨트 속도의 유연한 변화
        float animationTime = Mathf.Abs(beltSpeed - targetBeltSpeed) * 2;
        float targetInterval = (targetBeltSpeed != 0) ? initBoxSpawnInterval * (initBeltSpeed / targetBeltSpeed) : 0;
        DOTween.To(() => beltSpeed, x => beltSpeed = x, targetBeltSpeed, animationTime);
        DOTween.To(() => boxSpawnInterval, x => boxSpawnInterval = x, targetInterval, animationTime);
    }
    public float GetBeltSpeed() { return beltSpeed; }

    private int boxNum = 1; //남은 박스 수(메인 화면을 위해 1이상으로 설정)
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
    private DroneSpawner droneSpawner;
    public GameObject pauseUI;
    private bool isPause = false;
    public bool GetIsPause() { return isPause; }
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

    public GameInfo gameInfo;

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
            if (isIngameScene)
            {
                gameInfo = new GameInfo();
                droneSpawner = GetComponent<DroneSpawner>();
            }
            //PlayerPrefs.DeleteAll();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (!SoundManager.Instance.IsBgmPlaying())
            SoundManager.Instance.PlayBgm(SoundManager.Bgm.main);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            DOTween.KillAll(true);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        //뒤로가기
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isIngameScene)
            {
                GamePause();
            }
            //메인화면이면 게임 종료
            else
            {
                Application.Quit();
            }
        }
    }

    //게임 레벨 설정
    public void GameSetting()
    {
        //생명 이미지 갱신
        RefreshLifeImage();

        //게임 레벨 설정
        SetGameLevel(403);
        /*int day = SaveManager.Instance.GetDay();
        if (day <= 1)
            SetGameLevel(Random.Range(100, 102 + 1));
        else if (day <= 3)
            SetGameLevel(Random.Range(200, 203 + 1));
        else if (day <= 6)
            SetGameLevel(Random.Range(300, 304 + 1));
        else
            SetGameLevel(Random.Range(400, 403 + 1));*/
    }

    //게임을 시작할 때 처리
    public void GameStart()
    {
        SetBeltSpeed(initBeltSpeed);
        if (isIngameScene)
        {
            if (gameInfo.bombDroneSpawnInterval > 0)
                StartCoroutine(droneSpawner.SpawnDronePrefab(true));
            if (gameInfo.normalDroneSpawnInterval > 0)
                StartCoroutine(droneSpawner.SpawnDronePrefab(false));
        }

        SoundManager.Bgm bgm;
        int lv = (GetGameLevel() / 100);
        if (lv == 1)
            bgm = SoundManager.Bgm.lv100;
        else if (lv == 2)
            bgm = SoundManager.Bgm.lv200;
        else// if (lv == 3)
            bgm = SoundManager.Bgm.lv300;
        SoundManager.Instance.PlayBgm(bgm);
    }

    //게임 일시정지
    public void GamePause()
    {
        if (gameProgress == 1)
        {
            //일시 정지
            if (!isPause)
            {
                isPause = true;
            }
            //일시 정지 해제
            else
            {
                isPause = false;
            }
            pauseUI.SetActive(isPause);
            SoundManager.Instance.PlayBgm(SoundManager.Bgm.pause);
            gameStartManager.darkImage.color = AlphaSet(gameStartManager.darkImage.color, 
                (isPause) ? gameStartManager.darkAlpha : 0);
        }
    }

    public void GameClear()
    {
        gameclearUI.SetActive(true);
        SoundManager.Instance.PlayBgm(SoundManager.Bgm.stop);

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
        gcImage.color = AlphaSet(gcImage.color, 0);

        gcTotalScoreImage.color = AlphaSet(gcTotalScoreImage.color, 0);
        gcTotalScoreText.color = AlphaSet(gcTotalScoreText.color, 0);

        gcScoreText.color = AlphaSet(gcScoreText.color, 0);
        
        Image gcNextImage = goNext.GetComponent<Image>();
        Image gcMainImage = goMain.GetComponent<Image>();
        gcNextImage.color = AlphaSet(gcNextImage.color, 0);
        gcMainImage.color = AlphaSet(gcMainImage.color, 0);
        goNext.GetComponent<Button>().interactable = false;
        goMain.GetComponent<Button>().interactable = false;

        float textFadeTime = 1f;
        //시퀀스
        Sequence seq = DOTween.Sequence();
        //어두워짐
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           //게임 클리어 이미지 등장하며 효과음 재생
           .Append(gcImage.DOFade(1, 1f))
           .Join(DOVirtual.DelayedCall(0.3f, () =>
           { SoundManager.Instance.PlaySfx(SoundManager.Sfx.clear); }))
           //점수 등장
           .Append(gcTotalScoreImage.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(gcTotalScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           .Join(gcScoreText.DOFade(1, textFadeTime).SetEase(Ease.InCubic))
           //버튼 등장 후 상호작용 활성화, 점수 더하기
           .Append(gcNextImage.DOFade(1, 0.5f))
           .Join(gcMainImage.DOFade(1, 0.5f).OnComplete(() =>
           {
               goNext.GetComponent<Button>().interactable = true;
               goMain.GetComponent<Button>().interactable = true;
           }))
           .Join(gcScoreText.DOFade(0, textFadeTime).SetDelay(0.5f))
           .Join(gcScore.DOMoveY(gcTotalScore.position.y, textFadeTime))
           .Join(DOVirtual.Float(originTotalScore, totalScore, textFadeTime, value =>
           {
               gcTotalScoreText.text = Mathf.RoundToInt(value).ToString();
           }).SetEase(Ease.OutCirc));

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
        SoundManager.Instance.PlayBgm(SoundManager.Bgm.stop);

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
        int totalScore = SaveManager.Instance.GetBoxScoreTotal() + boxScore;
        int bestScore = PlayerPrefs.GetInt("bestScore");
        bool isNewRecord = (totalScore > bestScore);
        goScoreText.text = totalScore.ToString();
        goBestScoreText.text = "BEST " + Mathf.Max(totalScore, bestScore).ToString();
        if (isNewRecord)
        {
            //최고 점수 갱신
            PlayerPrefs.SetInt("bestScore", totalScore);
        }

        //게임 수치 초기화
        SaveManager.Instance.InitGame();

        //위치, 투명도 설정
        Vector3 goPosition = goRect.anchoredPosition;
        goRect.anchoredPosition = new Vector3(0, 100, 0);

        goFiredTextBack.color = AlphaSet(goFiredTextBack.color, 0);
        goFiredTextFront.color = AlphaSet(goFiredTextFront.color, 0);

        goScoreImage.color = AlphaSet(goScoreImage.color, 0);
        goScoreText.color = AlphaSet(goScoreText.color, 0);
        goScore.transform.localScale = Vector3.one * 3;

        goBestScoreNewText.color = AlphaSet(goBestScoreNewText.color, 0);
        goBestScoreText.color = AlphaSet(goBestScoreText.color, 0);
        if (isNewRecord) { goBestScore.transform.localScale = Vector3.one * 3; } else { goBestScoreNewText.gameObject.SetActive(false); }

        Image goRetryImage = goRetry.GetComponent<Image>();
        Image goMainImage = goMain.GetComponent<Image>();
        goRetryImage.color = AlphaSet(goRetryImage.color, 0);
        goMainImage.color = AlphaSet(goMainImage.color, 0);
        goRetry.GetComponent<Button>().interactable = false;
        goMain.GetComponent<Button>().interactable = false;

        float textFadeTime = 1f;
        //시퀀스 
        Sequence seq = DOTween.Sequence();
        //어두워짐
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           //게임 오버 이미지 내려오며 효과음 재생
           .Append(goRect.DOAnchorPos(goPosition, 1.5f).SetEase(Ease.OutBounce).OnStart(() => 
           { SoundManager.Instance.PlaySfx(SoundManager.Sfx.gameover); }))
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
        //버튼 등장 후 상호작용 활성화
        seq.Append(goRetryImage.DOFade(1, 0.5f))
           .Join(goMainImage.DOFade(1, 0.5f).OnComplete(() =>
           {
               goRetry.GetComponent<Button>().interactable = true;
               goMain.GetComponent<Button>().interactable = true;
           }));
    }

    private Color AlphaSet(Color c, float alpha)
    {
        c.a = alpha;
        return c;
    }

    [Header("#Game Info")]
    [SerializeField] private GameObject speedUpText;
    /* 이번 게임의 정보가 들어가있는 클래스 */
    public class GameInfo
    {
        //벨트 속도가 변화하는 큐(N개의 박스가 남았을 때, 벨트의 속도를 M으로 조정)
        //BeltMapManager에서 데이터 삽입
        private Queue<(int, float)> beltSpeedQueue = new Queue<(int, float)>();
        public (int, float) PopBeltSpeedQueue()
        {
            //pop한다는 건 beltSpeed가 변화했다는 것
            //게임 시작 전 pop이 아니면 speedUpText 움직이기
            if (instance.GetGameProgress() == 1)
            {
                RectTransform speedUpTextRectTransform = instance.speedUpText.GetComponent<RectTransform>();
                instance.speedUpText.SetActive(true);

                Vector3 nowPos = speedUpTextRectTransform.anchoredPosition;
                nowPos.x = -96;
                speedUpTextRectTransform.anchoredPosition = nowPos;
                float EndPosX = nowPos.x * -1;

                //텍스트 등장
                speedUpTextRectTransform.DOAnchorPosX(0, 1f).SetEase(Ease.OutCubic).OnComplete(() =>
                {
                    //텍스트 퇴장
                    speedUpTextRectTransform.DOAnchorPosX(EndPosX, 1f).SetEase(Ease.InCubic).OnComplete(() =>
                    {
                        instance.speedUpText.SetActive(false);
                    });
                });
            }
            if (beltSpeedQueue.Count == 0)
                return (-1, -1);
            return beltSpeedQueue.Dequeue();
        }
        public void AppendBeltSpeedQueue(int boxNum, float beltSpeed)
        {
            beltSpeedQueue.Enqueue((boxNum, beltSpeed));
        }

        //암전 시간 (기본값에 수정이 필요할 경우 beltMapManager에서 관리)
        public float droneDarknessTime = 3;
        //일반 드론 생성 주기
        public float normalDroneSpawnInterval = 0;
        //폭탄 드론 생성 주기
        public float bombDroneSpawnInterval = 0;
    }
}
