using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Audio;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
#if UNITY_ANDROID
using GooglePlayGames;
#endif
using SimpleJSON;

public class Settings : MonoBehaviour
{
    [Header("카테고리 버튼")]
    public UIButton gameSettingBtn;
    public UIButton accountSettingBtn;
    public Sprite selectedSpr;
    public Sprite unselectedSpr;
    public GameObject gameSettingObj;
    public GameObject accountSettingObj;

    [Header("게임 설정 부분")]
    public UIButton muteToggle;
    public GameObject muteCheckMark;

    [Header("언어 설정")]
    public GameObject languageGroup;
    public UIButton langKoreanBtn;
    public UIButton langEnglishBtn;
    public UIButton langChineseBtn;
    public UIButton langJapaneseBtn;

    public RectTransform contentRect;

    public AudioMixer bcMixer; // Bible Challange Mixer;
    public AudioMixer doozyMixer;

    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    public Slider fontSizeSlider;
    public TextMeshProUGUI sampleFont;

    public UIButton quizStopBtn;
    public UIButton appQuitBtn;

    public UIButton closeBtn;
    public UIButton vibrationBtn;
    public RectTransform vibrationHandle;
    public GameObject vibrationFilled;

    public GameObject fontSizeGroup;

    [Header("계정 설정 부분")]
    public TextMeshProUGUI userCodeText;
    public UIButton userCodeCopyBtn;
    public UIButton logoutBtn;
    public UIButton deleteAccountBtn;

#if !UNITY_IOS
    public TMP_InputField couponIF;
    public UIButton couponSubmitBtn;
#endif

    public UIButton helpBtn;        // 도움말
    public UIButton inquiryBtn;     // 문의사항
    public UIButton privacyBtn;     // 개인정보처리방침
    public UIButton serviceTermBtn; // 서비스이용약관

    public GameObject msgPanel;

    GlobalValue globalValue;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(contentRect, 0.8f);

        globalValue = FindObjectOfType<GlobalValue>();
    }

    private void Start()
    {
        // 초기화
        gameSettingObj.SetActive(true);
        accountSettingObj.SetActive(false);
        gameSettingBtn.GetComponent<Image>().sprite = selectedSpr;
        accountSettingBtn.GetComponent<Image>().sprite = unselectedSpr;
        gameSettingBtn.TextMeshProLabel.color = Color.white;
        accountSettingBtn.TextMeshProLabel.color = new Color(45/255.0f, 45/255.0f, 48/255.0f);

        userCodeText.text = "유저코드: " + GlobalValue.userData.id;

        helpBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("HelpPopup");

            if(popup != null)
                popup.Show();
        });

        gameSettingBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            gameSettingObj.SetActive(true);
            accountSettingObj.SetActive(false);

            gameSettingBtn.GetComponent<Image>().sprite = selectedSpr;
            accountSettingBtn.GetComponent<Image>().sprite = unselectedSpr;

            gameSettingBtn.TextMeshProLabel.color = Color.white;
            accountSettingBtn.TextMeshProLabel.color = new Color(45/255.0f, 45/255.0f, 48/255.0f);
        });

        accountSettingBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            gameSettingObj.SetActive(false);
            accountSettingObj.SetActive(true);

            gameSettingBtn.GetComponent<Image>().sprite = unselectedSpr;
            accountSettingBtn.GetComponent<Image>().sprite = selectedSpr;

            gameSettingBtn.TextMeshProLabel.color = new Color(45/255.0f,45/255.0f,48/255.0f);
            accountSettingBtn.TextMeshProLabel.color = Color.white;
        });

        userCodeCopyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GUIUtility.systemCopyBuffer = GlobalValue.userData.id;
        });

        HeartGenerator heartGenerator = FindObjectOfType<HeartGenerator>();
        bool isInQuiz = false;
        if (heartGenerator != null)
        {
            string nodeName = heartGenerator.graphCtrl.GraphModel.ActiveNode.Name;
            isInQuiz = nodeName == "Quiz";

            quizStopBtn.gameObject.SetActive(isInQuiz);
        }
        else
            quizStopBtn.gameObject.SetActive(false);

        if (languageGroup != null)
            languageGroup.SetActive(!isInQuiz);

        quizStopBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("QuizStop");

            if(popup != null)
            {
                GetComponent<UIPopup>().Hide();
                popup.Show();
            }
        });

        appQuitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("AppQuit");
            if(popup != null)
            {
                GetComponent<UIPopup>().Hide();
                popup.Show();
            }
        });

        closeBtn.OnClick.OnTrigger.Event.AddListener(() => 
        {
            GetComponent<UIPopup>().Hide();
        });

        InitGUI();

        if (GlobalValue.userData != null)
        {
            if (GlobalValue.userData.no > 1)
            {
                logoutBtn.gameObject.SetActive(true);
                deleteAccountBtn.gameObject.SetActive(true);
            }
            else
            {
                logoutBtn.gameObject.SetActive(false);
                deleteAccountBtn.gameObject.SetActive(false);
            }
        }
        else
        {
            logoutBtn.gameObject.SetActive(false);
            deleteAccountBtn.gameObject.SetActive(false);
        }


        logoutBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GoogleAdmob.Instance.DestroyBannerAd();

            // 로그아웃
