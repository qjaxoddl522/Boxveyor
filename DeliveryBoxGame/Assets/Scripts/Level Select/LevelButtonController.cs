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
        //클래식
        if (level >= 0)
        {
            SaveManager.Instance.gameData.lastPlayedStage = level;
            SaveManager.Instance.isEndless = false;
            SaveManager.Instance.SetGameLevel(level);
        }
        //엔드리스
        else
        {
            SaveManager.Instance.gameData.lastPlayedStage = SaveManager.stageNum;
            SaveManager.Instance.isEndless = true;
            //스테이지 결정
            SaveManager.Instance.SetGameLevel(3);
        }
        buttonBehavior.BtnLoadScene("Ingame");
    }
}
