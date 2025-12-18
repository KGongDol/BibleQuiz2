using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class HeartStore : MonoBehaviour
{
    public UIButton heart100Btn;
    public UIButton heart300Btn;
    public UIButton heart500Btn;

    public UIButton removeAdBtn;
    public UIButton changeNickBtn;
    public GameObject removeAdSoldOut;
    public GameObject changeNicknamePopup;
    void Start()
    {
        heart100Btn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CashProduct_Heart100");
            if (popup)
            {
                popup.Show();
                GlobalValue.HapticVibration();
            }
        });

        heart300Btn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CashProduct_Heart300");
            if (popup)
            {
                popup.Show();
                GlobalValue.HapticVibration();
            }
        });

        heart500Btn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CashProduct_Heart500");
            if (popup)
            {
                popup.Show();
                GlobalValue.HapticVibration();
            }
        });

        if (GlobalValue.userData.removeAd)
        { 
            removeAdBtn.Interactable = false;
            removeAdSoldOut.SetActive(true);
            GlobalValue.HapticVibration();
        }

        removeAdBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CashProduct_RemoveAd");
            if (popup)
            {
                popup.Show();
                GlobalValue.HapticVibration();
            }
        });

        changeNickBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 1. 우선 원하는 닉네임이 있는지 확인부터...
            // 2. 원하는 닉네임있다면 -> 변경 버튼을 누르면 -> 변경하기 원하는 닉네임을 저장하고 구매창이 뜸
            // 3. 닉네임을 변경하고 변경이 완료되면 구매 완료
            Instantiate(changeNicknamePopup, GameObject.Find("MasterCanvas").transform);
            GlobalValue.HapticVibration();
        });
    }
}