#if UNITY_ANDROID
            ((PlayGamesPlatform)Social.Active).SignOut();
            PlayGamesPlatform.Instance.SignOut();
#elif UNITY_IOS
            AppleSignInManager.Instance?.Logout();
#endif

            // id 변수 비우기
            TitleManager titleManager = FindObjectOfType<TitleManager>();
            if (titleManager != null)
            {
                titleManager.id = string.Empty;
                titleManager.isLogin = false;
                titleManager.acType = AccountType.None;
#if UNITY_IOS
                titleManager.signAppleBtn?.gameObject.SetActive(true);
#else
                titleManager.signGoogleBtn?.gameObject.SetActive(true);
#endif
            }
            else
                UnityEngine.SceneManagement.SceneManager.LoadScene("02.Title");

            PlayerPrefs.DeleteKey("AutoLogin_ID");
            PlayerPrefs.DeleteKey("AutoLogin_PW");
            PlayerPrefs.DeleteKey("AutoLogin");


            UIPopup popup = GetComponent<UIPopup>();
            popup.Hide();

            Destroy(GameObject.Find("MasterCanvas"));
        });

        muteToggle.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (!GlobalValue.g_MuteAudio)
            {
                // 음소거
                GlobalValue.g_MuteAudio = true;
                muteCheckMark.SetActive(true);
            }
            else
            {
                // 음소거 해제
                GlobalValue.g_MuteAudio = false;
                muteCheckMark.SetActive(false);
            }

            SetVolume();

            PlayerPrefs.SetInt("MuteAudio", System.Convert.ToInt16(GlobalValue.g_MuteAudio));
        });

        masterSlider.onValueChanged.AddListener(delegate {

            GlobalValue.g_MasterVolume = masterSlider.value;

            if (GlobalValue.g_MasterVolume <= -40.0f)
                GlobalValue.g_MasterVolume = -80.0f;

            SetVolume();

            PlayerPrefs.SetFloat("MasterVolume", GlobalValue.g_MasterVolume);
        });

        bgmSlider.onValueChanged.AddListener(delegate {

            GlobalValue.g_BgmVolume = bgmSlider.value;

            if (GlobalValue.g_BgmVolume <= -40.0f)
                GlobalValue.g_BgmVolume = -80.0f;

            SetVolume();

            // BGM의 BGM 줄이기
            PlayerPrefs.SetFloat("BgmVolume", GlobalValue.g_BgmVolume);
        });

        sfxSlider.onValueChanged.AddListener(delegate
        {
            GlobalValue.g_SfxVolume = sfxSlider.value;

            if (GlobalValue.g_SfxVolume <= -40.0f)
                GlobalValue.g_SfxVolume = -80.0f;

            SetVolume();
            PlayerPrefs.SetFloat("SfxVolume", GlobalValue.g_SfxVolume);
        });

        fontSizeSlider.value = GlobalValue.g_FontSize;
        sampleFont.fontSize = GlobalValue.g_FontSize;

        GameObject gameManagerObj = GameObject.Find("GameManager");
        GameManager gameManager = null;
        if (gameManagerObj != null)
        {
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        }

        if(gameManager == null)
        {
            fontSizeGroup.SetActive(false);
        }
        else
            fontSizeGroup.SetActive(true);

        fontSizeSlider.onValueChanged.AddListener(delegate
        {
            GlobalValue.g_FontSize = (int)fontSizeSlider.value;
            sampleFont.fontSize    = (int)fontSizeSlider.value;
            gameManager.questionText.fontSize = GlobalValue.g_FontSize;
            
            for(int i =0; i < gameManager.objectiveBtns.Length; i++)
            {
                gameManager.objectiveBtns[i].TextMeshProLabel.fontSize = GlobalValue.g_FontSize;
            }

            for(int i =0; i< gameManager.objectiveBtns_Long.Length; i++)
            {
                gameManager.objectiveBtns_Long[i].TextMeshProLabel.fontSize = GlobalValue.g_FontSize;
            }

            PlayerPrefs.SetInt("QuizFontSize", GlobalValue.g_FontSize);
        });

        // 언어 버튼
        langKoreanBtn.OnClick.OnTrigger.Event.AddListener(()  => SetLanguage(Language.Korean));
        langEnglishBtn.OnClick.OnTrigger.Event.AddListener(() => SetLanguage(Language.English));
        langChineseBtn.OnClick.OnTrigger.Event.AddListener(()  => SetLanguage(Language.ChineseTraditional));
        langJapaneseBtn.OnClick.OnTrigger.Event.AddListener(() => SetLanguage(Language.Japanese));

        vibrationBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 진동이 켜져있다면...
            if(GlobalValue.g_Vibration)
            {
                // 진동끄기
                vibrationHandle.anchoredPosition = new Vector2(-69, vibrationHandle.anchoredPosition.y);
                vibrationFilled.SetActive(false);
                GlobalValue.g_Vibration = false;
                PlayerPrefs.SetInt("Vibration", 0);
            }
            else
            {
                // 진동켜기
                vibrationHandle.anchoredPosition = new Vector2(69, vibrationHandle.anchoredPosition.y);
                vibrationFilled.SetActive(true);
                GlobalValue.g_Vibration = true;
                PlayerPrefs.SetInt("Vibration", 1);
                GlobalValue.HapticVibration();
            }
        });

        deleteAccountBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("DeleteAccount");
            if(popup != null)
            {
                popup.Show();
            }
        });

