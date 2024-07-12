using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonController : MonoBehaviour
{
    [SerializeField] private LevelButton[] levelbuttons;
    [SerializeField] private Sprite starSprite;

    [SerializeField] private ButtonBehavior buttonBehavior;

    void Start()
    {
        for (int i=0; i<SaveManager.stageNum; i++)
        {
            levelbuttons[i].starNum = SaveManager.Instance.gameData.star[i];

            if (levelbuttons[i].starNum < 0)
            {
                levelbuttons[i].button.interactable = false;
                levelbuttons[i].buttonImage.color = Color.gray;
                levelbuttons[i].lockObj.SetActive(true);
            }
            else
            {
                for (int j = 0; j < levelbuttons[i].starNum; j++)
                {
                    levelbuttons[i].starImages[j].sprite = starSprite;
                }
            }
        }
    }

    public void LevelStart(int level)
    {
        SaveManager sm = SaveManager.Instance;
        //클래식
        if (level >= 0)
        {
            sm.gameData.lastPlayedStage = level;
            sm.isEndless = false;
            sm.SetGameLevel(level);
        }
        //엔드리스
        else
        {
            sm.gameData.lastPlayedStage = SaveManager.stageNum;
            sm.isEndless = true;
            //스테이지 결정
            int stage = sm.GetStage_Endless(sm.GetDay_Endless());
            sm.SetGameLevel(stage);
        }
        buttonBehavior.BtnLoadScene("Ingame");
    }
}
