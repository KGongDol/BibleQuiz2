using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine.Networking;
using SimpleJSON;
using System.Text.RegularExpressions;

#if UNITY_ANDROID
using Google.Play.AppUpdate;
using Google.Play.Common;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

using UnityEngine.AddressableAssets;
using System.Linq;
using System.IO;

public class TitleManager : MonoBehaviour
{
    // 구글 스토어 업데이트 자동감지
#if UNITY_ANDROID
    AppUpdateManager appUpdateManager;
#endif

    public UIButton bellBtn;

    public GameObject warningMsgPrefab;

    public AnimationCurve logoScaleCurve;
    public RectTransform  logoRect;
    public RectTransform  bellRect;
    public RectTransform  bellRoot;
    public CanvasGroup    btnGroup;
    public RectTransform starImg;
    Animator bellAnimator;

    float logoTimer = 0.0f;
    float starTimer = 0.0f;
    float bellTimer = 0.0f;

    Vector2 originScale;
    float speed = 1.5f;
    bool isShake = false;

    public UIButton startBtn;
    public UIButton settingBtn;
    public UIButton logoutBtn;
    public UIButton aboutBtn;

    public Button signGoogleBtn;
    public Button signAppleBtn;

    //[Header("로그인 패널")]
    //public GameObject       loginPanelObj;
    //public TMP_InputField   id_IF;
    //public TMP_InputField   password_IF;
    //public UIButton         loginBtn;
    //public UIButton         registBtn;
    //public UIButton         findBtn;

    //[Header("회원가입 패널")]
    //public GameObject       registPanelObj;
    //public TMP_InputField   registID_IF;
    //public TMP_InputField   registPW_IF;
    //public TMP_InputField   registPWConfirm_IF;
    //public TMP_InputField   registNickName_IF;
    //public UIButton         registSubmitBtn;
    //public UIButton         cancelBtn;
    //public TextMeshProUGUI regexIdText;
    //public TextMeshProUGUI regexPWText;
    //public TextMeshProUGUI regexPWCText;
    //public TextMeshProUGUI regexNickNameText;
    //public TextMeshProUGUI nickNameText;

    //[Header("비밀번호 찾기")]
    //public GameObject findPanelObj;
    //public TMP_InputField findID_IF;
    //public TMP_InputField findNickName_IF;
    //public UIButton findSubmitBtn;
    //public UIButton cancelFindBtn;

    //[Header("새 비밀번호 설정 패널")]
    //public GameObject newPWPanelObj;
    //public TMP_InputField newPW_IF;
    //public TMP_InputField newPWConfirm_IF;
    //public UIButton newPWSetBtn;
    //public UIButton cancelNewPWBtn;
    //public TextMeshProUGUI regexNewPWText;
    //public TextMeshProUGUI regexNewPWCText;

    public GameObject warningPrefab;
    public Transform  canvasTr;
    public CanvasGroup loginMessageCG;
    public RectTransform loadingRect;

    [Header("사용자 약관 패널")]
    public GameObject termPanel;
    public Toggle serviceTermToggle;
    public Toggle privacyTermToggle;
    public UIButton serviceTermBtn;
    public UIButton privacyTermBtn;
    public Button noAgreeBtn;
    public Button agreeBtn;

    [Header("닉네임 등록 패널")]
    public GameObject nickNamePanel;
    public TMP_InputField nickNameIF;
    public TextMeshProUGUI nickNameTxt;
    public TextMeshProUGUI nickNameWarningTxt;
    public Button assignNickNameBtn;

    public GameObject modifyNicknamePopup;

    // 로그인 관련 변수
    internal bool isLogin = false;

    string myStr;

    bool result = false;
    bool isOverlapID = true;
    bool isOverlapNick = true;
    string findID = "";

    string preNickText;
    bool loginMsgFadeIn = true;

    public GameObject[] touchEffectObj;

    bool isRegexNickname = false;

    internal string id;
    internal string email;
    internal AccountType acType;

    [Header("언어 선택 오버레이")]
    public GameObject selectLanguageOverlay;

    [Header("Label")]
    public GameObject dlcPatchPanel;
    public TextMeshProUGUI patchSizeText;
    public UIButton patchOkBtn;
    public UIButton patchCancelBtn;
    // 라벨리스트
    //public AssetLabelReference defaultLabel;
    //public AssetLabelReference resourceLabel;
    //public AssetLabelReference friendLabel;
    //public AssetLabelReference effectObjLabel;
    //public AssetLabelReference effectUILabel;
    //public AssetLabelReference materialLabel;
    //public AssetLabelReference lobbyThemeLabel;
    //public AssetLabelReference themeUILabel;
    //public AssetLabelReference texturesLabel;
    public AssetLabelReference[] labelArray;
    List<string> labelList = new List<string>();

    string mainSceneKey = "03.Game";

    private long patchSize;
    private Dictionary<string, long> patchMap = new Dictionary<string, long>();
    bool checkDLC = false;
    public GameObject dlcDownloadStatePanel;
    public Image downloadGaugeImg;
    public TextMeshProUGUI downloadPercentageText;

    public GameObject accessErrorInfo;

    bool isAddressableServer = true;

