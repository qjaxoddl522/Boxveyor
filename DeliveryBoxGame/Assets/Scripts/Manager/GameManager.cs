using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sequence = DG.Tweening.Sequence;

public class GameManager : MonoBehaviour
{
    public bool isIngameScene; //메인화면과 인게임 구분

    [Header("# Custom Field")]
    [SerializeField] private ButtonBehavior buttonBehavior;
    [SerializeField] private BoxManager boxManager;
    [field: SerializeField] public float boxInterval { get; set; } //박스 사이 간격
    [field: SerializeField] public float objSpawnIntervalRandomRange { get; private set; } //오브젝트 생성 주기 랜덤 범위
    [field: SerializeField] public float gameEndInvokeTime { get; private set; } //게임 종료 시 UI 등장 유예시간

    [Header("# Auto Field")]
    [SerializeField] private float beltSpeed; //벨트 속도
    public float initBeltSpeed; //초기 벨트 속도 (박스 간격 일관성 유지)
    public void SetBeltSpeed(float targetBeltSpeed)
    {
        //벨트 속도의 유연한 변화
        float animationTime = Mathf.Abs(beltSpeed - targetBeltSpeed) * 2.5f;
        DOTween.To(() => beltSpeed, x => beltSpeed = x, targetBeltSpeed, animationTime);
    }
    public float GetBeltSpeed() { return beltSpeed; }

    //남은 박스 수(메인 화면을 위해 1이상으로 설정)
    private int boxNum = 1;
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

    public Sprite starOnSprite; //별 스프라이트
    public Image[] lifeImage; //생명 이미지
    public Sprite[] lifeSprite; //생명 스프라이트
    public TextMeshProUGUI boxNumText; //남은 박스 텍스트

    //이펙트 관련
    public Camera cam; //화면 흔들림 효과 용도
    public Image damgeEffectImage; //피격 이펙트 이미지
    public Transform effectGroup;
    public GameObject smokeEffectPrefab;
    public GameObject starEffectPrefab;

    public GameStartManager gameStartManager;
    private DroneSpawner droneSpawner;
    public GameObject pauseUI;
    private bool isPause = false;
    public bool GetIsPause() { return isPause; }
    public GameObject gameclearUI;
    public GameObject gameoverUI;

    //클리어 UI
    Image gcImage;

    Transform gcStarGroup;
    Image[] gcStarImage;

    Transform gcTotalScore;
    Image gcTotalScoreImage;
    TextMeshProUGUI gcTotalScoreText;

    Transform gcScore;
    TextMeshProUGUI gcScoreText;

    Transform gcButtonGroup;
    Transform gcMain;
    Transform gcNext;
    Image gcMainImage;
    Image gcNextImage;

    //게임오버 UI
    RectTransform goRect;

    Transform goFired;
    TextMeshProUGUI goFiredTextBack;
    TextMeshProUGUI goFiredTextFront;

    Transform goScore;
    Image goScoreImage;
    TextMeshProUGUI goScoreText;

    Transform goBestScore;
    TextMeshProUGUI goBestScoreNewText;
    TextMeshProUGUI goBestScoreText;

