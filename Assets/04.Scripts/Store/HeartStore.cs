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
    public UIButton restoreBtn;   // iOS 구매 복원 버튼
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
            // 1. 먼저 원하는 닉네임이 있는지 확인부터...
            // 2. 원하는 닉네임있다면 -> 결제 버튼을 눌러서 -> 구매하기 원하는 닉네임을 입력하고 결제창을 띄움
            // 3. 닉네임을 입력하고 구매가 완료되면 결제 완료
            Instantiate(changeNicknamePopup, GameObject.Find("MasterCanvas").transform);
            GlobalValue.HapticVibration();
        });

#if UNITY_IOS
        if (restoreBtn != null)
        {
            restoreBtn.gameObject.SetActive(true);
            restoreBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                IAPManager.Instance.RestorePurchases();
                GlobalValue.HapticVibration();
            });
        }
#else
        if (restoreBtn != null)
            restoreBtn.gameObject.SetActive(false);
#endif
    }
}
