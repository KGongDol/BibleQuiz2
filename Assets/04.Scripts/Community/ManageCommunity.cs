using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using Doozy.Engine.UI;
using SimpleJSON;
using System;

public class ManageCommunity : MonoBehaviour
{
    internal Community myCommunity;
    internal int markIdx;
    internal CommuTypeKor typeKor;
    internal bool conditionType;

    [Header("Mark Parmas")]
    public UIButton markPrevBtn;
    public UIButton markNextBtn;
    public Image markImg;

    [Header("Name Parmas")]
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
    public UIButton introduceBtn;
    public TextMeshProUGUI introduceText;

    [Header("Notice Parmas")]
    public UIButton noticeBtn;
    public TextMeshProUGUI noticeText;

    [Header("Button Parmas")]
    public UIButton okBtn;
    public UIButton cancelBtn;

    [Header("Member Params")]
    public Transform contentTr;
    public GameObject memberPrefab;
    public TextMeshProUGUI memberCountText;

    public UIButton dissolutionBtn;
    
    public GameObject backgroundObj;

    Sprite[] markSprites;

    public RectTransform containerRect;
    public RectTransform memberRect;
    float width;

    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }
    void Start()
    {
        //width = containerRect.rect.width;
        //introduceBtn.RectTransform.sizeDelta = new Vector2(width, introduceBtn.RectTransform.sizeDelta.y) * 0.8f;
        //noticeBtn.RectTransform.sizeDelta = new Vector2(width, noticeBtn.RectTransform.sizeDelta.y) * 0.8f;
        //memberRect.sizeDelta = new Vector2(width, memberRect.sizeDelta.y) * 0.8f;

        markSprites = FindObjectOfType<CommunityView>().markSprite;
        markImg.sprite = markSprites[markIdx];
        if (conditionType == true)
        {
            conditionTypeText.text = LocalizationTable.Get("community.join.immediate");
        }
        else
        {
            conditionTypeText.text = LocalizationTable.Get("community.join.approval");
        }

        typeText.text = typeKor.ToString();

        introduceBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CommunityIntrodcePopup");
            if(popup != null)
            {
                CommunityIntroduce introPopup = popup.GetComponent<CommunityIntroduce>();
                introPopup.originalText = introduceText;
                introPopup.introduceField.text = introduceText.text;
                popup.Show(popup);
            }
        });

        noticeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CommunityNoticePopup");
            if (popup != null)
            {
                CommunityIntroduce introPopup = popup.GetComponent<CommunityIntroduce>();
                introPopup.originalText = noticeText;
                introPopup.introduceField.text = noticeText.text;

                popup.Show(popup);
            }
        });

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IUpdateCommunityInfo()); 
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        markPrevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            markIdx--;
            if (markIdx < 0)
                markIdx = markSprites.Length-1;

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
            if ((int)typeKor > (int)(CommuType.Total-1))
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

        dissolutionBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("DissolveCommunityPopup");
            if(popup != null)
            {
                DissolveCommunity dissolve = popup.GetComponent<DissolveCommunity>();
                dissolve.parentPopup = GetComponent<UIPopup>();
                dissolve.commuNo = myCommunity.no;
                dissolve.commuName = myCommunity.name;

                popup.Show();
            }
        });

        StartCoroutine(IGetCommunityMemberData());

        //backgroundObj.GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
    }

    IEnumerator IUpdateCommunityInfo()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", myCommunity.no);
        // 마크 변경
        form.AddField("Input_MarkNo", markIdx);
        // 타입 변경
        form.AddField("Input_CommuType", ((CommuType)typeKor).ToString());

        // 가입 유형 변경
        int conditionIdx = 0;
        if (conditionType)
            conditionIdx = 1;
        else
            conditionIdx = 0;

        form.AddField("Input_ConditionType", conditionIdx);

        // 소개 변경
        form.AddField("Input_Introduce", introduceText.text);

        // 공지 변경
        form.AddField("Input_Notice", noticeText.text);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateCommunityUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                MyCommunity myCommu = FindObjectOfType<MyCommunity>();
                if (myCommu)
                    myCommu.DelegateGetCommuDataCo();
                GetComponent<UIPopup>().Hide();
            }
        }
    }

    public void DelegateGetMemberDataCo()
    {
        StartCoroutine(IGetCommunityMemberData());
    }

    public IEnumerator IGetCommunityMemberData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", myCommunity.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityMemberDataUrl, form);
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                int childCount = contentTr.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    Destroy(contentTr.GetChild(i).gameObject);
                }

                int index = 1;
                var N = JSON.Parse(sz);

                //float width = memberRect.GetComponent<RectTransform>().rect.width;
                foreach (var n in N["data"])
                {
                    if (myCommunity.leaderNo == n.Value["no"].AsInt)
                    {
                        continue;
                    }
                    MemberShortNode node = Instantiate(memberPrefab, contentTr).GetComponent<MemberShortNode>();
                    node.nicknameText.text = n.Value["nickname"];
                    node.noText.text = index.ToString();
                    node.devotionText.text = n.Value["Devotion"].AsInt.ToString("#,##0");

                    DateTime lastAccess = n.Value["LastAccess"];
                    DateTime today = DateTime.Now;
                    TimeSpan dayDif = today - lastAccess;

                    node.lastAccessText.text = dayDif.Days + "일 전";

                    node.userNo = n.Value["no"];
                    node.commuNo = myCommunity.no;
                    node.commuName = myCommunity.name;
                    //node.entrustBtn.RectTransform.sizeDelta = new Vector2(width, width) * 0.1f;
                    //node.banBtn.RectTransform.sizeDelta = new Vector2(width, width) * 0.1f;
                    index++;
                }
            }
        }
    }
}