#if !UNITY_IOS
        couponSubmitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(ISubmitCoupon());
        });
#endif

        privacyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("PrivacyPopup");
            if(popup != null)
            {
                popup.Show();
            }
        });

        serviceTermBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("ServiceTermPopup");
            if (popup != null)
            {
                popup.Show();
            }
        });

    }

    void InitGUI()
    {
        if(GlobalValue.g_MuteAudio)
            muteCheckMark.SetActive(true);
        else
            muteCheckMark.SetActive(false);

        masterSlider.value = GlobalValue.g_MasterVolume;
        bgmSlider.value = GlobalValue.g_BgmVolume;
        sfxSlider.value = GlobalValue.g_SfxVolume;

        if(GlobalValue.g_Vibration)
        {
            vibrationHandle.anchoredPosition = new Vector2(69, vibrationHandle.anchoredPosition.y);
            vibrationFilled.SetActive(true);
        }
        else
        {
            vibrationHandle.anchoredPosition = new Vector2(-69, vibrationHandle.anchoredPosition.y);
            vibrationFilled.SetActive(false);
        }

        RefreshLangButtons(GlobalValue.g_Language);
    }

    void SetLanguage(Language lang)
    {
        LanguageManager.SetLanguage(lang);
        RefreshLangButtons(lang);
        var gv = FindObjectOfType<GlobalValue>();
        if (gv != null) gv.StartCoroutine(gv.IGetBibleQuizRequest());
    }

    void RefreshLangButtons(Language lang)
    {
        if (langKoreanBtn == null || langEnglishBtn == null || langChineseBtn == null || langJapaneseBtn == null)
            return;

        SetLangBtnState(langKoreanBtn,  lang == Language.Korean);
        SetLangBtnState(langEnglishBtn, lang == Language.English);
        SetLangBtnState(langChineseBtn, lang == Language.ChineseTraditional);
        SetLangBtnState(langJapaneseBtn,lang == Language.Japanese);
    }

    void SetLangBtnState(UIButton btn, bool selected)
    {
        var img = btn.GetComponent<UnityEngine.UI.Image>();
        if (img != null) img.sprite = selected ? selectedSpr : unselectedSpr;

        var label = btn.GetComponentInChildren<TMPro.TMP_Text>();
        if (label != null) label.color = selected ? Color.white : new Color(45/255f, 45/255f, 48/255f);
    }

    void SetVolume()
    {
        if (GlobalValue.g_MuteAudio == false)
        {
            if(globalValue != null)
            {
                // 마스터 볼륨
                globalValue.bcMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
                globalValue.doozyMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
                // BGM
                globalValue.bcMixer.SetFloat("BGM", GlobalValue.g_BgmVolume);
                globalValue.bcMixer.SetFloat("SFX", GlobalValue.g_SfxVolume);
                // SFX
                globalValue.doozyMixer.SetFloat("UIVolume", GlobalValue.g_SfxVolume);
            }
            else
            {
                // 마스터 볼륨
                bcMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
                doozyMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
                // BGM
                bcMixer.SetFloat("BGM", GlobalValue.g_BgmVolume);
                bcMixer.SetFloat("SFX", GlobalValue.g_SfxVolume);
                // SFX
                doozyMixer.SetFloat("UIVolume", GlobalValue.g_SfxVolume);
            }
        }
        else
        {
            if(globalValue != null)
            {
                // 마스터 볼륨
                globalValue.bcMixer.SetFloat("Master", -80.0f);
                globalValue.doozyMixer.SetFloat("Master", -80.0f);
                // BGM
                globalValue.bcMixer.SetFloat("BGM", -80.0f);
                // SFX
                globalValue.doozyMixer.SetFloat("UIVolume", -80.0f);
                globalValue.bcMixer.SetFloat("SFX", -80.0f);
            }
            else
            {
                // 마스터 볼륨
                bcMixer.SetFloat("Master", -80.0f);
                doozyMixer.SetFloat("Master", -80.0f);
                // BGM
                bcMixer.SetFloat("BGM", -80.0f);
                // SFX
                doozyMixer.SetFloat("UIVolume", -80.0f);
                bcMixer.SetFloat("SFX", -80.0f);
            }
        }
    }

