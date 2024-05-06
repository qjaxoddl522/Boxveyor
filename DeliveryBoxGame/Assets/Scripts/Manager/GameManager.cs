using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int gameLevel = 1; //게임 난이도(n일차 마다 올라감)

    void Awake()
    {
        Application.targetFrameRate = 60;
    }
}