    // 씬 전환 후 비동기 콜백이 발화하지 않도록 하는 guard 플래그
    bool _titleSceneAlive = true;
    void OnDestroy() { _titleSceneAlive = false; }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // 리소스 재로딩 코드 튕기지않게
            Resources.UnloadUnusedAssets();
        }
    }

    void Awake()
    {
        //StartCoroutine(GetInternalStorage());
        Application.targetFrameRate = 60;

        originScale = logoRect.localScale;
        logoRect.localScale = Vector2.zero;
        starImg.localScale = Vector2.zero;

        bellRect.localScale = Vector2.zero;
        termPanel.SetActive(false);
        bellAnimator = bellRoot.GetComponent<Animator>();
        btnGroup.alpha = 0;

        #region 어드레서블
        dlcPatchPanel.SetActive(false);
        dlcDownloadStatePanel.SetActive(false);
        #endregion

        if (selectLanguageOverlay != null)
            selectLanguageOverlay.SetActive(PlayerPrefs.GetInt("Language", (int)Language.None) == (int)Language.None);
    }

    private void Start()
    {
        PushAlarmManager.RequestNotificationPermission();

        // 구글 플레이 스토어 업데이트 확인 -> 리소스 업데이트 확인 -> 로그인
#if UNITY_ANDROID && !UNITY_EDITOR
        if(isAddressableServer == false)
        {
            StartCoroutine(CheckForUpdate());       // 구글 플레이 스토어 용
            //InitLoginSystem();                    // 로컬 테스트 용 (로컬)      
        }
        else
        {
            StartCoroutine(CheckForUpdate());        // 구글 플레이 스토어 용
            //InitAddressable();                     // 로컬 테스트 용  (서버)
        }
#else
        if (isAddressableServer == false)
        {
            InitLoginSystem();                    // 에디터 테스트용 (로컬)
        }
        else
        {
            Debug.LogWarning("서버테스트");
            InitAddressable();                    // 에디터 테스트용 (서버)
        }
        //StartCoroutine(CheckUpdateFiles()); // 단순 빌드앤런 테스트용 (구글스토어 자동 업데이트가 오류가 날 수 있기 때문에...) ----> 구글 스토어를 통해 실행하려면 이거 막고 위에 CheckForUpdate() 블록 풀어야함!!!!! *****
#endif

        settingBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("Settings");
            if(popup != null)
            {
                popup.Show();
            }
        });

        bellBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
        });

        startBtn.gameObject.SetActive(false);

#if UNITY_ANDROID
        signGoogleBtn.onClick.AddListener(() =>
        {
            LoginGooglePlayGames();
        });
#elif UNITY_IOS
        if (signAppleBtn != null)
            signAppleBtn.onClick.AddListener(() => { AppleSignInManager.Instance?.Login(); });
#endif

        agreeBtn.onClick.AddListener(() =>
        {
            // 약관 패널 끄기
            termPanel.SetActive(false);

            // 닉네임 정하기 -> DB에 등록하기
            nickNamePanel.SetActive(true);
        });

        assignNickNameBtn.onClick.AddListener(() =>
        {
            Debug.Log("[DEBUG] 버튼 클릭됨. 코루틴 시작 시도!");
            StartCoroutine(IRegistAccountNew(id, acType, nickNameIF.text, email));
        });

        // 약관 비동의 버튼
        noAgreeBtn.onClick.AddListener(() =>
        {
            if(acType == AccountType.Google)
            {
#if UNITY_ANDROID
                GoogleLogout();
#endif
                // 약관 패널 Off
                termPanel.SetActive(false);
            }
        });

        startBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            LoadingSceneManager.LoadScene("03.Game");
            //Addressables.LoadSceneAsync(mainSceneKey, UnityEngine.SceneManagement.LoadSceneMode.Additive);
        });

        settingBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {

        });

        logoutBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            
#if UNITY_ANDROID
            // 구글 로그아웃
            GoogleLogout();
#elif UNITY_IOS
            AppleLogout();
