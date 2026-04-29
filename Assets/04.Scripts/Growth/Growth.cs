using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Doozy.Engine.UI;
using UnityEngine.UI;
using TMPro;
using SimpleJSON;

public class Growth : MonoBehaviour
{
    public UIButton backBtn;

    [Header("UserMoney")]
    public TextMeshProUGUI userTalentText;
    public TextMeshProUGUI userHeartText;

    [Header("Sprites")]
    public Sprite[] paymentSprs;

    [Header("Buttons")]
    public UIButton themeGrowthBtn;
    public UIButton friendGrowthBtn;

    [Header("Views")]
    public UIView themeView;
    public UIView friendView;

    [Header("Theme Part GUI")]
    public UIButton upgradeThemeBtn;
    public TextMeshProUGUI themeLevelText;
    public TextMeshProUGUI upgradeThemePriceText;
    public Image upgradeThemePaymentImg;

    [Header("Theme Part Desk GUI")]
    public TextMeshProUGUI buyConditionText;
    public Image buyDeskPaymentImg;
    public TextMeshProUGUI buyDeskPriceText;
    public TextMeshProUGUI deskCountText;
    public UIButton buyDeskbtn;

    public Transform contentTr;

    int curUserThemeID = -1;
    int themeUpgradePrice = -1;
    int themeUpgradePayment = -1;
    bool isNetworking = false;

    void OnEnable()
    {
        ThemeUpgradeInit();
        DeskInit();

        userTalentText.text = GlobalValue.userData.talent.ToString("#,##0");
        userHeartText.text = GlobalValue.userData.heart.ToString("#,##0");
    }

