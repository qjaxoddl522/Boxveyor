using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class MainManager : MonoBehaviour
{
    [SerializeField] private BoxManager boxManager;
    void Awake()
    {
        Application.targetFrameRate = 60;

        GameManager.Instance.isIngameScene = false;
        boxManager.StartSpawnBox();
        SoundManager.Instance.PlayBgm(SoundManager.Bgm.main);
    }

    //업적 버튼
    private void Achievement()
    {
        PlayerPrefs.DeleteAll();
    }

    //랭킹 버튼
    private void Ranking()
    {

    }
}