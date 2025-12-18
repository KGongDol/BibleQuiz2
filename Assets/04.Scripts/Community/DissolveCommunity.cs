using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;

public class DissolveCommunity : MonoBehaviour
{
    public TextMeshProUGUI guideText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    internal UIPopup parentPopup;

    internal int commuNo;
    internal string commuName;
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }
    void Start()
    {
        guideText.text = "정말로 <color=red>" + commuName + "</color> 공동체를 <color=red>해체</color>하시겠습니까?";

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IDissolutionCommunity());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    IEnumerator IDissolutionCommunity()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", commuNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.DissolutionCommunityUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                StartCoroutine(IGetUserData());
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

                GlobalValue.userData.nickName = N["data"]["nickname"];
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.church = N["data"]["church"];
                GlobalValue.userData.churchNo = N["data"]["churchNo"].AsInt;
            }
            // 내 정보 변경
            FindObjectOfType<GameManager>().churchTxt.text = GlobalValue.userData.church;

            // 커뮤니티 정보 다시 받기 AND 커뮤니티 찾기 페이지로 이동
            CommunityView tempView = FindObjectOfType<CommunityView>();
            tempView.searchView.Show();
            tempView.myCommunityView.Hide();
            tempView.myCommuBtn.Interactable = false;
            tempView.DelegateGetCommuDataCo();

            parentPopup.Hide();
            GetComponent<UIPopup>().Hide();
        }
    }
}
