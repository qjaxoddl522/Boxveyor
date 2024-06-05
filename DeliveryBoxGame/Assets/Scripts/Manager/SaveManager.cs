using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    //지금까지 분류한 박스의 수
    private int boxScoreTotal = 9999;
    public void SetBoxScoreTotal(int n, bool isSet = true) 
    {
        if (isSet)
            boxScoreTotal = n;
        else
            boxScoreTotal += n;
    }
    public int GetBoxScoreTotal() { return boxScoreTotal; }

    private static SaveManager instance;
    public static SaveManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