    Transform goButtonGroup;
    Transform goMain;
    Transform goRetry;
    Image goMainImage;
    Image goRetryImage;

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
        }
        else
        {
            Destroy(gameObject);
        }

        droneSpawner = GetComponent<DroneSpawner>();

        if (isIngameScene)
        {
            gameInfo = new GameInfo();

            //클리어 UI 정의
            gcImage = gameclearUI.transform.GetChild(0).GetComponent<Image>();

            gcStarGroup = gameclearUI.transform.GetChild(1);
            gcStarImage = new Image[gcStarGroup.childCount];
            for (int i = 0; i < gcStarImage.Length; i++)
                gcStarImage[i] = gcStarGroup.GetChild(i).GetComponent<Image>();

            gcTotalScore = gameclearUI.transform.GetChild(2);
            gcTotalScoreImage = gcTotalScore.GetChild(0).GetComponent<Image>();
            gcTotalScoreText = gcTotalScore.GetChild(1).GetComponent<TextMeshProUGUI>();

            gcScore = gameclearUI.transform.GetChild(3);
            gcScoreText = gcScore.GetComponent<TextMeshProUGUI>();

            gcButtonGroup = gameclearUI.transform.GetChild(4);
            gcMain = gcButtonGroup.GetChild(0);
            gcNext = gcButtonGroup.GetChild(1);
            gcMainImage = gcMain.GetComponent<Image>();
            gcNextImage = gcNext.GetComponent<Image>();

            //게임오버 UI 정의
            goRect = gameoverUI.transform.GetChild(0).GetComponent<RectTransform>();

            goFired = gameoverUI.transform.GetChild(1);
            goFiredTextBack = goFired.GetChild(0).GetComponent<TextMeshProUGUI>();
            goFiredTextFront = goFired.GetChild(1).GetComponent<TextMeshProUGUI>();

            goScore = gameoverUI.transform.GetChild(2);
            goScoreImage = goScore.GetChild(0).GetComponent<Image>();
            goScoreText = goScore.GetChild(1).GetComponent<TextMeshProUGUI>();

            goBestScore = gameoverUI.transform.GetChild(3);
            goBestScoreNewText = goBestScore.GetChild(0).GetComponent<TextMeshProUGUI>();
            goBestScoreText = goBestScore.GetChild(1).GetComponent<TextMeshProUGUI>();

            goButtonGroup = gameoverUI.transform.GetChild(4);
            goMain = goButtonGroup.GetChild(0);
            goRetry = goButtonGroup.GetChild(1);
            goMainImage = goMain.GetComponent<Image>();
            goRetryImage = goRetry.GetComponent<Image>();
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
            //스테이지 선택화면이면 메인화면으로
            else if (SceneManager.GetActiveScene().name == "Select_Stage")
            {
                buttonBehavior.BtnLoadScene("Main");
            }
            //메인화면이면 게임 종료
            else
            {
                Application.Quit();
            }
        }
    }

    //게임 시작할 때 실행됨
    public void GameStart()
    {
        (boxManager.speedUpBoxNum, boxManager.speedUpBelt) = gameInfo.PopBeltSpeedQueue();
        SetBeltSpeed(initBeltSpeed);
        boxManager.StartSpawnBox();

        SetGameProgress(1);

        if (isIngameScene)
        {
            if (gameInfo.bombDroneSpawnInterval > 0)
                StartCoroutine(droneSpawner.SpawnDronePrefab(true));
            if (gameInfo.normalDroneSpawnInterval > 0)
                StartCoroutine(droneSpawner.SpawnDronePrefab(false));
        }

        SoundManager.Bgm bgm;
        int lv = (SaveManager.Instance.GetGameLevel() % 9 / 3) + 1;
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
        //진행중이고, 엔드리스가 아니고, Fade가 끝난 상태
        if (gameProgress == 1 && !SaveManager.Instance.isEndless && !gameStartManager.darkFade.IsActive())
        {
            //일시 정지
            if (!isPause)
            {
                isPause = true;
            }
            //일시 정지 해제
            else
            {
                SaveManager.Instance.SaveGame();
                isPause = false;
            }
            pauseUI.SetActive(isPause);
            SoundManager.Instance.PlayBgm(SoundManager.Bgm.pause);
            gameStartManager.darkImage.color = AlphaSet(gameStartManager.darkImage.color, 
                (isPause) ? gameStartManager.darkAlpha : 0);
        }
    }

    public void GameClear_Classic()
    {
        gameclearUI.SetActive(true);

        //수치 설정
        SaveManager sm = SaveManager.Instance;
        int star = sm.GetLife();
        int nowlevelIdx = sm.GetGameLevel() - 1;
        sm.gameData.star[nowlevelIdx] = Mathf.Max(sm.gameData.star[nowlevelIdx], star);
        if (sm.GetGameLevel() < SaveManager.stageNum)
            sm.gameData.star[nowlevelIdx + 1] = Mathf.Max(sm.gameData.star[nowlevelIdx + 1], 0);
        sm.SaveGame();

        //업적 해금
        if (sm.GetGameLevel() == 1)
            GPGSManager.UnlockAchievement(GPGSIds.achievement);
        if (sm.GetGameLevel() == 9)
            GPGSManager.UnlockAchievement(GPGSIds.achievement_2);
        if (sm.GetGameLevel() == SaveManager.stageNum)
            GPGSManager.UnlockAchievement(GPGSIds.achievement_3);
        if (CheckAllStars())
            GPGSManager.UnlockAchievement(GPGSIds.achievement_4);

        gcTotalScore.gameObject.SetActive(false);
        gcScore.gameObject.SetActive(false);
        if (sm.GetGameLevel() == SaveManager.stageNum)
            gcNext.gameObject.SetActive(false);
        //다음 버튼을 눌렀을 때 등장해야하는 레벨 설정
        sm.SetGameLevel(sm.GetGameLevel() + 1);

        //위치, 투명도 설정
        gcImage.color = AlphaSet(gcImage.color, 0);

        foreach (Image st in gcStarImage)
            st.color = AlphaSet(st.color, 0);
        
        gcNextImage.color = AlphaSet(gcNextImage.color, 0);
        gcMainImage.color = AlphaSet(gcMainImage.color, 0);
        gcNext.GetComponent<Button>().interactable = false;
        gcMain.GetComponent<Button>().interactable = false;

        //시퀀스
        Sequence seq = DOTween.Sequence();
        //어두워짐
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           //게임 클리어 이미지 등장하며 효과음 재생
           .Append(gcImage.DOFade(1, 1f))
           .Join(DOVirtual.DelayedCall(0.3f, () =>
           { SoundManager.Instance.PlaySfx(SoundManager.Sfx.clear); }));
           //빈 별 등장 후 별 수만큼 하나씩 켜짐
        foreach (Image st in gcStarImage)
            seq.Append(st.DOFade(1, 0.2f));
        seq.AppendInterval(0.5f);
        for (int i = 0; i < star; i++)
        {
            int index = i; //for문에서 람다 사용할 경우 변수 캡쳐 필수
            seq.AppendCallback(() => {
                gcStarImage[index].sprite = starOnSprite;
                Vector3 effectPos = new Vector3(gcStarImage[index].transform.position.x, gcStarImage[index].transform.position.y);
                Instantiate(starEffectPrefab, effectPos, Quaternion.identity, effectGroup);
                SoundManager.Instance.PlaySfx(SoundManager.Sfx.star + index);
            })
               .AppendInterval(0.5f);
        }
           //버튼 등장 후 상호작용 활성화
        seq.Append(gcNextImage.DOFade(1, 0.5f))
           .Join(gcMainImage.DOFade(1, 0.5f).OnComplete(() =>
           {
               gcNext.GetComponent<Button>().interactable = true;
               gcMain.GetComponent<Button>().interactable = true;
           }));
    }

    private bool CheckAllStars()
    {
        for (int i = 1; i < SaveManager.stageNum; i++)
        {
            if (SaveManager.Instance.gameData.star[i] != 3)
                return false;
        }
        return true;
    }

    public void GameClear_Endless()
    {
        gameclearUI.SetActive(true);

        //수치 설정
        SaveManager sm = SaveManager.Instance;
        int originTotalScore = sm.GetBoxScoreTotal_Endless();
        int score = GetBoxScore();
        int totalScore = originTotalScore + score;
        sm.SetBoxScoreTotal_Endless(totalScore);
        gcTotalScoreText.text = originTotalScore.ToString();
        gcScoreText.text = "+" + score.ToString();
        gcStarGroup.gameObject.SetActive(false);

        //업적 확인
        int day = sm.GetDay_Endless();
        if (day == 10)
            GPGSManager.UnlockAchievement(GPGSIds.achievement_5);
        else if (day == 30)
            GPGSManager.UnlockAchievement(GPGSIds.achievement_6);

        //엔드리스 데이터 설정
        sm.SetDay_Endless(1, false);
        //스테이지 결정
        int stage = sm.GetStage_Endless(sm.GetDay_Endless());
        sm.SetGameLevel(stage);
        //임시 초기화했던 엔드리스 데이터 다시 저장
        sm.SyncGameToData_Endless();
        sm.SaveGame();

        //위치, 투명도 설정
        gcImage.color = AlphaSet(gcImage.color, 0);

        gcTotalScoreImage.color = AlphaSet(gcTotalScoreImage.color, 0);
        gcTotalScoreText.color = AlphaSet(gcTotalScoreText.color, 0);

        gcScoreText.color = AlphaSet(gcScoreText.color, 0);
        
        Image gcNextImage = gcNext.GetComponent<Image>();
        Image gcMainImage = gcMain.GetComponent<Image>();
        gcNextImage.color = AlphaSet(gcNextImage.color, 0);
        gcMainImage.color = AlphaSet(gcMainImage.color, 0);
        gcNext.GetComponent<Button>().interactable = false;
        gcMain.GetComponent<Button>().interactable = false;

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
               gcNext.GetComponent<Button>().interactable = true;
               gcMain.GetComponent<Button>().interactable = true;
           }))
           .Join(gcScoreText.DOFade(0, textFadeTime).SetDelay(0.5f))
           .Join(gcScore.DOMoveY(gcTotalScore.position.y, textFadeTime))
           .Join(DOVirtual.Float(originTotalScore, totalScore, textFadeTime, value =>
           {
               gcTotalScoreText.text = Mathf.RoundToInt(value).ToString();
           }).SetEase(Ease.OutCirc));
    }

    public void GameOver_Classic()
    {
        gameoverUI.SetActive(true);

        goScoreImage.gameObject.SetActive(false);
        goScoreText.gameObject.SetActive(false);
        goBestScore.gameObject.SetActive(false);

        //위치, 투명도 설정
        Vector3 goPosition = goRect.anchoredPosition;
        goRect.anchoredPosition = new Vector3(0, 100, 0);

        goFiredTextBack.color = AlphaSet(goFiredTextBack.color, 0);
        goFiredTextFront.color = AlphaSet(goFiredTextFront.color, 0);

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
           //버튼 등장 후 상호작용 활성화
           .Append(goRetryImage.DOFade(1, 0.5f))
           .Join(goMainImage.DOFade(1, 0.5f).OnComplete(() =>
           {
               goRetry.GetComponent<Button>().interactable = true;
               goMain.GetComponent<Button>().interactable = true;
           }));
    }

    public void GameOver_Endless()
    {
        gameoverUI.SetActive(true);

        //수치 설정
        SaveManager sm = SaveManager.Instance;

        int totalBox = sm.GetBoxScoreTotal_Endless() + boxScore;
        int bestBox = sm.gameData.boxHighScore_endless;
        bool isNewRecord_Box = (totalBox > bestBox);

        int totalDay = sm.GetDay_Endless();
        int bestDay = sm.gameData.dayHighScore_endless;
        bool isNewRecord_Day = (totalDay > bestDay);

        goScoreText.text = totalBox.ToString();
        goBestScoreText.text = "BEST " + Mathf.Max(totalBox, bestBox).ToString();
        //최고 점수 갱신
        if (isNewRecord_Box)
        {
            sm.gameData.boxHighScore_endless = totalBox;
            GPGSManager.ReportBoxScore(totalBox);
        }
        if (isNewRecord_Day)
        {
            sm.gameData.dayHighScore_endless = totalDay;
        }
        //엔드리스 게임 수치 초기화
        SaveManager.Instance.gameData.InitEndlessData();
        SaveManager.Instance.SyncDataToGame_Endless(false);
        sm.SaveGame();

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
        if (isNewRecord_Box) { goBestScore.transform.localScale = Vector3.one * 3; } else { goBestScoreNewText.gameObject.SetActive(false); }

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
        if (isNewRecord_Box) { seq.Join(goBestScore.DOScale(1, textFadeTime).SetEase(Ease.InCubic)); }
        //버튼 등장 후 상호작용 활성화
        seq.Append(goMainImage.DOFade(1, 0.5f))
           .Join(goRetryImage.DOFade(1, 0.5f).OnComplete(() =>
           {
               goMain.GetComponent<Button>().interactable = true;
               goRetry.GetComponent<Button>().interactable = true;
           }));
    }

    //생명 이미지 갱신
    public void RefreshLifeImage()
    {
        int lifeNum = SaveManager.Instance.GetLife();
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

    //생명 감소 이펙트
    public void DamageEffect()
    {
        damgeEffectImage.DOFade(1, 0f);
        damgeEffectImage.DOFade(0, 2f);
        cam.transform.DOShakePosition(1f, 0.1f);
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
                speedUpTextRectTransform.DOAnchorPosX(0, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
                {
                    //텍스트 퇴장
                    speedUpTextRectTransform.DOAnchorPosX(EndPosX, 0.5f).SetEase(Ease.InQuad).OnComplete(() =>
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

        //암전 시간 (기본값)
        public float droneDarknessTime = 2;
        //일반 드론 생성 주기
        public float normalDroneSpawnInterval = 0;
        //폭탄 드론 생성 주기
        public float bombDroneSpawnInterval = 0;
    }
}
