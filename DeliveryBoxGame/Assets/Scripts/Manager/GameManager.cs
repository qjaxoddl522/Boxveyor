using DG.Tweening;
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

    public int gameLevel; //게임 ID(n일차에 따라 변화)

    [SerializeField] private float beltSpeed; //벨트 속도
    public void SetBeltSpeed(float n)
    {
        DOTween.To(() => beltSpeed, x => beltSpeed = x, n, Mathf.Abs(beltSpeed - n) * 2);
    }
    public float GetBeltSpeed()
    {
        return beltSpeed;
    }

    private int lifeNum; //남은 생명 수
    public void SetLife(int n, bool isSet = true)
    {
        if (isSet)
        {
            lifeNum = n;
        }
        else
        {
            if (n < 0)
            {
                //생명 감소 이펙트
                damgeEffectImage.DOFade(1, 0f);
                damgeEffectImage.DOFade(0, 2f);
                cam.transform.DOShakePosition(1f, 0.1f);
            }
            lifeNum += n;
        }

        //살아있는 기회
        for (int i = 0; i < lifeNum; i++)
        {
            lifeImage[i].sprite = lifeSprite[0];
        }

        //실패한 기회
        for (int i = lifeImage.Length - 1; i >= lifeNum; i--)
        {
            lifeImage[i].sprite = lifeSprite[1];
        }
    }
    public int GetLifeNum() { return lifeNum; }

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

    void Start()
    {
        lifeNum = lifeImage.Length;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    //게임을 시작할 때 처리
    public void GameStart()
    {
        SetBeltSpeed(1);
    }

    //게임이 끝났을 때 처리
    public void GameEnd()
    {
        SetBeltSpeed(0);

        //게임 오버
        if (GetLifeNum() == 0)
        {
            Invoke("GameOver", 1.5f);
        }
    }

    public void GameOver()
    {
        gameoverUI.SetActive(true);

        //게임오버 UI 초기 선언
        RectTransform go = gameoverUI.transform.GetChild(0).GetComponent<RectTransform>();
        Transform goFired = gameoverUI.transform.GetChild(1);
        TextMeshProUGUI goFiredTextBack = goFired.GetChild(0).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI goFiredTextFront = goFired.GetChild(1).GetComponent<TextMeshProUGUI>();
        Transform goScore = gameoverUI.transform.GetChild(2);
        Image goScoreImage = goScore.GetChild(0).GetComponent<Image>();
        TextMeshProUGUI goScoreText = goScore.GetChild(1).GetComponent<TextMeshProUGUI>();
        Transform goRetry = gameoverUI.transform.GetChild(3);
        Transform goMain = gameoverUI.transform.GetChild(4);

        //수치 설정
        goScoreText.text = SaveManager.Instance.GetBoxScoreTotal().ToString();

        //위치, 투명도 초기화
        Vector3 goPosition = go.anchoredPosition;
        go.anchoredPosition = new Vector3(0, 100, 0);

        goFiredTextBack.color = new Color(goFiredTextBack.color.r, goFiredTextBack.color.g, goFiredTextBack.color.b, 0);
        goFiredTextFront.color = new Color(goFiredTextFront.color.r, goFiredTextFront.color.g, goFiredTextFront.color.b, 0);
        goScoreImage.color = new Color(goScoreImage.color.r, goScoreImage.color.g, goScoreImage.color.b, 0);
        goScoreText.color = new Color(goScoreText.color.r, goScoreText.color.g, goScoreText.color.b, 0);

        Image goRetryImage = goRetry.GetComponent<Image>();
        goRetryImage.color = new Color(goRetryImage.color.r, goRetryImage.color.g, goRetryImage.color.b, 0);
        Image goMainImage = goMain.GetComponent<Image>();
        goMainImage.color = new Color(goRetryImage.color.r, goRetryImage.color.g, goRetryImage.color.b, 0);

        float textFadeTime = 1.5f;
        //시퀀스 작성
        Sequence seq = DOTween.Sequence();
        seq.Append(gameStartManager.darkImage.DOFade(gameStartManager.darkAlpha, 1f))
           .Append(go.DOAnchorPos(goPosition, 2f).SetEase(Ease.OutBounce))
           .Append(goFiredTextBack.DOFade(1, textFadeTime)).Join(goFiredTextFront.DOFade(1, textFadeTime))
           .Append(goScoreImage.DOFade(1, textFadeTime)).Join(goScoreText.DOFade(1, textFadeTime))
           .Append(goRetryImage.DOFade(1, 0.5f))
           .Append(goMainImage.DOFade(1, 0.5f));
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
