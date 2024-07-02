using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSetter : MonoBehaviour
{
    [Header("#Volume Slider")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        bgmSlider.value = float.Parse(SaveManager.Instance.gameData.bgmVolume);
        sfxSlider.value = float.Parse(SaveManager.Instance.gameData.sfxVolume);
    }

    //슬라이더의 값으로 볼륨 갱신
    public void UpdateBgmVolume()
    {
        float value = Mathf.Round(bgmSlider.value * 100f) / 100f;
        SaveManager.Instance.gameData.bgmVolume = value.ToString();
        SoundManager.Instance.SetBgmVolume(value);
    }

    public void UpdateSfxVolume()
    {
        float value = Mathf.Round(sfxSlider.value * 100f) / 100f;
        SaveManager.Instance.gameData.sfxVolume = value.ToString();
        SoundManager.Instance.SetSfxVolume(value);
    }
}
