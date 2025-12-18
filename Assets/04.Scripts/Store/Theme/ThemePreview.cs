using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.Networking;
using SimpleJSON;
using UnityEngine.EventSystems;

public class ThemePreview : MonoBehaviour
{
    public Image paymentImg;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI themeNameText;
    public Sprite[] paymentSprites;

    public Transform previewTr;
    public UIButton buyBtn;
    public UIButton cancelBtn;

    internal Theme theme;

    public GameObject overlay;
    PointerEventData a_EDCurPos;

    // Start is called before the first frame update
    void Start()
    {
        int userMoney = 0;
        if (theme.payment == Payment.talent)
            userMoney = GlobalValue.userData.talent;
        else if (theme.payment == Payment.heart)
            userMoney = GlobalValue.userData.heart;

        if (userMoney < theme.price)
        {
            buyBtn.Interactable = false;
        }

        buyBtn.OnClick.OnTrigger.Event.AddListener(() => 
        {
            buyBtn.Interactable = false;
            StartCoroutine(RequestBuyTheme());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIView>().Hide();
        });

        for (int i = 0; i < GlobalValue.userThemeList.Count; i++)
        {
            if (GlobalValue.userThemeList[i].themeId == theme.no)
            {
                buyBtn.Interactable = false;
                //priceText.text = "구매완료";
                //paymentImg.gameObject.SetActive(false);
            }
        }
    }

    private void Update()
    {
        IsPointerOverUIObject();
    }

    public IEnumerator RequestBuyTheme()
    {
        // 우선 돈이 되는지 검사
        int userMoney = 0;
        if (theme.payment == Payment.talent)
            userMoney = GlobalValue.userData.talent;
        else if (theme.payment == Payment.heart)
            userMoney = GlobalValue.userData.heart;

        if (userMoney < theme.price)
        {
            // 재화부족
            yield break;
        }
        WWWForm form = new WWWForm();
        form.AddField("Input_userid", GlobalValue.userData.id);
        form.AddField("Input_themeid", theme.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyThemeUrl, form);
        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);
            Debug.Log(sz);
            
            if (sz.Contains("Success"))
            {
                StartCoroutine(IGetUserTheme());
                buyBtn.Interactable = false;
            }
            else
            {
                buyBtn.Interactable = true;
            }
        }
        else
        {
            buyBtn.Interactable = true;
        }
    }


    internal IEnumerator IGetUserTheme()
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
                }
            }
            // 구매완료 연출
            ThemeProduct[] themeProducs = FindObjectsOfType<ThemeProduct>();
            for (int i = 0; i < themeProducs.Length; i++)
            {
                themeProducs[i].SetSoldOut();
            }
        }

        StartCoroutine(IGetUserData());
    }

    internal IEnumerator IGetUserData()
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

                var N = SimpleJSON.JSON.Parse(sz);

                GlobalValue.userData.nickName = N["data"]["nickname"];
                GlobalValue.userData.level = N["data"]["level"];
                GlobalValue.userData.exp = N["data"]["exp"];
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.CBL = N["data"]["CBL"];
                GlobalValue.userData.church = N["data"]["church"];
            }

            // 재화, 레벨, 경험치 새로고침
            FindObjectOfType<Store>().RefreshUI();
            FindObjectOfType<GameManager>().UpdateUserMoney();
        }
    }

    public void IsPointerOverUIObject() //UGUI의 UI들이 먼저 피킹되는지 확인하는 함수
    {
        a_EDCurPos = new PointerEventData(EventSystem.current);
#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)

        if(Input.GetMouseButtonDown(0))
        {
            List<RaycastResult> results = new List<RaycastResult>();
            for (int i = 0; i < Input.touchCount; ++i)
            {
                a_EDCurPos.position = Input.GetTouch(i).position;  //new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                results.Clear();
                EventSystem.current.RaycastAll(a_EDCurPos, results);
                if (results.Count > 0)
                {
                    if (results[0].gameObject.name == "Overlay")
                    {
                        GetComponent<UIView>().Hide();
                    }
                }
            }
        }
#else
        a_EDCurPos.position = Input.mousePosition;

        if (Input.GetMouseButtonDown(0))
        {
            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(a_EDCurPos, results);

            if (results.Count > 0)
            {
                if (results[0].gameObject.name == "Overlay")
                {
                    GetComponent<UIView>().Hide();
                }
            }
        }
#endif
    }
}