#endif
        });

        aboutBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {

        });

        patchOkBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(PatchFiles());
        });

        patchCancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("01.Logo");
        });

        serviceTermBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("ServiceTermPopup");
            if (popup != null)
            {
                popup.Show();
            }
        });

        privacyTermBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("PrivacyPopup");
            if (popup != null)
            {
                popup.Show();
            }
        });
    }

    void Update()
    {
        // 로그인시에만 로그아웃 버튼 활성화
        if(isLogin)
            logoutBtn.gameObject.SetActive(true);
        else
            logoutBtn.gameObject.SetActive(false);

        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if(Application.platform == RuntimePlatform.Android)
            {
                Application.Quit();

                //AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
                //activity.Call<bool>("moveTaskToBack", true);
            }
            else
            {
                Application.Quit();
            }
        }

        if(Input.GetMouseButtonUp(0))
        {
            for(int i =0; i < touchEffectObj.Length; i++)
            {
                if(touchEffectObj[i].GetComponent<TouchEffect>().isUsable == true)
                {
                    touchEffectObj[i].GetComponent<RectTransform>().position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                    touchEffectObj[i].gameObject.SetActive(true);
                    break;
                }
            }
        }

        if(logoTimer < 1.0f)
        {
            logoTimer += Time.deltaTime * speed;
            logoRect.localScale = new Vector2(originScale.x * logoScaleCurve.Evaluate(logoTimer), originScale.y * logoScaleCurve.Evaluate(logoTimer));
        }

        if(bellTimer < 1.0f && logoTimer >= 1.0f)
        {
            bellTimer += Time.deltaTime * speed * 4;
            bellRect.localScale = new Vector2(2 * logoScaleCurve.Evaluate(bellTimer), 2 * logoScaleCurve.Evaluate(bellTimer));
        }

        if(starTimer < 1.0f && bellTimer >= 1.0f)
        {
            starTimer += Time.deltaTime * speed * 4;
            starImg.localScale = new Vector2(2 * logoScaleCurve.Evaluate(starTimer), 2 * logoScaleCurve.Evaluate(starTimer));
        }

        if (bellTimer >= 1.0f)
        {
            if (isShake == false)
            { 
                bellAnimator.SetTrigger("Shaking");
                isShake = true;
            }

            btnGroup.alpha += Time.deltaTime * 2;
        }

        // 아이디, 비밀번호 칸에 한글 입력 불가능하게 하기.
        //if( registPWConfirm_IF.isFocused || registID_IF.isFocused || registPW_IF.isFocused || newPW_IF.isFocused || newPWConfirm_IF.isFocused || password_IF.isFocused || id_IF.isFocused )
        //    Input.imeCompositionMode = IMECompositionMode.Off;
        //else
        //    Input.imeCompositionMode = IMECompositionMode.On;

        //if(registPanelObj.activeSelf)
        //{
        //    if (result && !isOverlapID && !isOverlapNick)
        //        registSubmitBtn.enabled = true;
        //    else
        //        registSubmitBtn.enabled = false;
        //}

        if (nickNamePanel.activeSelf)
        {
            if (isRegexNickname && nickCheckCo == null && !isOverlapNick)
            {
                assignNickNameBtn.interactable = true;
            }
            else
                assignNickNameBtn.interactable = false;
        }

        if (isLogin)
        {
            if (loginMessageCG.alpha < 1.0f && loginMsgFadeIn == true)
            { 
                loginMessageCG.alpha += Time.deltaTime * 1f;
            }

            if(loginMessageCG.alpha >= 1.0f)
            {
                loginMsgFadeIn = false;
            }

            if(loginMessageCG.alpha > 0.0f && loginMsgFadeIn == false)
            {
                loginMessageCG.alpha -= Time.deltaTime * 0.3f;            
            }
        }

        if(serviceTermToggle.isOn && privacyTermToggle.isOn)
        {
            agreeBtn.interactable = true;
        }
        else
        {
            agreeBtn.interactable = false;
        }
    }

    private void LateUpdate()
    {
        // 닉네임 점검
        if (preNickText != nickNameTxt.text)
        {
            isRegexNickname = CheckNickNameIF();
            preNickText = nickNameTxt.text;
        }
    }


    #region 어드레서블 관련 함수
    void InitAddressable()
    {
        Addressables.InitializeAsync().Completed += op =>
        {
            for(int i =0; i < labelArray.Length; i++)
            {
                int index = i;
                labelList.Add(labelArray[index].labelString);
            }
            //Addressables.UpdateCatalogs();

            //StartCoroutine(ClearCache());
            StartCoroutine(CheckUpdateFiles());

            //Addressables.ClearDependencyCacheAsync(themeUILabel.labelString);
            //Addressables.ClearDependencyCacheAsync(resourceLabel.labelString);
            //Addressables.ClearDependencyCacheAsync(friendLabel.labelString);
            //Addressables.ClearDependencyCacheAsync(lobbyThemeLabel.labelString);
            //Addressables.ClearDependencyCacheAsync(effectObjLabel.labelString);
            //Addressables.ClearDependencyCacheAsync(effectUILabel.labelString);
            //Addressables.ClearDependencyCacheAsync(materialLabel.labelString);
            //Addressables.ClearDependencyCacheAsync(themeUILabel.labelString);

            //resourceLabel.labelString, friendLabel.labelString, lobbyThemeLabel.labelString,
            //                                effectObjLabel.labelString, effectUILabel.labelString, materialLabel.labelString,
            //                                themeUILabel.labelString
        };
    }

    private IEnumerator ClearCache()
    {
        foreach (var tmp in Addressables.ResourceLocators)
        {
            var async = Addressables.ClearDependencyCacheAsync(tmp.Keys, false);
            yield return async;
            Addressables.Release(async);
        }

        Caching.ClearCache();
        StartCoroutine(CheckUpdateFiles());
    }

    // Checks remote catalog hash and downloads updates before asset size check.
    // CheckForCatalogUpdates -> UpdateCatalogs -> CheckUpdateFiles
    IEnumerator RefreshCatalogsThenCheck()
    {
        dlcDownloadStatePanel.SetActive(true);
        downloadPercentageText.text = LocalizationTable.Get("title.download.checking");
        downloadGaugeImg.fillAmount = 0f;

        // 1. 서버 카탈로그 해시 변경 여부 확인
        var checkHandle = Addressables.CheckForCatalogUpdates(false);
        yield return checkHandle;

        if (checkHandle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded
            && checkHandle.Result != null && checkHandle.Result.Count > 0)
        {
            Debug.Log($"[Addressable] 카탈로그 {checkHandle.Result.Count}개 변경 감지 → 업데이트");
            downloadPercentageText.text = LocalizationTable.Get("title.download.updating");

            // 2. 변경된 카탈로그만 내려받아 적용 (에셋 번들 자체는 아직 X)
            var updateHandle = Addressables.UpdateCatalogs(checkHandle.Result, false);
            yield return updateHandle;

            if (updateHandle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                Debug.Log("[Addressable] 카탈로그 업데이트 완료");
            else
                Debug.LogWarning("[Addressable] 카탈로그 업데이트 실패: " + updateHandle.OperationException);

            Addressables.Release(updateHandle);
        }
        else if (checkHandle.Status != UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            // 네트워크 오류 등 → 기존 캐시 그대로 유지
            Debug.LogWarning("[Addressable] 카탈로그 확인 실패 (네트워크 문제 가능성) — 기존 캐시 유지");
        }
        else
        {
            Debug.Log("[Addressable] 카탈로그 최신 상태");
        }

        Addressables.Release(checkHandle);

        // 3. 에셋 다운로드 크기 확인으로 이동
        dlcDownloadStatePanel.SetActive(false);
        StartCoroutine(CheckUpdateFiles());
    }

    IEnumerator CheckUpdateFiles() // 업데이트할 파일이 있는지 확인
    {
        //Debug.Log(Application.persistentDataPath);
        //Debug.Log(Caching.defaultCache.path);
        //Debug.Log("Addressables Cache Path: " + Caching.defaultCache.path);
        //Debug.Log("persistentDataPath: " + Application.persistentDataPath);
        //Debug.Log("temporaryCachePath: " + Application.temporaryCachePath);
        //Debug.Log("Cache Path being used: " + Caching.defaultCache.path);
        Debug.LogWarning("Update Check...");

        //var labels = new List<string>() { resourceLabel.labelString, friendLabel.labelString, lobbyThemeLabel.labelString,
        //                                    effectObjLabel.labelString, effectUILabel.labelString, materialLabel.labelString,
        //                                    themeUILabel.labelString, texturesLabel.labelString};
        var labels = labelList;
        patchSize = default;

        foreach (var label in labels)
        {
            var handle = Addressables.GetDownloadSizeAsync(label);
            

            yield return handle;

            patchSize += handle.Result;
        }

        if (patchSize > decimal.Zero)
        {
            // 추가 패키지 다운로드 패널 띄우기
            dlcPatchPanel.SetActive(true);
            Debug.Log("Download Size: " + patchSize);
            patchSizeText.text = LocalizationTable.Get("title.download.size_fmt", GetFileSize(patchSize));
        }
        else
        {
            // 추가 패키지 없음 -> 로그인으로...
            Debug.Log("Current Cache Path: " + Caching.defaultCache.path);
            InitLoginSystem();
            checkDLC = true;
        }
    }

    // 추가 패키지 크기 단위 정렬
    private string GetFileSize(long byteCnt)
    {
        string size = "0 Bytes";

        if (byteCnt >= 1073741824.0)
        {
            size = string.Format("{0:##.##}", byteCnt / 1073741824.0) + " GB";
        }
        else if (byteCnt >= 1048576.0)
        {
            size = string.Format("{0:##.##}", byteCnt / 1048576.0) + " MB";
        }
        else if (byteCnt >= 1024.0)
        {
            size = string.Format("{0:##.##}", byteCnt / 1024.0) + " KB";
        }
        else if (byteCnt > 0 && byteCnt < 1024.0)
        {
            size = byteCnt.ToString() + " Bytes";
        }
        return size;
    }

    // 패키지 업데이트 (업데이트하기 누르면 이 함수 실행)
    IEnumerator PatchFiles()
    {
        dlcPatchPanel.SetActive(false);
        dlcDownloadStatePanel.SetActive(true);

        //var labels = new List<string>() { resourceLabel.labelString, friendLabel.labelString, lobbyThemeLabel.labelString,
        //                                    effectObjLabel.labelString, effectUILabel.labelString, materialLabel.labelString,
        //                                    themeUILabel.labelString, texturesLabel.labelString };
        var labels = labelList;

        //patchSize = default;

        foreach (var label in labels)
        {
            var handle = Addressables.GetDownloadSizeAsync(label);

            yield return handle;

            if (handle.Result != decimal.Zero)
            {
                StartCoroutine(DownloadLabel(label));
            }
        }

        yield return CheckDownload();
    }

    IEnumerator DownloadLabel(string label)
    {
        patchMap.Add(label, 0);

        var handle = Addressables.DownloadDependenciesAsync(label, false);

        while (!handle.IsDone)
        {
            patchMap[label] = handle.GetDownloadStatus().DownloadedBytes;
            yield return new WaitForEndOfFrame();
        }

        patchMap[label] = handle.GetDownloadStatus().TotalBytes;
        Addressables.Release(handle);
    }

    IEnumerator CheckDownload()
    {
        Debug.LogWarning("패치중...");

        while (true)
        {
            long downloaded = patchMap.Sum(tmp => tmp.Value);

            // 다운로드 게이지와 퍼센트 텍스트
            float ratio = patchSize > 0 ? (float)downloaded / patchSize : 1f;
            downloadGaugeImg.fillAmount = ratio;
            downloadPercentageText.text = (int)(ratio * 100f) + " %";

            if (downloaded >= patchSize)
            {
                // 패치 완료 -> 로그인으로...
                dlcDownloadStatePanel.SetActive(false);
                checkDLC = true;
                InitLoginSystem();
                break;
            }

            yield return new WaitForEndOfFrame();
        }
    }
#endregion

#region 업데이트 확인
#if UNITY_ANDROID
    IEnumerator CheckForUpdate()
    {
        appUpdateManager = new AppUpdateManager();

        PlayAsyncOperation<AppUpdateInfo, AppUpdateErrorCode> appUpdateInfoOperation = appUpdateManager.GetAppUpdateInfo();

        // Wait until the asynchronous operation completes.
        yield return appUpdateInfoOperation;

        if(appUpdateInfoOperation.IsSuccessful)
        {
            var appUpdateInfoResult = appUpdateInfoOperation.GetResult();
            // Check AppUpdateInfo's UpdateAvailability, UpdatePriority,
            // IsUpdateTypeAllowed(), etc. and decide whether to ask the user
            // to start an in-app update.

            // 업데이트 가능 상태라면
            if(appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateAvailable )
            {
                var appUpdateOptions = AppUpdateOptions.ImmediateAppUpdateOptions();

                var startUpdateRequest = appUpdateManager.StartUpdate(appUpdateInfoResult, appUpdateOptions);

                while (startUpdateRequest.IsDone)
                {
                    if(startUpdateRequest.Status == AppUpdateStatus.Downloading) 
                    {
                        Debug.Log("업데이트 다운로드 진행중");
                    }
                    else if(startUpdateRequest.Status == AppUpdateStatus.Downloaded)
                    {
                        Debug.Log("다운로드 완료");
                    }

                    yield return null; 
                }

                var result = appUpdateManager.CompleteUpdate();
                // 완료 되었는지 마지막 확인
                while(!result.IsDone)
                {
                    yield return new WaitForEndOfFrame();
                }

                yield return (int)startUpdateRequest.Status;

            }
            else if(appUpdateInfoResult.UpdateAvailability == UpdateAvailability.UpdateNotAvailable)
            {
                // 모든 과정 완료 -> 추가 리소스 체크
                //StartCoroutine(CheckUpdateFiles());
                
                if(isAddressableServer == false)
                {
                    InitLoginSystem();
                }
                else
                {
                    InitAddressable();
                }

                yield return (int)UpdateAvailability.UpdateNotAvailable;
            }
            else
            {
                Debug.Log("업데이트 가능 여부를 알 수 없음.");
                yield return (int)UpdateAvailability.Unknown;
            }
        }
        else
        {
            // Log appUpdateInfoOperation. Error.
            Debug.Log("업데이트 오류");
        }

    }
#endif // UNITY_ANDROID
#endregion

    // 모든 플랫폼 로그인 세팅
    void InitLoginSystem()
    {
        Debug.LogWarning("로그인 설정중...");
#if UNITY_IOS
        InitializeAppleLogin();
#else
        InitializePlayGamesLogin();
#endif
    }

#if UNITY_ANDROID
#region Google 로그인
    void InitializePlayGamesLogin()
    {

        var config = new PlayGamesClientConfiguration.Builder()
            .RequestIdToken()
        //.EnableSavedGames() // 게임 진행 상황을 저장할 수 있게 함
        //.WithInvitationDelegate(< callback method >) // 게임이 꺼져 있을 때, 게임 초대 수신을 위한 콜백
        //.WithMatchDelegate(< callback method >) // 게임이 꺼져 있을 때, 턴 기반 매치 알림을 수신을 위한 콜백
        .RequestEmail() // 플레이어의 이메일 주소를 사용할 수 있도록 요청 + 동의를 요청하는 메시지를 띄움
            .RequestServerAuthCode( false ) // 연결된 백엔드 서버 애플리케이션에 전달되고 OAuth 토큰으로 교환될 수 있도록 서버 인증 코드를 생성하도록 요청
            .RequestIdToken() // ID 토큰 생성을 요청(Firebase에서 플레이어를 식별하는 데 사용)
            .Build();
        PlayGamesPlatform.InitializeInstance(config);
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();

        if (PlayerPrefs.HasKey("AutoLogin"))
        {
            if (PlayerPrefs.GetInt("AutoLogin") == 1) // 구글로 자동로그인이 되어 있다면...
            {
                // 이전 로그인 기록이 프리팹에 있다면 -> 자동로그인
                Debug.Log("signGoogleBtn false");
                signGoogleBtn.gameObject.SetActive(false);
                LoginGooglePlayGames();
            }
            else
            {
                // 로그아웃된 상태라면 구글 로그인 버튼 활성화
                Debug.Log("signGoogleBtn true");
                signGoogleBtn.gameObject.SetActive(true);
            }
        }
        else
        {
            // 이전 로그인 기록이 없다면 구글 로그인 버튼 활성화
            Debug.Log("signGoogleBtn true");
            signGoogleBtn.gameObject.SetActive(true);
        }
    }

    public void LoginGooglePlayGames()
    {
        // SignInInteractivity.CanPromptAlways  // 로그인시 항상 프롬프트를 보여준다. ( 로그아웃 했을 경우 다른 계정으로 전환이 가능하다. )
        // SignInInteractivity.CanPromptOnce    // 로그인시 필요한 경우만 프롬프트를 한 번 보여준다. ( 로그아웃 했을 경우 다른 계정으로 전환이 불가하다. )
        PlayGamesPlatform.Instance.Authenticate(SignInInteractivity.CanPromptAlways, (result) => {
            if (result == SignInStatus.Success)
            {
                // 로그인 성공
                //string name = PlayGamesPlatform.Instance.GetUserDisplayName();
                //string imgUrl = PlayGamesPlatform.Instance.GetUserImageUrl();
                //string token = ((PlayGamesLocalUser)Social.localUser).GetIdToken();
                id    = PlayGamesPlatform.Instance.GetUserId();
                email = PlayGamesPlatform.Instance.GetUserEmail();
                
                //Debug.LogWarning("id : " + PlayGamesPlatform.Instance.GetUserId());
                //Debug.LogWarning("Email : " + PlayGamesPlatform.Instance.GetUserEmail());
                //Debug.LogWarning("Email : " + ((PlayGamesLocalUser)PlayGamesPlatform.Instance.localUser).Email);
                
                acType = AccountType.Google;
                GlobalValue.userData.id = id;
                GlobalValue.userData.acType = acType;
                string token = ((PlayGamesLocalUser)PlayGamesPlatform.Instance.localUser).GetIdToken();
                PlayerPrefs.SetInt("AutoLogin", 1);
                //Debug.Log("----------!! Token : " + token);
                isLogin = true;
                // 토큰검사
                StartCoroutine(IGoogleAuthTest(token));
            }
            else
            {
                Debug.Log("Fail: " + result);
            }
        });
    }

    IEnumerator IGoogleAuthTest(string token)
    {
        WWWForm form = new WWWForm();

        form.AddField("id_token", token);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GoogleAuthTestUrl, form);
        Debug.Log("토큰 검사");
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            Debug.LogWarning("토큰 검사...");

            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Token is Valid"))
            {
                // 토큰이 유효함.

                // 데이터 조회후 등록되지 않은 유저라면?
                // -> 이용약관 띄우기
                // -> 동의받은 후 닉네임 설정
                // -> DB에 유저정보 등록
                Debug.Log("토큰 유효 -> 계정체크하기");
                StartCoroutine(IAccountCheck(id, AccountType.Google));
            }
            else if(sz.Contains("Token is Invalid"))
            {
                // 토큰이 유효하지 않음. -> 로그아웃.
                Debug.Log("토큰 유효 안함");
                AccessErrorMsg aem = Instantiate(accessErrorInfo, canvasTr).GetComponent<AccessErrorMsg>();
                aem.message = "토근이 유효하지 않습니다. 다시 시도해주시기 바랍니다.";
            }
            else
            {
                // 서버 접속 장애
                Instantiate(accessErrorInfo, canvasTr);
            }
        }
        else
            Instantiate(accessErrorInfo, canvasTr);
    }

    public void PrintTokens()
    {
        if (PlayGamesPlatform.Instance.localUser.authenticated)
        {
            //유저 토큰 받기 첫번째 방법
            //string _IDtoken = PlayGamesPlatform.Instance.GetIdToken();
            //두번째 방법
            string _IDtoken = ((PlayGamesLocalUser)Social.localUser).GetIdToken();

            //인증코드 받기
            string _authCode = PlayGamesPlatform.Instance.GetServerAuthCode();
            
            Debug.Log("authcode : " + _authCode + " / " + "idtoken : " + _IDtoken);
        }
        else
        {
            Debug.Log("접속되어있지 않습니다. PlayGamesPlatform.Instance.localUser.authenticated :  fail");
        }
    }

    internal void GoogleLogout()
    {
        // 자동 로그인 해제
        PlayerPrefs.SetInt("AutoLogin", 0);

        // 로그아웃
        ((PlayGamesPlatform)Social.Active).SignOut();
        PlayGamesPlatform.Instance.SignOut();
        // id 변수 비우기
        id = string.Empty;
        isLogin = false;
        acType = AccountType.None;
        signGoogleBtn.gameObject.SetActive(true);
        startBtn.gameObject.SetActive(false);
        termPanel.SetActive(false);
        nickNamePanel.SetActive(false);
    }
