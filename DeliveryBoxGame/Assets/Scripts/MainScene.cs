using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainScene : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform boxGroup;

    public List<MainSceneBox> boxPool;
    public int poolSize;
    public int poolCursor;

    void Awake()
    {
        Application.targetFrameRate = 60; //프레임 고정

        //박스 풀 생성
        boxPool = new List<MainSceneBox>();
        for (int i = 0; i < poolSize; i++) {
            MakeBox();
        }

        //박스 생성
        
    }

    MainSceneBox MakeBox()
    {
        GameObject box = Instantiate(boxPrefab, boxGroup);
        MainSceneBox instantBox = box.GetComponent<MainSceneBox>();
        box.name = "box" + boxPool.Count;
        boxPool.Add(instantBox);

        return instantBox;
    }
}
