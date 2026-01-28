using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif
using UnityEngine.SocialPlatforms;

public class GPGSManager : MonoBehaviour
{
    void Awake()
    {
        GPGS_LogIn();
    }

    public void GPGS_LogIn()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.Authenticate(ProcessAuthentication);
#endif
    }

#if UNITY_ANDROID
    internal void ProcessAuthentication(SignInStatus status)
    {
        if (status == SignInStatus.Success)
        {
            // Continue with Play Games Services
        }
        else
        {
            // Disable your integration with Play Games Services or show a login button
            // to ask users to sign-in. Clicking it should call
            // PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication).
        }
    }
#endif

    //리더보드 UI 표시
    public void ShowLeaderboardUI()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.ShowLeaderboardUI(GPGSIds.leaderboard);
#endif
    }

    //박스 스코어 리더보드 등록
    public static void ReportBoxScore(int score)
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.ReportScore(score, GPGSIds.leaderboard, (bool success) => { });
#endif
    }

    //업적 목록 표시
    public void ShowAchievementUI()
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.ShowAchievementsUI();
#endif
    }

    //업적 해금 처리
    public static void UnlockAchievement(string GPGSId)
    {
#if UNITY_ANDROID
        PlayGamesPlatform.Instance.UnlockAchievement(GPGSId, (bool success) => { });
#endif
    }
}