#endregion
#endif // UNITY_ANDROID

#if UNITY_IOS
#region Apple 로그인
    void InitializeAppleLogin()
    {
        if (AppleSignInManager.Instance == null)
        {
            Debug.LogError("[Apple] AppleSignInManager가 씬에 없습니다.");
            if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
            if (signGoogleBtn != null) signGoogleBtn.gameObject.SetActive(false);
            return;
        }

        AppleSignInManager.Instance.Initialize();

        AppleSignInManager.Instance.OnLoginSuccess = (userId, identityToken) =>
        {
            StartCoroutine(IAppleAuthTest(identityToken));
        };
        AppleSignInManager.Instance.OnLoginFailed = (err) =>
        {
            Debug.LogError("[Apple] 로그인 실패: " + err);
        };

        string savedId = PlayerPrefs.GetString("AppleUserId", "");
        if (!string.IsNullOrEmpty(savedId) && PlayerPrefs.GetInt("AutoLogin", 0) == 1)
        {
            AppleSignInManager.Instance.TryQuickLogin(
                savedId,
                onSuccess: () =>
                {
                    // 비동기 콜백이 씬 전환 후 발화할 수 있으므로 guard 확인
                    if (!_titleSceneAlive) return;

                    Debug.Log("[Apple] 자동로그인: 저장된 ID로 계정 체크");
                    id     = savedId;
                    acType = AccountType.Apple;
                    GlobalValue.userData.id     = id;
                    GlobalValue.userData.acType = acType;
                    if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(false);
                    StartCoroutine(IAccountCheck(id, AccountType.Apple));
                },
                onFail: () =>
                {
                    if (!_titleSceneAlive) return;
                    if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
                }
            );
        }
        else
        {
            if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
            if (signGoogleBtn != null) signGoogleBtn.gameObject.SetActive(false);
        }
    }

    IEnumerator IAppleAuthTest(string identityToken)
    {
        WWWForm form = new WWWForm();
        form.AddField("identity_token", identityToken);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.AppleAuthTestUrl, form);
        Debug.Log("[Apple] 토큰 검사 중...");
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);
            Debug.Log("[Apple] 서버 응답: " + sz);

            if (sz.Contains("Token is Valid"))
            {
                var N = SimpleJSON.JSON.Parse(sz);
                id     = N["apple_user_id"];
                email  = N["email"];
                acType = AccountType.Apple;
                GlobalValue.userData.acType = acType;
                StartCoroutine(IAccountCheck(id, AccountType.Apple));
            }
            else
            {
                Debug.LogError("[Apple] 토큰 검증 실패: " + sz);
                if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
            }
        }
        else
        {
            Debug.LogError("[Apple] 네트워크 오류: " + www.error);
            if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
        }
    }

    internal void AppleLogout()
    {
        AppleSignInManager.Instance?.Logout();
        id = string.Empty;
        isLogin = false;
        acType = AccountType.None;
        if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(true);
        startBtn.gameObject.SetActive(false);
        termPanel.SetActive(false);
        nickNamePanel.SetActive(false);
    }
