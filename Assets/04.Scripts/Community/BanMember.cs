using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;


public class BanMember : MonoBehaviour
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
        guideText.text = "정말로 <color=green>" + nickName + "</color>님을 <color=green>" + commuName + "</color> 공동체에서 <color=red>추방</color>하시겠습니까?";

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IBanMember());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    IEnumerator IBanMember()
    {
        // 추후 가입 24시간 이내 추방 불가 조건 추가
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", userNo);
        form.AddField("Input_CommuNo", commuNo);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.BanMemberUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 멤버 정보 업데이트 하기
                ManageCommunity manageCommu = FindObjectOfType<ManageCommunity>();
                if (manageCommu != null)
                    manageCommu.DelegateGetMemberDataCo();

                MyCommunity myCommu = FindObjectOfType<MyCommunity>();
                if (myCommu)
                    myCommu.DelegateGetCommuDataCo();

                // 메일 보내기
                string title = "공동체 추방 알림";
                string content = "유감스럽게도 "+ commuName + " 공동체에서 더 이상 함께할 수 없게 되었습니다. " + nickName +"님의 앞 길에 좋은 일만 가득하길 바랍니다.";
                int sender = GlobalValue.userData.no;     // 리더
                int[] receiver = new int[1];   // 추방당한 이
                receiver[0] = userNo;
                FindObjectOfType<GlobalValue>().DelegateSendMail(title, content, sender, receiver);

                GetComponent<UIPopup>().Hide();
            }
        }
    }
}
