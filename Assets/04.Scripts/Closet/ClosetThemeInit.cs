using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine.Networking;
using SimpleJSON;

public class ClosetThemeInit : MonoBehaviour
{
    public List<UIView> themeViews = new List<UIView>();
    public Transform themeListTr;

    public UIButton levelUpBtn;
    public UIButton applyBtn;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;
    public Image levelGaugeImg;
    
    public TextMeshProUGUI levelUpExpenseText;
    public Image levelUpMoneyTypeImg;

    public Sprite[] moneyTypeSprs;

    public UIButton prevBtn;
    public UIButton nextBtn;

    int curThemeIdx = 0;
    int selectedThemeId = -1;

    private void OnEnable()
    {
        //InitTheme();
        InitThemeView();
    }

    private void OnDisable()
    {
        for (int i = 0; i < themeListTr.childCount; i++)
        { 
            Addressables.ReleaseInstance(themeListTr.GetChild(i).gameObject);
            Destroy(themeListTr.GetChild(i).gameObject);
        }
        themeViews.Clear();
    }

    private void Start()
    {
        // 레벨업 요청 버튼
        levelUpBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestUpgradeTheme());
            GlobalValue.HapticVibration();

        });

        // 테마 교체 요청 버튼
        applyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestEquipTheme());
            GlobalValue.HapticVibration();

        });

        prevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (curThemeIdx <= 0)
                return;

            CheckTheme(curThemeIdx, false);
            GlobalValue.HapticVibration();

        });

        nextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (curThemeIdx >= themeViews.Count- 1)
                return;

            CheckTheme(curThemeIdx, true);
            GlobalValue.HapticVibration();
        });
    }

    public bool CheckTheme(int idx, bool isNext) // isNext가 false면 PrevTheme, true면 NextTheme
    {
        // 마지막 인덱스라면 
        if (idx <= 0 && isNext == false)
            return false;

        if (idx >= themeViews.Count-1 && isNext == true)
            return false;

        // 장착되어 있는거 보여주고 시작하면 좋을듯.
        // 각 테마의 정보는 어떻게 얻어올것인가?
        int checkIdx = idx;
        if (isNext)
            checkIdx++;
        else
            checkIdx--;

        ThemeUI themeUI = themeViews[checkIdx].GetComponentInChildren<ThemeUI>();
        Theme theme = themeUI.InitTheme();

        // 유저가 해당 theme을 가지고 있지 않다면 null
        if (theme == null)
        {
            // 한 단계 이전이나 다음 것을 검사.
            return CheckTheme(checkIdx, isNext);
        }
        else
        {
            InitTheme(themeUI, theme, checkIdx);
            if (isNext)
            {
                curThemeIdx = checkIdx;
                return true;
            }
            else
            {
                curThemeIdx = checkIdx;
                return true;
            }
        }
    }
    void InitThemeView()
    {
        for(int i =0; i < GlobalValue.themeList.Count; i++)
        {
            int themeIdx = i;
            Debug.LogWarning("ㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠㅠ");

            Addressables.InstantiateAsync("ThemeUI/UIView-" + GlobalValue.themeList[themeIdx].name + ".prefab", themeListTr).Completed += (obj) =>
            {
                Debug.LogWarning("-------------------------------------------왜왱");
                themeViews.Add(obj.Result.GetComponent<UIView>());
                obj.Result.GetComponentInChildren<ThemeUI>().isCloset = true;
                InitTheme();
            };
        }
    }

    public void InitTheme() // 옷장 진입시 장착한 테마 보여주기
    {
        if (themeViews != null)
        { 
            for(int i = 0; i< themeViews.Count; i++)
            {
                ThemeUI themeUI = themeViews[i].GetComponentInChildren<ThemeUI>();
                Theme theme = themeUI.InitTheme();

                if (theme != null)
                {
                    if (themeUI.userTheme.isEquip)
                    {
                        themeViews[i].Show();
                    
                        titleText.text = theme.korName;
                        levelText.text = "Lv " + themeUI.userTheme.level.ToString();
                        selectedThemeId = themeUI.userTheme.no;
                        levelGaugeImg.fillAmount = (float)themeUI.userTheme.level / (float)themeUI.maxLevel;

                        applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.applying");
                        applyBtn.Interactable = false;
                        applyBtn.TextMeshProLabel.color = Color.blue;

                        curThemeIdx = i;

                        // UpgradeInit
                        ThemeUpgradeInit(themeUI.userTheme);
                    }
                    else
                    {
                        themeViews[i].Hide();
                    }
                }
            }
        }
    }

    public void InitTheme(ThemeUI themeUI, Theme theme, int idx)
    {
        titleText.text = theme.korName;
        levelText.text = "Lv " + themeUI.userTheme.level.ToString();
        selectedThemeId = themeUI.userTheme.no;
        levelGaugeImg.fillAmount = (float)themeUI.userTheme.level / (float)themeUI.maxLevel;

        if(themeUI.userTheme.isEquip)
        {
            applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.applying");
            applyBtn.TextMeshProLabel.color = Color.blue;
            applyBtn.Interactable = false;
        }
        else
        {
            applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.apply");
            applyBtn.Interactable = true;
            applyBtn.TextMeshProLabel.color = Color.black;
        }

        for (int i = 0; i < themeViews.Count; i++)
        {
            // 유저가 가지고 있지 않은 테마라면 스킵.

            // 선택한 View 보여주기
            if (idx == i)
            {
                themeViews[i].Show();

                // UpgradeInit
                ThemeUpgradeInit(themeUI.userTheme);
            }
            else // 나머지 View 숨기기
            {
                themeViews[i].Hide();
            }
        }
    }

    public void InitTheme(int idx)
    {
        ThemeUI themeUI = themeViews[idx].GetComponentInChildren<ThemeUI>();
        Theme theme = themeUI.InitTheme();

        titleText.text = theme.korName;
        levelText.text = "Lv " + themeUI.userTheme.level.ToString();
        selectedThemeId = themeUI.userTheme.no;
        levelGaugeImg.fillAmount = (float)themeUI.userTheme.level / (float)themeUI.maxLevel;

        if (themeUI.userTheme.isEquip)
        {
            applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.applying");
            applyBtn.TextMeshProLabel.color = Color.blue;
            applyBtn.Interactable = false;
        }
        else
        {
            applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.apply");
            applyBtn.Interactable = true;
            applyBtn.TextMeshProLabel.color = Color.black;
        }

        for (int i = 0; i < themeViews.Count; i++)
        {
            // 유저가 가지고 있지 않은 테마라면 스킵.

            // 선택한 View 보여주기
            if (idx == i)
            {
                themeViews[i].Show();

                // UpgradeInit
                ThemeUpgradeInit(themeUI.userTheme);
            }
            else // 나머지 View 숨기기
            {
                themeViews[i].Hide();
            }
        }
    }

    // 테마 교체 요청
    IEnumerator IRequestEquipTheme()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_userNo", GlobalValue.userData.no);
        form.AddField("Input_themeNo", selectedThemeId);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestEquipThemeUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                StartCoroutine(IGetUserTheme());
                applyBtn.TextMeshProLabel.text = LocalizationTable.Get("game.theme.applying");
                applyBtn.TextMeshProLabel.color = Color.blue;
                applyBtn.Interactable = false;
            }
        }
    }

    // 유저가 가지고 있는 테마정보 가져오기.
    IEnumerator IGetUserTheme()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserThemeUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string data = enc.GetString(www.downloadHandler.data);

            if (data.Contains("Success"))
            {
                var N = JSON.Parse(data);
                GlobalValue.userThemeList.Clear();

                foreach (var n in N["data"])
                {
                    UserTheme userTheme = new UserTheme();

                    userTheme.no = n.Value["usertheme_no"];
                    userTheme.themeId = n.Value["usertheme_themeid"];
                    userTheme.ownerId = n.Value["usertheme_ownerid"];
                    userTheme.level = n.Value["usertheme_level"];
                    if (n.Value["usertheme_equip"].AsInt == 1)
                        userTheme.isEquip = true;
                    else
                        userTheme.isEquip = false;

                    GlobalValue.userThemeList.Add(userTheme);

                    if (userTheme.isEquip)
                    {
                        FindObjectOfType<ThemeDirector>().SetTheme(userTheme.themeId - 1);
                        FindObjectOfType<CamMove>().InitCamOffset();
                    }
                }

                StartCoroutine(IGetUserData());
            }
            // 테마 장착하기
        }
    }

    #region 테마 업그레이드 부분
    int curUserThemeID = -1;
    int themeUpgradePrice = -1;
    int themeUpgradePayment = -1;
    bool isNetworking = false;

    void ThemeUpgradeInit(UserTheme userTheme)
    {
        int themeLevel = 0;         // 현재 레벨
        curUserThemeID = -1;        // Theme 고유 아이디
        themeUpgradePrice = -1;     // 업그레이드 가격
        themeUpgradePayment = -1;   // 재화의 종류 여부 Int값

        // 현재 보고 있는 테마의 업그레이드 정보를 보여줌.
        themeLevel = userTheme.level;
        //themeLevelText.text = "Lv " + themeLevel;
        curUserThemeID = userTheme.no;

        if (themeLevel == 1)
        {
            levelUpMoneyTypeImg.gameObject.SetActive(true);
            levelUpMoneyTypeImg.sprite = moneyTypeSprs[0];
            themeUpgradePrice = 1000;
            themeUpgradePayment = 0;
            levelUpExpenseText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.levelup_btn");
                levelUpBtn.TextMeshProLabel.color = Color.black;
            }
            else
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.insufficient_funds");
                levelUpBtn.TextMeshProLabel.color = Color.red;
            }
        }
        else if (themeLevel == 2)
        {
            levelUpMoneyTypeImg.gameObject.SetActive(true);
            levelUpMoneyTypeImg.sprite = moneyTypeSprs[0];
            themeUpgradePrice = 3000;
            themeUpgradePayment = 0;
            levelUpExpenseText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.levelup_btn");
                levelUpBtn.TextMeshProLabel.color = Color.black;
            }
            else
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.insufficient_funds");
                levelUpBtn.TextMeshProLabel.color = Color.red;
            }
        }
        else if (themeLevel == 3)
        {
            levelUpMoneyTypeImg.gameObject.SetActive(true);
            levelUpMoneyTypeImg.sprite = moneyTypeSprs[0];
            themeUpgradePrice = 5000;
            themeUpgradePayment = 0;
            levelUpExpenseText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.levelup_btn");
                levelUpBtn.TextMeshProLabel.color = Color.black;
            }
            else
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.insufficient_funds");
                levelUpBtn.TextMeshProLabel.color = Color.red;
            }
        }
        else if (themeLevel == 4)
        {
            levelUpMoneyTypeImg.gameObject.SetActive(true);
            levelUpMoneyTypeImg.sprite = moneyTypeSprs[0];
            themeUpgradePrice = 10000;
            themeUpgradePayment = 0;
            levelUpExpenseText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.levelup_btn");
                levelUpBtn.TextMeshProLabel.color = Color.black;
            }
            else
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.insufficient_funds");
                levelUpBtn.TextMeshProLabel.color = Color.red;
            }
        }
        else if (themeLevel == 5)
        {
            levelUpMoneyTypeImg.gameObject.SetActive(false);
            themeUpgradePrice = -1;
            themeUpgradePayment = -1;
            levelUpExpenseText.text = "Lv Max";

            levelUpBtn.Interactable = false;
            levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.max_level");
            levelUpBtn.TextMeshProLabel.color = Color.blue;
        }
    }

    // 서버에 테마 업그레이드 요청하기.
    IEnumerator IRequestUpgradeTheme()
    {
        if (isNetworking == true)
            yield break;

        if (curUserThemeID < 0)
            yield break;

        if (themeUpgradePrice < 0)
            yield break;

        if (themeUpgradePayment < 0)
            yield break;

        isNetworking = true;
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_UserThemeId", curUserThemeID);
        form.AddField("Input_Price", themeUpgradePrice);
        form.AddField("Input_Payment", themeUpgradePayment);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestUpgradeThemeUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 테마 정보 다시 받아오기 -> 유저 돈 받아오기
                StartCoroutine(IGetUserTheme());
            }
            else
            {
                isNetworking = false;
            }
        }
        else
        {
            isNetworking = false;
        }

        yield break;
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
                GlobalValue.userData.deskCount = N["data"]["deskCount"];
                isNetworking = false;
            }
            else
                isNetworking = false;

            // 재화, 레벨, 경험치 새로고침
            FindObjectOfType<Closet>().RefreshUserMoney();
            GlobalValue.NotifyCurrencyUpdated();
            //ThemeUpgradeInit();
            //DeskInit();
            //ThemeRefresh();
            FindObjectOfType<ThemeDirector>().InitDesk();
            InitTheme(curThemeIdx);
        }
        else
        {
            isNetworking = false;
        }
    }
    #endregion

}