#endregion
#endif // UNITY_IOS

    IEnumerator IAccountCheck(string id, AccountType acType) // 기존에 등록된 계정인지 확인
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_Id", id);
        form.AddField("Input_AcType", (int)acType);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.AccountCheckUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Exist Account"))
            {
                Debug.LogWarning("기존에 등록된 계정인지 체크중...");

#if UNITY_IOS
                if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(false);
                PlayerPrefs.SetInt("AutoLogin", 1);
#else
                signGoogleBtn.gameObject.SetActive(false);
#endif

                // 닉네임 가져오기
                var N                           = JSON.Parse(sz);
                GlobalValue.userData.id         = id;
                GlobalValue.userData.acType     = acType;
                GlobalValue.userData.nickName   = N["data"]["nickname"];
                GlobalValue.userData.no         = N["data"]["no"];
                string getNick = N["data"]["nickname"];
                // 닉네임 설정이 안되어 있을경우
                if (string.IsNullOrWhiteSpace(N["data"]["nickname"]) || getNick.Contains("임시닉네임_"))
                {
                    Debug.LogWarning("nickname panel open");
                    ModifyNickname modify = Instantiate(modifyNicknamePopup, canvasTr).GetComponentInChildren<ModifyNickname>();
                    modify.userId = N["data"]["id"];
                    modify.userNo = N["data"]["no"];
                    startBtn.gameObject.SetActive(false);
                }
                else
                {
                    Debug.LogWarning("로그인 완료 → 게임씬 진입");
                    LoadingSceneManager.LoadScene("03.Game");
                }
            }
            else if(sz.Contains("UnRegistered"))
            {
                // 등록되지 않은 유저 -> 이용약관 동의 절차
                termPanel.SetActive(true);

#if UNITY_IOS
                if (signAppleBtn != null) signAppleBtn.gameObject.SetActive(false);
#else
                signGoogleBtn.gameObject.SetActive(false);
#endif
            }
            else if(sz.Contains("Delete Requested"))
            {
                // 계정삭제가 요청된 계정
                UIPopup popup = UIPopup.GetPopup("RestoreAccount");

                if(popup != null)
                {
                    popup.Show();

                    var N = JSON.Parse(sz);

                    RestoreAccount restoreAccount = popup.GetComponent<RestoreAccount>();
                    restoreAccount.userNo = N["data"]["no"];
                    restoreAccount.id = N["data"]["id"];
                    restoreAccount.nickname = N["data"]["nickname"];
                }
            }
            else
            {
                Debug.LogError("[AccountCheck] 예상 외 응답 (code=" + www.responseCode + "): " + sz);
                AccessErrorMsg aem = Instantiate(accessErrorInfo, canvasTr).GetComponent<AccessErrorMsg>();
                aem.message = "서버 오류가 발생했습니다.\n(" + www.responseCode + ")\n" + sz.Substring(0, Mathf.Min(sz.Length, 100));
            }
        }
        else
        {
            Debug.LogError("[AccountCheck] 네트워크 오류: " + www.error + " (code=" + www.responseCode + ")");
            AccessErrorMsg aem = Instantiate(accessErrorInfo, canvasTr).GetComponent<AccessErrorMsg>();
            aem.message = "서버 오류 " + www.responseCode + "\n" + www.error;
        }
    }

