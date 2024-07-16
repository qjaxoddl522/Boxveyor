using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class MainManager : MonoBehaviour
{
    [SerializeField] private BoxManager boxManager;
    [SerializeField] private GameObject slimeEasteregg;
    private GPGSManager googleManager;

    void Awake()
    {
        googleManager = GameObject.Find("SystemManager").GetComponent<GPGSManager>();
        Invoke("CreateSlime", 60f);
    }

    void Start()
    {
        boxManager.StartSpawnBox();
    }

    private void CreateSlime()
    {
        Instantiate(slimeEasteregg);
    }

    //업적 보여주기
    public void ShowAchievement()
    {
        googleManager.ShowAchievementUI();
    }

    //리더보드 보여주기
    public void ShowLeaderboard()
    {
        googleManager.ShowLeaderboardUI();
    }
}