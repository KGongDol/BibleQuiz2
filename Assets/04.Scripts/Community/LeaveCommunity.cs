using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;

public class LeaveCommunity : MonoBehaviour
{
    public TextMeshProUGUI guideText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    internal int commuNo;
    internal string commuName;

    internal MyCommunity myCommu;
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }
    void Start()
    {
        guideText.text = "정말로 <color=red>" + commuName + "</color> 공동체를 떠나시겠습니까?";

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            myCommu.DelegateLeaveCommuCo();
            GetComponent<UIPopup>().Hide();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }
}