#region 로그인
    //IEnumerator ILoginSubmit()
    //{
    //    WWWForm form = new WWWForm();
    //    form.AddField("Input_Id", id_IF.text);
    //    form.AddField("Input_PW", password_IF.text);
    //    UnityWebRequest www = UnityWebRequest.Post(GlobalValue.loginSubmitUrl, form);
    //    yield return www.SendWebRequest();

    //    if(www.error == null)
    //    {
    //        System.Text.Encoding enc = System.Text.Encoding.UTF8;

    //        string sz = enc.GetString(www.downloadHandler.data);

    //        if(sz.Contains("GetUserInfoSuccess"))
    //        {
    //            // 로그인에 성공했다면...
    //            loginPanelObj.SetActive(false);

    //            PlayerPrefs.SetInt("AutoLogin", 1);
    //            //PlayerPrefs.SetString("AutoLogin_ID", id_IF.text);
    //            //PlayerPrefs.SetString("AutoLogin_PW", password_IF.text);

    //            // string -> JSON 형식으로 변환
    //            var N = JSON.Parse(sz);

    //            GlobalValue.userData.no         = N["user"]["no"].AsInt;
    //            GlobalValue.userData.id         = N["user"]["id"];
    //            GlobalValue.userData.nickName   = N["user"]["nickname"];
    //            GlobalValue.userData.level      = N["user"]["level"].AsInt;
    //            GlobalValue.userData.exp        = N["user"]["exp"].AsInt;
    //            GlobalValue.userData.talent     = N["user"]["talent"].AsInt;
    //            GlobalValue.userData.heart      = N["user"]["heart"].AsInt;
    //            GlobalValue.userData.CBL        = N["user"]["CBL"].AsInt;
    //            GlobalValue.userData.skinColor  = N["user"]["skinColor"].AsInt;
    //            GlobalValue.userData.eyeColor   = N["user"]["eyeColor"].AsInt;
    //            GlobalValue.userData.lipColor   = N["user"]["lipColor"].AsInt;
    //            GlobalValue.userData.deskCount  = N["user"]["deskCount"].AsInt;
    //            // 오늘   획득 점수
    //            GlobalValue.userData.dailyScore = N["user"]["dailyScore"].AsInt;

    //            // 이번주 획득 점수
    //            GlobalValue.userData.weeklyScore = N["user"]["weeklyScore"].AsInt;

    //            // 전체   획득 점수
    //            GlobalValue.userData.totalScore = N["user"]["totalScore"].AsInt;

    //            // 오늘 푼 문제수
    //            GlobalValue.userData.dailyQuizNum = N["user"]["dailyQuizNum"].AsInt;

    //            // 오늘 얻은 달란트
    //            GlobalValue.userData.dailyGetTalent = N["user"]["dailyGetTalent"].AsInt;
                
    //            // 오늘 얻은 하트
    //            GlobalValue.userData.dailyGetHeart = N["user"]["dailyGetHeart"].AsInt;

    //            startBtn.gameObject.SetActive(true);
    //            yield break;
    //        }
    //        else if(sz.Contains("ID does not exist"))
    //        {
    //            // 없는 아이디일 경우
    //            WarningMassege wm = Instantiate(warningPrefab, canvasTr).GetComponent<WarningMassege>();
    //            wm.message = "존재하지 않는 아이디 입니다.";
    //        }
    //        else if(sz.Contains("Password does not match"))
    //        {
    //            // 비밀번호가 일치하지 않는 경우
    //            WarningMassege wm = Instantiate(warningPrefab, canvasTr).GetComponent<WarningMassege>();
    //            wm.message = "비밀번호가 일치하지 않습니다.";
    //        }
    //        else
    //        {
    //            // 로그인에 실패했다면... (다시 시도해주세요.)
    //            WarningMassege wm = Instantiate(warningPrefab, canvasTr).GetComponent<WarningMassege>();
    //            wm.message = "일시적인 오류로 로그인에 실패했습니다.\n다시 시도해주세요.";
    //        }
    //    }
    //}
