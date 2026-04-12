using System;
using System.Text;
using UnityEngine;

/// <summary>
/// iOS Apple Sign-In 전담 매니저.
/// TitleManager에서 Initialize() 호출 후 Login()을 호출하면 됩니다.
/// 에디터/Android에서는 스텁 구현이 사용됩니다.
/// </summary>
public class AppleSignInManager : MonoBehaviour
{
    public static AppleSignInManager Instance { get; private set; }

    // 로그인 결과 콜백
    public Action<string, string> OnLoginSuccess; // (userId, identityToken)
    public Action<string>         OnLoginFailed;  // (errorMessage)

#if UNITY_IOS && !UNITY_EDITOR
    AppleAuth.IAppleAuthManager appleAuthManager;
#endif

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
#if UNITY_IOS && !UNITY_EDITOR
        appleAuthManager?.Update();
#endif
    }

    /// <summary>
    /// AppleAuthManager 초기화. TitleManager.Start() 또는 Awake()에서 호출.
    /// </summary>
    public void Initialize()
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (!AppleAuth.AppleAuthManager.IsCurrentPlatformSupported)
        {
            Debug.LogWarning("[AppleSignIn] 현재 플랫폼에서 지원되지 않습니다.");
            return;
        }
        var deserializer = new AppleAuth.Native.PayloadDeserializer();
        appleAuthManager = new AppleAuth.AppleAuthManager(deserializer);
        Debug.Log("[AppleSignIn] 초기화 완료");
#else
        Debug.LogWarning("[AppleSignIn] 에디터/Android에서는 지원되지 않습니다.");
#endif
    }

    /// <summary>
    /// 저장된 자격증명으로 자동 로그인 시도 (앱 재시작 시 호출).
    /// </summary>
    public void TryQuickLogin(string savedUserId, Action onSuccess, Action onFail)
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (appleAuthManager == null) { onFail?.Invoke(); return; }

        appleAuthManager.GetCredentialState(
            savedUserId,
            state =>
            {
                switch (state)
                {
                    case AppleAuth.Enums.CredentialState.Authorized:
                        Debug.Log("[AppleSignIn] 자격증명 유효 → 자동로그인 시도");
                        Login(onSuccess: null, onFail: null);
                        onSuccess?.Invoke();
                        break;
                    case AppleAuth.Enums.CredentialState.Revoked:
                    case AppleAuth.Enums.CredentialState.NotFound:
                        Debug.Log("[AppleSignIn] 자격증명 만료/없음 → 재로그인 필요");
                        onFail?.Invoke();
                        break;
                }
            },
            error =>
            {
                Debug.LogError("[AppleSignIn] GetCredentialState 오류: " + error);
                onFail?.Invoke();
            }
        );
#else
        onFail?.Invoke();
#endif
    }

    /// <summary>
    /// Apple Sign-In UI 호출.
    /// 성공 시 OnLoginSuccess(userId, identityToken) 실행.
    /// </summary>
    public void Login(Action onSuccess = null, Action onFail = null)
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (appleAuthManager == null)
        {
            Debug.LogError("[AppleSignIn] Initialize()가 먼저 호출되어야 합니다.");
            OnLoginFailed?.Invoke("AppleAuthManager not initialized");
            onFail?.Invoke();
            return;
        }

        var loginArgs = new AppleAuth.AppleAuthLoginArgs(
            AppleAuth.Enums.LoginOptions.IncludeEmail | AppleAuth.Enums.LoginOptions.IncludeFullName
        );

        appleAuthManager.LoginWithAppleId(
            loginArgs,
            credential =>
            {
                var appleIdCredential = credential as AppleAuth.Interfaces.IAppleIDCredential;
                if (appleIdCredential == null)
                {
                    string err = "IAppleIDCredential 캐스팅 실패";
                    Debug.LogError("[AppleSignIn] " + err);
                    OnLoginFailed?.Invoke(err);
                    onFail?.Invoke();
                    return;
                }

                string userId        = appleIdCredential.User;
                string identityToken = Encoding.UTF8.GetString(appleIdCredential.IdentityToken);
                string email         = appleIdCredential.Email ?? string.Empty;
                string fullName      = appleIdCredential.FullName != null
                    ? $"{appleIdCredential.FullName.GivenName} {appleIdCredential.FullName.FamilyName}".Trim()
                    : string.Empty;

                Debug.Log($"[AppleSignIn] 로그인 성공 | userId: {userId} | email: {email}");
                PlayerPrefs.SetString("AppleUserId", userId);

                OnLoginSuccess?.Invoke(userId, identityToken);
                onSuccess?.Invoke();
            },
            error =>
            {
                var authError   = AppleAuth.Extensions.AppleErrorExtensions.GetAuthorizationErrorCode(error);
                string errorMsg = $"ErrorCode: {authError}";
                Debug.LogError("[AppleSignIn] 로그인 실패: " + errorMsg);
                OnLoginFailed?.Invoke(errorMsg);
                onFail?.Invoke();
            }
        );
#else
        Debug.LogWarning("[AppleSignIn] 에디터/Android에서는 Apple 로그인을 지원하지 않습니다.");
        OnLoginFailed?.Invoke("Platform not supported");
        onFail?.Invoke();
#endif
    }

    /// <summary>
    /// 로그아웃 (로컬 데이터 삭제)
    /// </summary>
    public void Logout()
    {
        PlayerPrefs.DeleteKey("AppleUserId");
        PlayerPrefs.SetInt("AutoLogin", 0);
        Debug.Log("[AppleSignIn] 로그아웃 완료");
    }
}