    void Start()
    {
        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            FindObjectOfType<GameAbilityText>().DelegateShowPanelCo();
        });

        themeGrowthBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            themeView.Show();
            friendView.Hide();
        });

        friendGrowthBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            themeView.Hide();
            friendView.Show();
        });

        upgradeThemeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestUpgradeTheme());
        });

        buyDeskbtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestBuyDesk());
        });
    }

    void ThemeRefresh()
    {
        int childCount = contentTr.childCount;
        for(int i =0; i < childCount; i++)
        {
            ThemeUI themeUI = contentTr.GetChild(i).GetComponent<ThemeUI>();
            themeUI.InitTheme();
        }
    }

    void ThemeUpgradeInit()
    {
        int themeLevel = 0;
        curUserThemeID = -1;
        themeUpgradePrice = -1;
        themeUpgradePayment = -1;

        for (int i =0; i<GlobalValue.userThemeList.Count; i++)
        {
            UserTheme userTheme = GlobalValue.userThemeList[i];

            // 착용중인 테마라면...
            if(userTheme.isEquip)
            {
                themeLevel = userTheme.level;
                themeLevelText.text = "Lv " + themeLevel;
                curUserThemeID = userTheme.no;
                break;
            }
        }
        
        if (themeLevel == 1)
        {
            upgradeThemePaymentImg.gameObject.SetActive(true);
            upgradeThemePaymentImg.sprite = paymentSprs[0];
            themeUpgradePrice = 1000;
            themeUpgradePayment = 0;
            upgradeThemePriceText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                upgradeThemeBtn.Interactable = true;
            }
            else
            {
                upgradeThemeBtn.Interactable = false;
            }
        }
        else if(themeLevel == 2)
        { 
            upgradeThemePaymentImg.gameObject.SetActive(true);
            upgradeThemePaymentImg.sprite = paymentSprs[0];
            themeUpgradePrice = 3000;
            themeUpgradePayment = 0;
            upgradeThemePriceText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                upgradeThemeBtn.Interactable = true;
            }
            else
            {
                upgradeThemeBtn.Interactable = false;
            }
        }
        else if(themeLevel == 3)
        { 
            upgradeThemePaymentImg.gameObject.SetActive(true);
            upgradeThemePaymentImg.sprite = paymentSprs[0];
            themeUpgradePrice = 5000;
            themeUpgradePayment = 0;
            upgradeThemePriceText.text = themeUpgradePrice.ToString("#,##0");

            if (GlobalValue.userData.talent >= themeUpgradePrice)
            {
                upgradeThemeBtn.Interactable = true;
            }
            else
            {
                upgradeThemeBtn.Interactable = false;
            }
        }
        else if (themeLevel == 4)
        {
            upgradeThemePaymentImg.gameObject.SetActive(true);
            upgradeThemePaymentImg.sprite = paymentSprs[1];
            themeUpgradePrice = 300;
            themeUpgradePayment = 1;
            upgradeThemePriceText.text = themeUpgradePrice.ToString("#,##0");

            if(GlobalValue.userData.heart >= themeUpgradePrice)
            {
                upgradeThemeBtn.Interactable = true;
            }
            else
            {
                upgradeThemeBtn.Interactable = false;
            }
        }
        else if (themeLevel == 5)
        { 
            upgradeThemePaymentImg.gameObject.SetActive(false);
            themeUpgradePrice = -1;
            themeUpgradePayment = -1;
            upgradeThemePriceText.text = "Lv Max";
            upgradeThemeBtn.Interactable = false;
        }
    }

    void DeskInit()
    {
        int curDeskCount = GlobalValue.userData.deskCount;
        deskCountText.text = curDeskCount + " / " + GlobalValue.maxDeskCount;

        if (GlobalValue.userData.level >= curDeskCount * 10)
            buyDeskbtn.Interactable = true;
        else
            buyDeskbtn.Interactable = false;

        if (curDeskCount < 11)
        {
            int price = (1000 * (curDeskCount + 1));
            buyDeskPriceText.text = price.ToString("#,##0");
            buyDeskPaymentImg.sprite = paymentSprs[0];

            if (GlobalValue.userData.talent >= price)
            {
                buyDeskPriceText.color = Color.white;
                buyDeskbtn.Interactable = true;
            }
            else
            {
                buyDeskPriceText.color = Color.red;
                buyDeskbtn.Interactable = false;
            }
        }
        else
        {
            int price = (400 + ((curDeskCount - 11) * 100));

            buyDeskPriceText.text = price.ToString("#,##0");
            buyDeskPaymentImg.sprite = paymentSprs[1];

            if (GlobalValue.userData.heart >= price)
            {
                buyDeskPriceText.color = Color.white;
                buyDeskbtn.Interactable = true;
            }
            else
            {
                buyDeskPriceText.color = Color.red;
                buyDeskbtn.Interactable = false;
            }
        }

        if (curDeskCount < GlobalValue.maxDeskCount)
        { 
            if(GlobalValue.userData.level >= curDeskCount * 10)
            {
                buyConditionText.text = LocalizationTable.Get("friend.buy_condition_label") + " <color=green>Lv " + (curDeskCount * 10) + "</color>";
            }
            else
            {
                buyConditionText.text = LocalizationTable.Get("friend.buy_condition_label") + " <color=red>Lv " + (curDeskCount * 10) + "</color>";
            }
        }
        else
        { 
            buyConditionText.text = "Max";
        }
    }

    IEnumerator IRequestBuyDesk()
    {
        if (isNetworking == true)
            yield break;

        int deskCount = GlobalValue.userData.deskCount;
        int price = 0;
        int payment = -1;

        if (deskCount < 11)
        {
            price = (1000 * (deskCount + 1));
            payment = 0;
        }
        else
        {
            price = (400 + ((deskCount - 11) * 100));
            payment = 1;
        }
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Price", price);
        form.AddField("Input_Payment", payment);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyDeskUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetUserData());
            }
        }
    }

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

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestUpgradeThemeUrl,form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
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

                    if (userTheme.isEquip)
                    {
                        FindObjectOfType<ThemeDirector>().SetTheme(userTheme.themeId - 1);
                    }
                    GlobalValue.userThemeList.Add(userTheme);
                }
                StartCoroutine(IGetUserData());
                ThemeUpgradeInit();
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
            userTalentText.text = GlobalValue.userData.talent.ToString("#,##0");
            userHeartText.text = GlobalValue.userData.heart.ToString("#,##0");
            GlobalValue.NotifyCurrencyUpdated();
            ThemeUpgradeInit();
            DeskInit();
            ThemeRefresh();
            FindObjectOfType<ThemeDirector>().InitDesk();
        }
        else
        { 
            isNetworking = false;
        }
    }


}
