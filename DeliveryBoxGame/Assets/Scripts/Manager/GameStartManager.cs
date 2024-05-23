using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameStartManager : MonoBehaviour
{
    //csv 파일
    [SerializeField] private TextAsset conditionDataCsvFile;
    private Dictionary<int, string[]> conditionData = new Dictionary<int, string[]>();

    private Animator startPanelAnim;
    [SerializeField] private TextMeshProUGUI conditionText;
    [SerializeField] private Button startButton;

    void Awake()
    {
        startPanelAnim = GetComponent<Animator>();
        conditionData = GameManager.ReadCSVData(conditionDataCsvFile);
    }

    public void ShowPanel()
    {
        startPanelAnim.SetBool("isShow", true);
    }

    public void ShowGUI()
    {
        string conditionString = string.Empty;
        for (int i = 0; i < conditionData[GameManager.gameLevel].Length; i++)
        {
            conditionString += $"{i+1}. {conditionData[GameManager.gameLevel][i]}\n";
        }
        //마지막 엔터는 제외
        conditionText.text = conditionString.Substring(0, conditionString.Length - 1);

        conditionText.gameObject.SetActive(true);
        startButton.gameObject.SetActive(true);
    }
}
