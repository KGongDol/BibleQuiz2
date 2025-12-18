using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using SimpleJSON;

public class KeySkin : MonoBehaviour
{
    public UIButton keyboardOnOffBtn;
    public UIButton skinListOnOffBtn;
    public GameObject skinListObj;
    public Transform skinSelSVTr;
    public GameObject skinSelectionPrefab;

    internal KeyboardObj keyboardObj = null;
    bool isKeyboardDown = false;    // 기본은 상단으로 보이게 (버튼으로 키보드 내리기/올리기)
    
    RectTransform myRect;

    internal bool isLock = true;
    public GameObject lockPanel;
    public UIButton purchaseBtn;
    public TextMeshProUGUI priceText; 
    public Image paymentImg;
    
    public Payment payment = Payment.talent;
    public int price = 0;
    internal int skinId = -1;

    bool isNetwork = false;

    List<UIButton> selBtnList = new List<UIButton>();

    void Start()
    {
        myRect = GetComponent<RectTransform>();
        keyboardOnOffBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 키보드가 보이는 상태
            if (isKeyboardDown == false)
            {
                isKeyboardDown = true;
                DownVirtualKeyboard();
            }
            // 키보드가 안보이는 상태
            else
            {
                isKeyboardDown = false;
                UpVirtualKeyboard();
            }
        });

        skinListOnOffBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinListObj.SetActive(!skinListObj.activeSelf);
        });

        purchaseBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(payment == Payment.talent)
            {
                if(GlobalValue.userData.talent >= price)
                {
                    StartCoroutine( PurchaseKeySkin());
                }
                else
                {
                    return;
                }
            }

            if(payment == Payment.heart)
            {
                if(GlobalValue.userData.heart >= price)
                {
                    StartCoroutine( PurchaseKeySkin());
                }
                else
                {
                    return;
                }
            }
        });
    }

    private void Update()
    {
        if (payment == Payment.talent)
        {
            if (GlobalValue.userData.talent >= price && isNetwork == false)
            {
                purchaseBtn.Interactable = true;
                purchaseBtn.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            }
            else
            {
                purchaseBtn.Interactable = false;
                purchaseBtn.GetComponentInChildren<TextMeshProUGUI>().color = Color.red;
            }
        }

        if (payment == Payment.heart)
        {
            if (GlobalValue.userData.heart >= price && isNetwork == false)
            {
                purchaseBtn.Interactable = true;
                purchaseBtn.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            }
            else
            {
                purchaseBtn.Interactable = false;
                purchaseBtn.GetComponentInChildren<TextMeshProUGUI>().color = Color.red;
            }
        }

        if(isNetwork == false)
        {
            for(int i =0; i < selBtnList.Count; i++)
            {
                selBtnList[i].Interactable = true;
            }
        }
        else
        {
            for (int i = 0; i < selBtnList.Count; i++)
            {
                selBtnList[i].Interactable = false;
            }
        }
    }

    public void RefreshLockPanel()
    {
        if (isLock == true)
            lockPanel.SetActive(true);
        else
            lockPanel.SetActive(false);
    }

    public void InitKeySkin()
    {
        selBtnList.Clear();

        for (int i =0; i < keyboardObj.selectIcon.Length; i++)
        {
            int idx = 0;
            idx = i;
            UIButton selBtn = Instantiate(skinSelectionPrefab, skinSelSVTr).GetComponent<UIButton>();
            selBtnList.Add(selBtn);
            // 스프라이트 세팅해주기.
            selBtn.GetComponent<Image>().sprite = keyboardObj.selectIcon[i];
            selBtn.transform.Find("Selected").gameObject.SetActive(false);

            // 셀렉트 아이콘 설정하기.
            if(skinId == i)
            {
                selBtn.transform.Find("Selected").gameObject.SetActive(true);
            }

            selBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                keyboardObj.ChangeKeySkin(idx);
            });
        }

        paymentImg.sprite = keyboardObj.paymentSpr[(int)payment];
        priceText.text = price.ToString("#,##0");
    }

    public void DownVirtualKeyboard() // 가상 키보드 하단으로 숨기기
    {
        myRect.anchoredPosition = new Vector2(myRect.anchoredPosition.x, -myRect.sizeDelta.y);
        keyboardOnOffBtn.RectTransform.anchoredPosition = new Vector2(0, myRect.sizeDelta.y);
        FindObjectOfType<GameManager>().ReturnGUIs();
    }

    public void UpVirtualKeyboard() // 가상 키보드 상단으로 꺼내기
    {
        myRect.anchoredPosition = new Vector2(myRect.anchoredPosition.x, 0);
        keyboardOnOffBtn.RectTransform.anchoredPosition = new Vector2(0, 0);
        FindObjectOfType<GameManager>().TakeGUIs();
    }

    IEnumerator PurchaseKeySkin()
    {
        isNetwork = true;
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_KeySkinId", skinId);

        form.AddField("Input_Payment", (int)payment);
        form.AddField("Input_Price", price);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestPurchaseKeySkin, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                keyboardObj.ChangeKeySkin(skinId);
                StartCoroutine(IGetUserData());
                isLock = false;
                RefreshLockPanel();
            }
            else
            {
                StartCoroutine(PurchaseKeySkin());
            }
        }
        else
        {
            StartCoroutine(PurchaseKeySkin());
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
                FindObjectOfType<GameManager>().UpdateUserMoney();
                isNetwork = false;
            }
            else
            {
                StartCoroutine(IGetUserData());
            }
        }
        else
        {
            StartCoroutine(IGetUserData());
        }
    }
}