#if !UNITY_IOS
    IEnumerator ISubmitCoupon()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_UserId", GlobalValue.userData.id);

        form.AddField("Input_Coupon", couponIF.text);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.SubmitCouponUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("RemoveAd"))
            {
                // 광고제거의 경우
                couponIF.text = "";

                // 광고제거가 완료되었으며 타이틀 화면으로 가기
                UIPopup popup = UIPopup.GetPopup("RemoveAdConfirm");
                if(popup != null)
                {
                    popup.Show();
                    RemoveAdConfirm confirm = popup.GetComponent<RemoveAdConfirm>();
                    confirm.titleText.text = "광고제거 완료!";
                    confirm.guideText.text = "광고제거가 완료되었습니다.\n이제부터 모든 광고가 제거됩니다.\n확인버튼을 누르면 계정 업데이트를 위해 타이틀 화면으로 이동합니다.";
                }
            }
            else if(sz.Contains("Success"))
            {
                // 일반 보상
                couponIF.text = "";

                // 파티클 이펙트 & 유저 정보 갱신(의상, 친구)
                StartCoroutine(IGetUserData());
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "쿠폰 보상이 지급되었습니다.";
            }
            else if(sz.Contains("Alreay Removed"))
            {
                // 광고 제거가 이미 된 상태
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "이미 광고가 제거된 계정이므로 쿠폰 사용이 취소되었습니다.";
            }
            else if(sz.Contains("Wrong Serial"))
            {
                // 잘못된 시리얼 넘버
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "잘못된 쿠폰코드 입니다.";
            }
            else if(sz.Contains("Expired Coupon"))
            {
                // 쿠폰이 모두 소진된 상태
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "만료된 쿠폰입니다.";
            }
            else if(sz.Contains("Already Used"))
            {
                // 쿠폰이 모두 소진된 상태
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "이미 등록한 쿠폰입니다.";
            }
        }
    }
#endif

    IEnumerator IGetUserData()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];

                GlobalValue.NotifyCurrencyUpdated();

                StartCoroutine(IGetUserItem());
            }
        }
    }

    IEnumerator IGetUserItem()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserItemUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                GlobalValue.userItemList.Clear();

                foreach (var n in N["data"])
                {
                    UserItem node = new UserItem();

                    node.no = n.Value["useritem_no"].AsInt;
                    node.itemId = n.Value["useritem_itemid"].AsInt;
                    node.itemType = (ItemType)n.Value["item_type"].AsInt;

                    if (n.Value["useritem_equip"].AsInt == 0)
                        node.isEquip = false;
                    else
                        node.isEquip = true;

                    if (n.Value["item_gender"].AsInt == 0)
                        node.gender = true;
                    else
                        node.gender = false;

                    GlobalValue.userItemList.Add(node);
                }

                StartCoroutine(IGetUserFriend());
            }
        }
    }

    IEnumerator IGetUserFriend()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserFriendUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                GlobalValue.userFriendList.Clear();

                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    UserFriend userFriend = new UserFriend();
                    userFriend.no = n.Value["userfriend_no"].AsInt;
                    userFriend.friendId = n.Value["userfriend_friendid"].AsInt;

                    userFriend.ownerId = n.Value["userfriend_ownerid"].AsInt;
                    userFriend.level = n.Value["userfriend_level"].AsInt;
                    userFriend.deskIndex = n.Value["userfriend_deskindex"].AsInt;
                    for (int i = 0; i < GlobalValue.friendList.Count; i++)
                    {
                        if (userFriend.friendId == GlobalValue.friendList[i].no)
                        {
                            userFriend.friend = GlobalValue.friendList[i];
                        }
                    }
                    GlobalValue.userFriendList.Add(userFriend);
                }
            }
        }
    }
}

