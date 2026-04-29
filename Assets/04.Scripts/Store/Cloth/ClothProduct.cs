using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class ClothProduct : MonoBehaviour
{
    public UIButton productBtn;
    public Image clothImg;
    public Image paymentImg;
    public TextMeshProUGUI priceText;
    internal Item item;
    public GameObject soldOutObj;
    public Sprite[] paymentSprite;
    public Transform productTr;

    public GameObject headImg;
    public GameObject bodyImg;
    public GameObject legImg;

    internal List<GameObject> effectList = new List<GameObject>();
    private void OnDestroy()
    {
        if (clothImg.sprite != null)
            Addressables.Release(clothImg.sprite);

        for(int i =0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
        }
    }

    void Start()
    {
        productBtn = GetComponent<UIButton>();
        priceText.text = item.price.ToString("#,##0");
        paymentImg.sprite = paymentSprite[(int)item.payment];
        productBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 아이템 버튼 클릭시 미리보기 하고 장바구니에 담기
            ShelfView view = GameObject.Find("View - Cloth").GetComponent<ShelfView>();
            Store store = FindObjectOfType<Store>();

            bool isExist = false;

            // 카트 순회
            for(int i =0; i<view.clothCart.Count; i++)
            {
                // // 이미 한 번 클릭했던 상품이라면 선택한 목록에서 삭제
                if (view.clothCart[i].no == item.no)
                {
                    // 팝업 숨기기
                    //if (store.clothBuyPopup != null)
                    //{
                    //    // 있다면 숨기기 (숨기면 자동 삭제)
                    //    store.clothBuyPopup.Hide();
                    //    store.clothBuyPopup = null;
                    //}
                    isExist = true;
                    
                    view.DeleteCartList(view.clothCart[i]);
                    view.clothCart.RemoveAt(i);
                    view.CalculationCartTotal();

                    //if (view.clothCart.Count <= 0)
                    //    StartCoroutine(view.payGroup.IPlayAnimOff());
                }
                // 기존의 선택한 목록중 같은 카테고리가 있다면...
                else if (view.clothCart[i].itemType == item.itemType 
                || (view.clothCart[i].itemType == ItemType.tightShirt && item.itemType == ItemType.shirt) 
                || (view.clothCart[i].itemType == ItemType.shirt && item.itemType == ItemType.tightShirt))
                {
                    isExist = true;
                    view.DeleteCartList(view.clothCart[i]);
                    view.AddCartList(item);
                    view.clothCart[i] = item;
                    view.CalculationCartTotal();
                }
            }

            if (isExist == false)
            {
                view.AddCartList(item);
                view.clothCart.Add(item);
                view.CalculationCartTotal();
            }

            view.RefreshClothPreviewImage();
        });
    }
}
