using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    private Animator StartPanelAnim;

    void Awake()
    {
        StartPanelAnim = GetComponent<Animator>();
    }

    public void ShowPanel()
    {
        StartPanelAnim.SetBool("isShow", true);
    }

    public void ShowGUI()
    {
        Debug.Log("텍스트, 버튼 활성화");
    }
}
