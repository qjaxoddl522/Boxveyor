using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("#BGM")]
    public AudioClip[] bgmClip;
    public float bgmDefaultVolume;
    public float bgmVolume;
    AudioSource bgmPlayer;

    public enum Bgm
    {
        stop, //정지
        pause, //일시 정지
        main, //메인 화면
        lv100 = 3, //gameLevel 100번대
        lv200 = 6, //gameLevel 200번대
        lv300 = 10, //gameLevel 300번대
    }

    [Header("#SFX")]
    public AudioClip[] sfxClip;
    public float sfxDefaultVolume;
    public float sfxVolume;
    public int channel; //동시에 나올 효과음의 수
    AudioSource[] sfxPlayer;
    int channelIndex; //마지막으로 플레이한 채널 번호

    public enum Sfx
    {
        button, //UI 버튼
        classifier, //분류기
        success, //상자 분류 성공
        fail, //상자 분류 실패
        clear, //클리어
        gameover, //게임 오버
        typing, //대사 타이핑
        startButton, //시작 버튼
        empExplode, //드론 폭탄 터짐
        droneExplode, //드론 터짐
        star, //클리어 별 생길 때 (3개)
    }

    private static SoundManager instance;
    public static SoundManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);

            Init();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Init()
    {
        //배경음 플레이어 초기화
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.parent = transform;
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmVolume = bgmDefaultVolume;

        //효과음 플레이어 초기화
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayer = new AudioSource[channel];

        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            sfxPlayer[i] = sfxObject.AddComponent<AudioSource>();
            sfxPlayer[i].playOnAwake = false;
        }
        sfxVolume = sfxDefaultVolume;
    }

    public void PlayBgm(Bgm bgm)
    {
        if (bgm == Bgm.stop)
            bgmPlayer.Stop();
        else if (bgm == Bgm.pause)
        {
            if (bgmPlayer.isPlaying)
                bgmPlayer.Pause();
            else
                bgmPlayer.Play();
        }
        else
        {
            int randomIndex = 0;
            //3개
            if (bgm == Bgm.lv100 || bgm == Bgm.lv300)
                randomIndex = Random.Range(0, 3);
            //4개
            else if (bgm == Bgm.lv200)
                randomIndex = Random.Range(0, 4);
            bgmPlayer.clip = bgmClip[(int)bgm + randomIndex];
            bgmPlayer.Play();
        }
    }
    public void SetBgmVolume(float volume)
    {
        bgmPlayer.volume = bgmVolume * volume;
    }
    public bool IsBgmPlaying() { return bgmPlayer.isPlaying; }
    public void FadeOutBgm(float fadeTime)
    {
        DOTween.To(() => bgmVolume, x => {
            bgmVolume = x;
            SetBgmVolume(float.Parse(SaveManager.Instance.gameData.bgmVolume));
        }, 0, fadeTime).OnComplete(() => {
            PlayBgm(Bgm.stop);
            bgmVolume = bgmDefaultVolume;
            SetBgmVolume(float.Parse(SaveManager.Instance.gameData.bgmVolume));
        });
    }

    public void PlaySfx(Sfx sfx)
    {
        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            //재생시켜볼 채널 인덱스
            int loopIndex = (channelIndex + i) % sfxPlayer.Length;

            //이미 재생되고 있는 효과음이면 다음 채널로
            if (sfxPlayer[loopIndex].isPlaying)
                continue;

            channelIndex = loopIndex;
            sfxPlayer[loopIndex].clip = sfxClip[(int)sfx];
            sfxPlayer[loopIndex].Play();
            break;
        }
    }
    public void SetSfxVolume(float volume)
    {
        foreach (AudioSource sfx in sfxPlayer)
            sfx.volume = sfxVolume * volume;
    }
}
