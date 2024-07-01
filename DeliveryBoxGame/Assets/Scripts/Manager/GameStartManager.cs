using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class GameStartManager : MonoBehaviour
{
    //csv 파일
    [SerializeField] private TextAsset conditionDataCsvFile;
    private Dictionary<int, string[]> conditionData = new Dictionary<int, string[]>();

    [SerializeField] private BoxManager boxManager;
    [SerializeField] private BeltMapManager beltMapManager;
    [SerializeField] private DialogManager dialogManager;

    private Animator startPanelAnim;
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private TextMeshProUGUI conditionText;
    [SerializeField] private Button startButton;

    //게임 시작 연출 관련
    public Image darkImage;
    public float darkAlpha; //어둠 초기 투명도(다시 어둡게 할 때 사용)
    [SerializeField] private RectTransform lampRectTransform;
    [SerializeField] private Sprite lampOnSprite;
    [SerializeField] private GameObject startText;

    //현재 게임의 레벨ID
    private int level;

    SaveManager sm;
    GameManager gm;

    void Awake()
    {
        startPanelAnim = GetComponent<Animator>();
        conditionData = CsvReader.ReadCsvData(conditionDataCsvFile);
        darkAlpha = darkImage.color.a;
    }

    void Start()
    {
        sm = SaveManager.Instance;
        gm = GameManager.Instance;

        level = sm.GetGameLevel();
        //클래식
        if (!sm.isEndless)
        {
            sm.SetLife(SaveManager.maxLifeNum);

            //대화
            if (level == 1)
                dialogManager.StartDialog(100);
            else if (level == 2)
                dialogManager.StartDialog(200);
            else if (level == 4)
                dialogManager.StartDialog(300);
            else if (level == 7)
                dialogManager.StartDialog(400);
            else
                ShowPanel();
        }
        //엔드리스
        else
        {
            sm.SetLife(sm.gameData.life_endless);

            //대화
            int day = sm.GetDay_Endless();
            if (day == 10)
                dialogManager.StartDialog(-1);
            else
                ShowPanel();
        }

        beltMapManager.GenerateBeltMap(level);
        //beltMapManager.DebugBeltMap();
        beltMapManager.PlaceBeltMap();
        
        //초기 벨트 속도와 그에 맞는 박스 생성 속도 설정
        gm.initBeltSpeed = gm.gameInfo.PopBeltSpeedQueue().Item2;
        gm.initBoxSpawnInterval = gm.GetBoxSpawnInterval(gm.initBeltSpeed);
    }

    public void ShowPanel()
    {
        startPanelAnim.SetBool("isShow", true);
    }

    public void ShowGUI()
    {
        string conditionString = string.Empty;
        for (int i = 0; i < conditionData[sm.GetGameLevel()].Length; i++)
        {
            conditionString += $"- {conditionData[sm.GetGameLevel()][i]}\n";
        }

        string title;
        if (!sm.isEndless)
            title = $"Stage {sm.GetGameLevel().ToString()}";
        else
            title = $"Day {sm.GetDay_Endless().ToString()}";
        dayText.text = title;
        conditionText.text = conditionString.Substring(0, conditionString.Length - 1);

        dayText.gameObject.SetActive(true);
        conditionText.gameObject.SetActive(true);
        startButton.gameObject.SetActive(true);
    }

    //버튼 클릭 시 실행
    public void HidePanelGUI()
    {
        dayText.gameObject.SetActive(false);
        conditionText.gameObject.SetActive(false);
        startButton.gameObject.SetActive(false);

        SoundManager.Instance.PlayBgm(SoundManager.Bgm.stop);
        SoundManager.Instance.PlaySfx(SoundManager.Sfx.startButton);
        startPanelAnim.SetBool("isShow", false);
    }

    //패널 퇴장 애니메이션 종료 시 실행
    public void StartLightOn()
    {
        float lampOriginalPosY = lampRectTransform.anchoredPosition.y;
        //램프 이동
        lampRectTransform.DOAnchorPosY(74, 1.5f).SetEase(Ease.OutBounce).OnComplete(() =>
        {
            //start 텍스트 등장
            RectTransform startTextRectTransform = startText.GetComponent<RectTransform>();
            float textEndPosX = startTextRectTransform.anchoredPosition.x * -1;
            
            startText.SetActive(true);
            startTextRectTransform.DOAnchorPosX(0, 1f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                //불 켜기 + start 텍스트 퇴장
                //darkImage.gameObject.SetActive(false);
                GameManager.Instance.GameStart();
                darkImage.DOFade(0, 1f);
                lampRectTransform.gameObject.GetComponent<Image>().sprite = lampOnSprite;
                
                startTextRectTransform.DOAnchorPosX(textEndPosX, 1f).SetEase(Ease.InCubic).OnComplete(() =>
                {
                    //텍스트 비활성화 + 램프 퇴장
                    startText.SetActive(false);
                    lampRectTransform.DOAnchorPosY(lampOriginalPosY, 1.5f).SetEase(Ease.InSine);
                });
            });
        });
    }
}