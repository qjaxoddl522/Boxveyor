using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public Animator transition; //씬 전환 실행 애니메이터

    public float transitionTime = 1.0f; //전환 대기 시간

    public GameObject image; //화면 전환에 사용하는 이미지 오브젝트
    private static bool _isGameStart; //첫 실행인지 확인

    void Awake()
    {
        //첫 실행이면 
        if (!_isGameStart)
            _isGameStart = true;
        else
            image.SetActive(true);
    }

    public void _LoadScene(string sceneName)
    {
        image.SetActive(true);
        StartCoroutine(LoadSceneCor(sceneName));
    }

    IEnumerator LoadSceneCor(string sceneName)
    {
        transition.SetTrigger("SceneOut");

        yield return new WaitForSeconds(transitionTime);

        DOTween.KillAll(true);
        SceneManager.LoadScene(sceneName);
    }
}
