using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using Doozy.Engine.UI;
using SimpleJSON;

public class CreateCommunity : MonoBehaviour
{
    [Header("Mark Parmas")]
    public UIButton markPrevBtn;
    public UIButton markNextBtn;
    public Image markImg;

    [Header("Name Parmas")]
    public UIButton nameBtn;
    public TextMeshProUGUI nameText;

    [Header("Type Parmas")]
    public UIButton typePrevBtn;
    public UIButton typeNextBtn;
    public TextMeshProUGUI typeText;

    [Header("Condition Type Params")]
    public UIButton conditionTypePrevBtn;
    public UIButton conditionTypeNextBtn;
    public TextMeshProUGUI conditionTypeText;

    [Header("Introduce Parmas")]
    public RectTransform introduceRect;
    public UIButton introduceBtn;
    public TextMeshProUGUI introduceText;

    [Header("Button Parmas")]
    public UIButton okBtn;
    public UIButton cancelBtn;

    [Header("Heart Text")]
    public TextMeshProUGUI heartText;
    public TextMeshProUGUI priceText;

    Sprite[] markSprites;
    internal int markIdx = 0;
    internal CommuTypeKor typeKor = 0;
    internal bool conditionType = true;
    internal bool isNameCheck = false;
    bool isNetworking = false;

    public GameObject warningMsgPrefab;
    public RectTransform contentTr;
    public RectTransform contentRect;
    int createPrice = 400;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(contentRect, 0.8f);
    }

    void Start()
    {
        introduceRect.sizeDelta = new Vector2(contentTr.rect.width, introduceRect.sizeDelta.y);
        markSprites = FindObjectOfType<CommunityView>().markSprite;
        markImg.sprite = markSprites[markIdx];
        heartText.text = GlobalValue.userData.heart.ToString("#,##0");
        priceText.text = createPrice.ToString("#,##0");
        if (GlobalValue.userData.heart < createPrice)
        { 
            heartText.color = Color.red;
            priceText.color = Color.red;
            okBtn.Interactable = false;
        }
        else
        {
            priceText.color = Color.green;
            okBtn.Interactable = true;
        }

        if (conditionType == true)
        {
            conditionTypeText.text = LocalizationTable.Get("community.join.immediate");
        }
        else
        {
            conditionTypeText.text = LocalizationTable.Get("community.join.approval");
        }

        typeText.text = typeKor.ToString();

        nameBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("RegistCommunityNamePopup");
            if(popup != null)
            {
                RegistCommunityName registName = popup.GetComponent<RegistCommunityName>();
                registName.createCommu = this;

                popup.Show();
            }
        });

        introduceBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CommunityIntrodcePopup");
            if (popup != null)
            {
                CommunityIntroduce introPopup = popup.GetComponent<CommunityIntroduce>();
                introPopup.originalText = introduceText;
                introPopup.introduceField.text = introduceText.text;
                popup.Show(popup);
            }
        });

        markPrevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            markIdx--;
            if (markIdx < 0)
                markIdx = markSprites.Length - 1;

            markImg.sprite = markSprites[markIdx];
        });

        markNextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            markIdx++;
            if (markIdx >= markSprites.Length)
                markIdx = 0;

            markImg.sprite = markSprites[markIdx];
        });

        typePrevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            typeKor--;
            if (typeKor < 0)
                typeKor = (CommuTypeKor)((int)CommuType.Total - 1);
            typeText.text = typeKor.ToString();
        });

        typeNextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            typeKor++;
            if ((int)typeKor > (int)(CommuType.Total - 1))
                typeKor = 0;

            typeText.text = typeKor.ToString();
        });

        conditionTypePrevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            conditionType = !conditionType;
            if (conditionType == true)
            {
                conditionTypeText.text = LocalizationTable.Get("community.join.immediate");
            }
            else
            {
                conditionTypeText.text = LocalizationTable.Get("community.join.approval");
            }
        });

        conditionTypeNextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            conditionType = !conditionType;
            if (conditionType == true)
            {
                conditionTypeText.text = LocalizationTable.Get("community.join.immediate");
            }
            else
            {
                conditionTypeText.text = LocalizationTable.Get("community.join.approval");
            }
        });

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(RegistCommunity());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    private void Update()
    {
        if (isNameCheck && !isNetworking)
            okBtn.Interactable = true;
        else
            okBtn.Interactable = false;
    }

    IEnumerator RegistCommunity()
    {
        if (isNameCheck == false)
            yield break;

        if (GlobalValue.userData.heart < createPrice)
            yield break;

        isNetworking = true;
        WWWForm form = new WWWForm();

        // 만드는사람
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Price", createPrice);
        // 마크
        form.AddField("Input_Mark", markIdx);

        // 이름 (가서 검사하기)
        form.AddField("Input_CommuName", nameText.text);

        // 타입
        form.AddField("Input_CommuType", ((CommuType)typeKor).ToString());

        // 가입 유형
        int conditionIndex = 0;
        if (conditionType)
            conditionIndex = 1;
        else
            conditionIndex = 0;
        form.AddField("Input_ConditionType", conditionIndex);

        // 소개
        form.AddField("Input_Introduce", introduceText.text);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.CreateCommunityUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 내 정보 받아오기 ( 공동체 업데이트, 재화 업데이트 )
                StartCoroutine(IGetUserData());
            }
            else if(sz.Contains("OverlapName"))
            {
                // 중복
                Instantiate(warningMsgPrefab, transform).GetComponent<WarningMessageFade>().warningMsg.text = "죄송합니다. 이미 해당하는 이름의 공동체가 있습니다. 이름을 다시 지정해주세요.";
                isNetworking = false;
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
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

                GlobalValue.userData.nickName   = N["data"]["nickname"];
                GlobalValue.userData.talent     = N["data"]["talent"];
                GlobalValue.userData.heart      = N["data"]["heart"];
                GlobalValue.userData.church     = N["data"]["church"];
                GlobalValue.userData.churchNo   = N["data"]["churchNo"].AsInt;
            }

            // 내 공동체 & 메인메뉴 재화 업데이트
            GameManager.Instance.churchTxt.text = GlobalValue.userData.church;
            GlobalValue.NotifyCurrencyUpdated();

            // 내 커뮤니티로 넘어가기
            CommunityView tempView = FindObjectOfType<CommunityView>();
            tempView.myCommunityView.Show();
            tempView.myCommuBtn.Interactable = true;

            // 현재 팝업 닫기
            GetComponent<UIPopup>().Hide();
        }
    }
}
