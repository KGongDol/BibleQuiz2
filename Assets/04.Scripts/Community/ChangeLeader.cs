using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;

public class ChangeLeader : MonoBehaviour
{
    public TextMeshProUGUI guideText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    internal int userNo;
    internal string nickName;

    internal int commuNo;
    internal string commuName;
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }
    void Start()
    {
        guideText.text = "정말로 <color=green>" + nickName + "</color>님에게 <color=green>" + commuName + "</color> 공동체의 리더권한을 <color=red>위임</color>하시겠습니까?";

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IChangeLeader());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    IEnumerator IChangeLeader()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", userNo);
        form.AddField("Input_CommuNo", commuNo);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ChangeCommunityLeaderUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 멤버 정보 업데이트 하기
                ManageCommunity manageCommu = FindObjectOfType<ManageCommunity>();
                if (manageCommu != null)
                    manageCommu.DelegateGetMemberDataCo();

                MyCommunity myCommu = FindObjectOfType<MyCommunity>();
                if (myCommu)
                    myCommu.DelegateGetCommuDataCo();

                GetComponent<UIPopup>().Hide();
            }
        }
    }
}
