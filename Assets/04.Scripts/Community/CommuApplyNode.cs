using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class CommuApplyNode : MonoBehaviour
{
    [Header("Button Params")]
    public UIButton infoBtn;
    public UIButton acceptBtn;
    public UIButton reffuseBtn;

    [Header("Cloth Info GUI Params")]
    public Image headSkinClothImg;
    public Image bodySkinClothImg;
    public Image legSkinClothImg;

    public Image eyesClothImg;
    public Image lipClothImg;

    public Image hairClothImg;
    public Image shirtClothImg;
    public Image pantsClothImg;
    public Image shoesClothImg;

    public Image glassesClothImg;
    public Image earingClothImg;
    public Image paintingClothImg;
    public Image effectClothImg;

    [Header("Info GUI Params")]
    public TextMeshProUGUI nicknameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI introduceText;

    internal int applyId = -1;
    internal int userNo = -1;
    internal int churchNo = -1;

    internal CommuApplyList parentClass;

    void Start()
    {
        infoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("RankUserData");
            if (popup == null)
                return;

            RankUserData rud = popup.GetComponent<RankUserData>();
            if (rud == null)
                return;

            rud.nickName = nicknameText.text;
            popup.Show();
        });

        acceptBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IAcceptApply());
        });

        reffuseBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IReffuseApply());
        });
    }

    IEnumerator IAcceptApply()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", userNo);
        form.AddField("Input_ChurchNo", churchNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.AcceptApplyUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                parentClass.myCommunity.curMember++;
                parentClass.DelegateInitApplyListCo();
                FindObjectOfType<MyCommunity>().DelegateGetMemberDateCo();

                string title = "공동체 가입승인 알림";
                string content = GlobalValue.userData.church + " 공동체에 가입하신 것을 환영합니다!";
                int sender = GlobalValue.userData.no;
                int[] receiver = new int[1];
                receiver[0] = userNo;
                FindObjectOfType<GlobalValue>().DelegateSendMail(title, content, sender, receiver);
                FindObjectOfType<GameManager>().NewAlarmConfirm();
            }
        }
    }

    IEnumerator IReffuseApply()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_ApplyId", applyId);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ReffuseApplyUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                parentClass.DelegateInitApplyListCo();
                FindObjectOfType<GameManager>().NewAlarmConfirm();
            }
        }
    }
}
