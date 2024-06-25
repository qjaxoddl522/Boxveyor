using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int starNum;
    public Button button;
    public Image buttonImage;
    public List<Image> starImages;
    public GameObject lockObj;

    void Awake()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();
        starImages = new List<Image>();
        for (int i = 0; i < 3; i++)
        {
            starImages.Add(transform.GetChild(i).GetComponent<Image>());
        }
        lockObj = transform.GetChild(3).gameObject;
    }
}
