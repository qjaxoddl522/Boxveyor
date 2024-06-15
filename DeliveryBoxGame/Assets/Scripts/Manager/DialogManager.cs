using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    public DialogData dialogData; //대화 데이터 클래스
    public GameStartManager gameStartManager; //게임 시작 매니저(애니메이션 종료 후 패널 등장 이벤트 전달)

    public Animator dialogAnim; //대화창 애니메이터
    public Image dialogPanel; //현재 대화창 이미지 UI
    public Sprite[] dialogPanelSprite; //대화창 이미지 UI 스프라이트
    public TextMeshProUGUI talkText; //대화 텍스트 UI

    public Animator characterAnim; //캐릭터 애니메이터
    public Image characterImage; //캐릭터 초상화 이미지

    public float typeSpeed; //대사 타이핑 속도(짧을 수록 빠름)

    public bool isTalk; //대화중인지 확인
    public string talkData; //현재 대화 내용
    public int talkID; //현재 대화 ID
    public int talkIndex; //다음 대화 순서 인덱스

    private Coroutine typeCorutine; //대사 타이핑 코루틴(스킵 용도)

    void Start()
    {
        talkText.text = string.Empty;
        StartDialog(GameManager.Instance.GetGameLevel());
    }

    //터치 이벤트
    private void OnTouchDown(Vector2 position, Collider2D collider)
    {
        if (isTalk)
        {
            //대사 타이핑 스킵
            if (talkText.text.Length < talkData.Length)
            {
                StopCoroutine(typeCorutine);
                talkText.text = talkData;
            }
            //이미 대사가 전부 나왔으면 다음 대사 타이핑
            else
            {
                NextLine();
            }
        }
    }

    //대화 시작
    public void StartDialog(int id)
    {
        dialogAnim.SetBool("isShow", true);

        talkID = id;
        //NextLine(); //DialogBoxUp 애니메이션 종료 이벤트로 실행
    }

    //다음 대사 넘김
    public void NextLine()
    {
        //첫 대사 직전 패널 스프라이트 변경 및 애니메이션 설정
        if (talkIndex == 0)
        {
            dialogPanel.sprite = dialogPanelSprite[1];

            isTalk = true;
            characterAnim.SetBool("isTalkStart", isTalk);
        }

        //다음 대사 가져오기
        var talkPortraitData = dialogData.getTalkData(talkID, talkIndex);

        //대화 종료
        if (talkPortraitData == null)
        {
            dialogAnim.SetBool("isShow", false);
            isTalk = false;
            characterAnim.SetBool("isTalkStart", isTalk);

            dialogPanel.sprite = dialogPanelSprite[0];
            talkIndex = 0;
            return;
        }

        //다음 대사 및 캐릭터 이미지 적용
        talkData = talkPortraitData.Split('|')[0];
        talkText.text = string.Empty;
        characterImage.sprite = dialogData.getPortrait(int.Parse(talkPortraitData.Split('|')[1]));
        typeCorutine = StartCoroutine(typeLine(talkData));
        talkIndex++;
    }

    //대사 타이핑
    private IEnumerator typeLine(string talkData)
    {
        foreach (char c in talkData.ToCharArray())
        {
            talkText.text += c;
            if (c != ' ')
                SoundManager.Instance.PlaySfx(SoundManager.Sfx.typing);
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    //가이드 패널 등장
    public void ShowPanel()
    {
        gameStartManager.ShowPanel();
    }

    private void OnEnable()
    {
        TouchManager.Instance.OnTouchDown += OnTouchDown;
    }

    private void OnDisable()
    {
        TouchManager.Instance.OnTouchDown -= OnTouchDown;
    }
}
