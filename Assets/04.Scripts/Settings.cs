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
    [Header("ī�װ��� ��ư")]
    public UIButton gameSettingBtn;
    public UIButton accountSettingBtn;
    public Sprite selectedSpr;
    public Sprite unselectedSpr;
    public GameObject gameSettingObj;
    public GameObject accountSettingObj;

    [Header("���� ���� �κ�")]
    public UIButton muteToggle;
    public GameObject muteCheckMark;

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

    [Header("���� ���� �κ�")]
    public TextMeshProUGUI userCodeText;
    public UIButton userCodeCopyBtn;
    public UIButton logoutBtn;
    public UIButton deleteAccountBtn;

    public TMP_InputField couponIF;
    public UIButton couponSubmitBtn;

    public UIButton helpBtn;        // ����
    public UIButton inquiryBtn;     // ���ǻ���
    public UIButton privacyBtn;     // ��������ó����ħ
    public UIButton serviceTermBtn; // �����̿���

    public GameObject msgPanel;

    GlobalValue globalValue;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(contentRect, 0.8f);

        globalValue = FindObjectOfType<GlobalValue>();
    }

    private void Start()
    {
        // �ʱ�ȭ
        gameSettingObj.SetActive(true);
        accountSettingObj.SetActive(false);
        gameSettingBtn.GetComponent<Image>().sprite = selectedSpr;
        accountSettingBtn.GetComponent<Image>().sprite = unselectedSpr;
        gameSettingBtn.TextMeshProLabel.color = Color.white;
        accountSettingBtn.TextMeshProLabel.color = new Color(45/255.0f, 45/255.0f, 48/255.0f);

        userCodeText.text = "�����ڵ�: " + GlobalValue.userData.id;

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
        if (heartGenerator != null)
        {
            if (heartGenerator.graphCtrl.GraphModel.ActiveNode.Name == "Lobby" || FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Main")
            {
                quizStopBtn.gameObject.SetActive(false);
            }
            else if (heartGenerator.graphCtrl.GraphModel.ActiveNode.Name == "Quiz")
            {
                quizStopBtn.gameObject.SetActive(true);
            }
        }
        else
            quizStopBtn.gameObject.SetActive(false);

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

            // id 초기화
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
                // ���Ұ�
                GlobalValue.g_MuteAudio = true;
                muteCheckMark.SetActive(true);
            }
            else
            {
                // ���Ұ� ����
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

            // BGM�� BGM ���̱�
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

        vibrationBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // ������ �����ִٸ�...
            if(GlobalValue.g_Vibration)
            {
                // ��������
                vibrationHandle.anchoredPosition = new Vector2(-69, vibrationHandle.anchoredPosition.y);
                vibrationFilled.SetActive(false);
                GlobalValue.g_Vibration = false;
                PlayerPrefs.SetInt("Vibration", 0);
            }
            else
            {
                // �����ѱ�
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

        couponSubmitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(ISubmitCoupon());
        });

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
    }

    void SetVolume()
    {
        if (GlobalValue.g_MuteAudio == false)
        {
            if(globalValue != null)
            {
                // ������ ����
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
                // ������ ����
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
                // ������ ����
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
                // ������ ����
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
                // ���������� ���
                couponIF.text = "";

                // �������Ű� �Ϸ�Ǿ����� Ÿ��Ʋ ȭ������ ����
                UIPopup popup = UIPopup.GetPopup("RemoveAdConfirm");
                if(popup != null)
                {
                    popup.Show();
                    RemoveAdConfirm confirm = popup.GetComponent<RemoveAdConfirm>();
                    confirm.titleText.text = "�������� �Ϸ�!";
                    confirm.guideText.text = "�������Ű� �Ϸ�Ǿ����ϴ�.\n�������� ��� ������ ���ŵ˴ϴ�.\nȮ�ι�ư�� ������ ���� ������Ʈ�� ���� Ÿ��Ʋ ȭ������ �̵��մϴ�.";
                }
            }
            else if(sz.Contains("Success"))
            {
                // �Ϲ� ����
                couponIF.text = "";

                // ��ƼŬ ����Ʈ & ���� ���� ����(�ǻ�, ģ��)
                StartCoroutine(IGetUserData());
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "���� ������ ���޵Ǿ����ϴ�.";
            }
            else if(sz.Contains("Alreay Removed"))
            {
                // ���� ���Ű� �̹� �� ����
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "�̹� ������ ���ŵ� �����̹Ƿ� ���� ����� ��ҵǾ����ϴ�.";
            }
            else if(sz.Contains("Wrong Serial"))
            {
                // �߸��� �ø��� �ѹ�
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "�߸��� �����ڵ� �Դϴ�.";
            }
            else if(sz.Contains("Expired Coupon"))
            {
                // ������ ��� ������ ����
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "����� �����Դϴ�.";
            }
            else if(sz.Contains("Already Used"))
            {
                // ������ ��� ������ ����
                WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
                wm.message = "�̹� ����� �����Դϴ�.";
            }
        }
    }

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