#endregion

#region 회원가입

    // 인풋필드에 문자를 입력할 때마다 호출!
    // 1. 아이디 사용가능한지 색깔로 알려줌. (중복, 정규식)
    // 2. 비밀번호 사용가능한지 색깔로 알려줌. (정규식)
    // 3. 닉네임 사용가능한지 색깔로 알려줌. (중복)
    // 4. 비밀번호 확인 일치하는지 색깔로 알려줌.
    // 5. 이 함수가 false 라면 등록 버튼 사용 불가!
    Coroutine nickCheckCo;
    bool CheckNickNameIF()
    {
        Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
        Color enableColor = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);
        // 닉네임 정규식
        Regex regexNick = new Regex(@"^[가-힣a-zA-Z][가-힣a-zA-Z0-9]{1,11}$"); // 2글자이상 12글자이하

        nickNameIF.text = nickNameIF.text.Trim();

        //if (nickNameIF.text.Contains("ㆍ") || nickNameIF.text.Contains("ᆞ") || nickNameIF.text.Contains("ᆢ"))
        //    Debug.LogWarning("heyheyheyhey");
        //else
        //    Debug.LogWarning(nickNameIF.text);

        myStr = Regex.Replace(nickNameTxt.text, @"[^가-힣ㆍᆞᆢa-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);
        myStr = myStr.Replace("<u>", string.Empty);
        myStr = myStr.Replace("</u>", string.Empty);
        nickNameIF.text = Regex.Replace(nickNameIF.text, @"[^가-힣ㆍᆞᆢa-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);

        //Debug.Log(myStr);
        //Debug.Log(System.Text.Encoding.Default.GetByteCount(myStr));

        if (nickNameIF.isFocused)
        {
            if (System.Text.Encoding.Default.GetByteCount(myStr) < 4)
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.too_short");
                nickNameIF.image.color = disableColor;
                return false;
            }
            else if (System.Text.Encoding.Default.GetByteCount(myStr) > 24)
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.too_long");
                nickNameIF.image.color = disableColor;
                return false;
            }
            else if (regexNick.IsMatch(myStr))
            {
                // 정규식 닉네임 매치되는 경우
                Debug.LogWarning("우와아아아아");
                // 중복검사
                if (nickNameIF.isFocused)
                {
                    // 아래 코드는 웹 코루틴에서 동작
                    if (nickCheckCo != null)
                        StopCoroutine(nickCheckCo);

                    nickCheckCo = StartCoroutine(ICheckOverlapNick(myStr));
                }
            }
            else
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.invalid");
                nickNameIF.image.color = disableColor;
                return false;
            }
        }

        return true;
    }

    IEnumerator IRegistAccountNew(string id, AccountType acType, string nickName, string email)
    {
        Debug.Log("[DEBUG] IRegistAccountNew 시작됨!"); // <--- 이거 추가!
        if (string.IsNullOrWhiteSpace(nickName))
        {
            Instantiate(warningMsgPrefab, canvasTr).GetComponent<WarningMessageFade>().warningMsg.text = LocalizationTable.Get("nickname.inappropriate");
            yield break;
        }

        WWWForm form = new WWWForm();

        form.AddField("Input_Id", id);
        form.AddField("Input_AcType", (int)acType);
        form.AddField("Input_NickName", nickName);

        string finalEmail = string.IsNullOrEmpty(email) ? "no_email@apple.com" : email;
        form.AddField("Input_Email", finalEmail);
        Debug.Log("[DEBUG] 서버로 전송할 이메일: " + finalEmail);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.registAccountNewUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Regist Account Successfully"))
            {
                Debug.Log("[DEBUG] 계정등록 성공!");
                var N = JSON.Parse(sz);

                // 유저 등록 성공
                nickNamePanel.SetActive(false);

                GlobalValue.userData.nickName = nickName;
                GlobalValue.userData.id = id;
                GlobalValue.userData.no = N["data"].AsInt;
                LoadingSceneManager.LoadScene("03.Game");
            }
            else if(sz.Contains("Override"))
            {
                Debug.Log("[DEBUG] 닉네임 중복 ㅠ");

                // 닉네임 중복
                WarningMessageFade wmsg = Instantiate(warningMsgPrefab, GameObject.Find("Canvas").transform).GetComponent<WarningMessageFade>();
                wmsg.warningMsg.text = LocalizationTable.Get("nickname.duplicate");
            }
            else if(sz.Contains("Nick is empty"))
            {
                Debug.Log("[DEBUG] 닉네임 비어있어요!");

                WarningMessageFade wmsg = Instantiate(warningMsgPrefab, GameObject.Find("Canvas").transform).GetComponent<WarningMessageFade>();
                wmsg.warningMsg.text = LocalizationTable.Get("error.nickname_register");
            }
            else
            {
                Debug.Log("[DEBUG] 오류: " + sz.ToString());

                // 유저 등록 실패
                WarningMessageFade wmsg = Instantiate(warningMsgPrefab, GameObject.Find("Canvas").transform).GetComponent<WarningMessageFade>();
                wmsg.warningMsg.text = LocalizationTable.Get("error.account");
            }
        }
        else
        {
            Debug.Log("[Debug] " + www.error.ToString() );
        }
    }

    //IEnumerator IRegistAccount()
    //{
    //    WWWForm form = new WWWForm();
    //    form.AddField("Input_RegID", registID_IF.text.Trim());
    //    form.AddField("Input_RegPW", registPW_IF.text.Trim());
    //    form.AddField("Input_RegNick", registNickName_IF.text.Trim());
    //    UnityWebRequest www = UnityWebRequest.Post(GlobalValue.registAccountUrl, form);
    //    yield return www.SendWebRequest();

    //    if(www.error == null)
    //    {
    //        System.Text.Encoding enc = System.Text.Encoding.UTF8;
    //        string sz = enc.GetString(www.downloadHandler.data);

    //        if (sz.Contains("Regist Account Successfully"))
    //        {
    //            // 정상적으로 계정을 등록했다면...
    //            WarningMassege wm = Instantiate(warningPrefab, canvasTr).GetComponent<WarningMassege>();
    //            wm.message = "성공적으로 계정을 등록했습니다.";
    //            registID_IF.text = "";
    //            registPW_IF.text = "";
    //            registPWConfirm_IF.text = "";
    //            registNickName_IF.text = "";
    //            registPanelObj.SetActive(false);
    //            loginPanelObj.SetActive(true);
    //        }
    //        else
    //        {
    //            // 계정 등록에 실패했습니다. 다시 시도해주세요.
    //            WarningMassege wm = Instantiate(warningPrefab, canvasTr).GetComponent<WarningMassege>();
    //            wm.message = "계정 등록에 실패했습니다. 다시 시도해주세요.";
    //        }
    //    }
    //}

    //IEnumerator ICheckOverlapID()
    //{
    //    Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
    //    Color enableColor  = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);

    //    WWWForm form = new WWWForm();
    //    form.AddField("Input_Id", registID_IF.text);
    //    UnityWebRequest www = UnityWebRequest.Post(GlobalValue.checkOverlapIDUrl, form);
        
    //    yield return www.SendWebRequest();

    //    if(www.error == null)
    //    {
    //        System.Text.Encoding enc = System.Text.Encoding.UTF8;
    //        string sz = enc.GetString(www.downloadHandler.data);

    //        if(sz.Contains("ID is already exist"))
    //        {
    //            // 중복되는 아이디일 경우
    //            regexIdText.text = "이미 존재하는 아이디 입니다.";
    //            registID_IF.image.color = disableColor;
    //            isOverlapID = true;
    //            yield break;
    //        }
    //        else if(sz.Contains("It is usable ID"))
    //        {
    //            // 사용가능한 아이디일 경우
    //            regexIdText.text = "사용 가능한 아이디 입니다.";
    //            registID_IF.image.color = enableColor;
    //            isOverlapID = false;
    //            yield break;
    //        }
    //        else
    //        {
    //            yield break;
    //        }
    //    }
    //}

    IEnumerator ICheckOverlapNick(string nick)
    {
        Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
        Color enableColor = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);
        WWWForm form = new WWWForm();
        form.AddField("Input_Nick", nick.Trim());
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.checkOverlapNickUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("NickName already exist"))
            {
                // 중복되는 닉네임일 경우
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.duplicate");
                nickNameIF.image.color = disableColor;
                isOverlapNick = true;
                nickCheckCo = null;
                yield break;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // 사용가능한 닉네임일 경우
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.available");
                nickNameIF.image.color = enableColor;
                isOverlapNick = false;
                nickCheckCo = null;
                yield break;
            }
            else
            {
                nickCheckCo = null;
                yield break;
            }
        }
        nickCheckCo = null;
        yield break;
    }
#endregion
}
