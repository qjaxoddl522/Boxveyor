using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBehavior : MonoBehaviour
{
    public GameObject clickedBtn; //클릭된 버튼 객체
    //EventSystem.current.currentSelectedGameObject를 통해 받아올 수 있다.

    private Button[] buttons; //씬에 존재하는 모든 버튼 객체
    private SceneLoader sceneLoader;

    public void Awake()
    {
        buttons = FindObjectsOfType<Button>();
        sceneLoader = GameObject.Find("SceneLoader").GetComponent<SceneLoader>();
    }

    public void BtnLoadScene(string sceneName)
    {
        //씬 전환 도중에는 모든 버튼 클릭 비활성화
        foreach (var button in buttons)
            button.interactable = false;
        sceneLoader._LoadScene(sceneName);
    }
}
