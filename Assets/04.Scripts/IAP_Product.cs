using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;

public class IAP_Product : MonoBehaviour
{
    public ProductId productId;

    public GameObject msgPrefab;

    public UIButton buyBtn;
    public UIButton cancelBtn;
    public RectTransform containerRect;
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    private void Start()
    {
        buyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            IAPManager.Instance.PurchaseById(productId.ToString(), GetComponent<UIPopup>());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }
}
