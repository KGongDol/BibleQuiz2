using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;

public class MemberShortNode : MonoBehaviour
{
    internal int userNo;
    public TextMeshProUGUI noText;
    public TextMeshProUGUI nicknameText;
    public TextMeshProUGUI devotionText;
    public TextMeshProUGUI lastAccessText;
    
    // 추방버튼
    public UIButton banBtn;
    // 위임버튼
    public UIButton entrustBtn;

    internal int commuNo;
    internal string commuName;

    void Start()
    {
        banBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("BanMemberPopup");
            if(popup != null)
            {
                BanMember ban = popup.GetComponent<BanMember>();
                ban.userNo = userNo;
                ban.nickName = nicknameText.text;
                ban.commuNo = commuNo;
                ban.commuName = commuName;

                popup.Show();
            }
        });

        entrustBtn.OnClick.OnTrigger.Event.AddListener(() => 
        {
            UIPopup popup = UIPopup.GetPopup("ChangeLeaderPopup");
            if(popup != null)
            {
                ChangeLeader changeLeader = popup.GetComponent<ChangeLeader>();
                changeLeader.userNo = userNo;
                changeLeader.nickName = nicknameText.text;
                changeLeader.commuNo = commuNo;
                changeLeader.commuName = commuName;

                popup.Show();
            }
        });
    }
}
