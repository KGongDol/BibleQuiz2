using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Security;
using UnityEngine.Networking;
using Doozy.Engine.UI;
using SimpleJSON;

public enum ProductId
{
    heartx100,
    heartx300,
    heartx500,
    remove_ad,
    change_nickname,
}
public class IAPManager : MonoBehaviour, IDetailedStoreListener
{
    private static IAPManager instance;

    public static IAPManager Instance
    {
        get
        {
            if (instance != null)
            {
                return instance;
            }

            instance = FindObjectOfType<IAPManager>();

            if (instance == null)
            {
                instance = new GameObject("IAP Manager").AddComponent<IAPManager>();
            }

            return instance;
        }
    }

    public const string productIDConsumable = "consumable";
    public const string productIDNonConsumable = "nonconsumable";
    public const string productIDSubscription = "subscription";

    //Android 상품 ID
    private const string _Android_ConsumableId = "com.studio.app.consumable.android";
    private const string _Android_NonconsumableId = "com.studio.app.nonconsumable.android";
    private const string _Android_SubscriptionId = "com.studio.app.subscription.android";


    private const string _Android_Heartx100 = "heartx100";
    private const string _Android_Heartx300 = "heartx300";
    private const string _Android_Heartx500 = "heartx500";
    private const string _Android_RemoveAd  = "remove_ad";
    private const string _Android_ChangeNickname  = "change_nickname";

    //iOS 상품 ID
    private const string _IOS_ConsumableId = "com.studio.app.consumable.ios";
    private const string _IOS_NonconsumableId = "com.studio.app.nonconsumable.ios";
    private const string _IOS_SubscriptionId = "com.studio.app.subscription.ios";

    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

    public GameObject msgPanel;

    UIPopup closePopup; // 구매가 완료되면 닫아줄 팝업

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        //DontDestroyOnLoad(gameObject);
        InitUnityIAP();
    }
    
    private void InitUnityIAP()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        builder.AddProduct(_Android_Heartx100, ProductType.Consumable, new StoreSpecificIds(){
            {_Android_Heartx100, GooglePlay.Name },
                        {_Android_Heartx100, AppleAppStore.Name}
        }
        );

        builder.AddProduct(_Android_Heartx300, ProductType.Consumable, new StoreSpecificIds(){
            {_Android_Heartx300, GooglePlay.Name },
                        {_Android_Heartx300, AppleAppStore.Name}
       }
       );

        builder.AddProduct(_Android_Heartx500, ProductType.Consumable, new StoreSpecificIds(){
            {_Android_Heartx500, GooglePlay.Name },
                        {_Android_Heartx500, AppleAppStore.Name}
       }
       );

        builder.AddProduct(_Android_RemoveAd, ProductType.NonConsumable, new StoreSpecificIds(){
            {_Android_RemoveAd, GooglePlay.Name },
                        {_Android_RemoveAd, AppleAppStore.Name}
       }
       );

        builder.AddProduct(_Android_ChangeNickname, ProductType.Consumable, new StoreSpecificIds(){
            {_Android_ChangeNickname, GooglePlay.Name },
                        {_Android_ChangeNickname, AppleAppStore.Name}
       }
      );
        UnityPurchasing.Initialize(this, builder);
    }
    private bool IsInitialized()
    {
        // Only say we are initialized if both the Purchasing references are set.
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // Overall Purchasing system, configured with products for this application.
        m_StoreController = controller;
        // Store specific subsystem, for accessing device-specific store features.
        m_StoreExtensionProvider = extensions;
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
    {
        if (closePopup != null)
            closePopup.Hide();

        bool validPurchase = true; // Presume valid for platforms with no R.V.

        // Unity IAP's validation logic is only included on these platforms.
#if UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX
        // Prepare the validator with the secrets we prepared in the Editor
        // obfuscation window.
        var validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);
        try
        {
            // On Google Play, result has a single product ID.
            // On Apple stores, receipts contain multiple products.
            var result = validator.Validate(purchaseEvent.purchasedProduct.receipt);
            // For informational purposes, we list the receipt(s)
            Debug.Log("Receipt is valid. Contents:");

            ProductId productType = (ProductId)Enum.Parse(typeof(ProductId), purchaseEvent.purchasedProduct.definition.id);

            string productId = ""; // 상품 id
            string receiptCode = ""; // 상품 코드
            int price = -1; // 상품 가격
            int platform = -1;
            foreach (IPurchaseReceipt productReceipt in result)
            {
                Debug.Log(productReceipt.productID);
                Debug.Log(productReceipt.purchaseDate);
                Debug.Log(productReceipt.transactionID);

                productId = productReceipt.productID;
                receiptCode = productReceipt.transactionID;
                price = (int)purchaseEvent.purchasedProduct.metadata.localizedPrice;

                if (Application.platform == RuntimePlatform.Android)
                    platform = 0;
                else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    platform = 1;
                else
                    platform = 2;

            }

            Debug.LogWarning("ProductId : " + productId);
            Debug.LogWarning("receiptCode : " + receiptCode);
            Debug.LogWarning("price : " + price);
            Debug.LogWarning("Platform : " + platform);

            switch (productType)
            {
                case ProductId.heartx100:
                    OnPurchase_Heart100_Success(productId, price, receiptCode, platform);
                    break;
                case ProductId.heartx300:
                    OnPurchase_Heart300_Success(productId, price, receiptCode, platform);
                    break;
                case ProductId.heartx500:
                    OnPurchase_Heart500_Success(productId, price, receiptCode, platform);
                    break;
                case ProductId.remove_ad:
                    OnPurchase_RemoveAd(productId, price, receiptCode, platform);
                    break;
                case ProductId.change_nickname:
                    StartCoroutine(IPurchaseChangeNickname(targetNickname));
                    StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
                    break;
            }
            FindObjectOfType<GlobalValue>().GetPaymentAmountDelegate();
        }
        catch (IAPSecurityException)
        {
            Debug.Log("Invalid receipt, not unlocking content");
            validPurchase = false;
        }
#endif

        if (validPurchase)
        {
            // Unlock the appropriate content here.
        }

        return PurchaseProcessingResult.Complete;
    }

    public void PurchaseById(string productId, UIPopup popup)
    {
        closePopup = popup;

        if(GlobalValue.userData.paymentAmount >= GlobalValue.paymentLimit)
        {
            // 쿠폰이 모두 소진된 상태
            WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
            wm.message = "결제한도 초과 [월 10만원]";
            return;
        }
        
        if (IsInitialized())
        {
            var product = m_StoreController.products.WithID(productId);

            if (product != null && product.availableToPurchase)
            {
                // 스토어 결제창 띄우기
                m_StoreController.InitiatePurchase(product);
            }
        }
    }

    public void DelegateOverlapCo(string targetNickname)
    {
        StartCoroutine(ICheckOverlapNickname(targetNickname));
    }

    string targetNickname;
    // 닉네임 변경 구매, 닉네임 중복확인 먼저
    public void PurchaseChangeNickname(string targetNickname)
    {
        this.targetNickname = targetNickname.Trim();
        if(IsInitialized())
        {
            var product = m_StoreController.products.WithID(ProductId.change_nickname.ToString());

            if(product != null && product.availableToPurchase)
            {
                // 스토어 결제창 띄우기
                m_StoreController.InitiatePurchase(product);
            }
        }
    }

    #region 구매 완료시 호출함수

    public void OnPurchase_Heart100_Success(string productId, int price, string receiptCode, int platform) // 하트 100개 구입을 성공했을 때 호출되는 함수.
    {
        // 구매 완료 후 하트 이펙트 발생
        StartCoroutine(IPurchaseHeart(100));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_Heart300_Success(string productId, int price, string receiptCode, int platform) // 하트 100개 구입을 성공했을 때 호출되는 함수.
    {
        // 구매 완료 후 하트 이펙트 발생
        StartCoroutine(IPurchaseHeart(350));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_Heart500_Success(string productId, int price, string receiptCode, int platform) // 하트 100개 구입을 성공했을 때 호출되는 함수.
    {
        // 구매 완료 후 하트 이펙트 발생
        StartCoroutine(IPurchaseHeart(600));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_RemoveAd(string productId, int price, string receiptCode, int platform)
    {
        StartCoroutine(IPurchaseRemoveAd());
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }


    // 구입한 하트 DB업데이트
    IEnumerator IPurchaseHeart(int heartValue)
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_Id", GlobalValue.userData.id);
        form.AddField("Input_No", GlobalValue.userData.no);
        form.AddField("Input_Heart", heartValue);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.PurchaseHeartUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                FindObjectOfType<Store>().AdBalloonParticleEffect(heartValue);
                // 구매완료 및 타이틀 화면에서부터 다시 시작 팝업 띄우기
                //GetComponent<UIPopup>().Hide();
            }
            else
            {
                StartCoroutine(IPurchaseHeart(heartValue));
            }
        }
        else
        {
            StartCoroutine(IPurchaseHeart(heartValue));
        }
    }

    // 광고 제거 DB업데이트
    IEnumerator IPurchaseRemoveAd()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_Id", GlobalValue.userData.id);
        form.AddField("Input_No", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.PurchaseRemoveAdUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 구매완료 및 타이틀 화면에서부터 다시 시작 팝업 띄우기
                UIPopup popup = UIPopup.GetPopup("RemoveAdConfirm");
                popup.Show();
                //GetComponent<UIPopup>().Hide();
            }
            else
            {
                StartCoroutine(IPurchaseRemoveAd());
            }
        }
        else
        {
            StartCoroutine(IPurchaseRemoveAd());
        }
    }

    // 닉네임 중복검사
    IEnumerator ICheckOverlapNickname(string nick)
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_Nick", nick.Trim());
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.checkOverlapNickUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("NickName already exist"))
            {
                // 중복되는 닉네임일 경우

                yield break;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // 사용가능한 닉네임일 경우
                PurchaseChangeNickname(nick);
                yield break;
            }
            else
            {
                yield break;
            }
        }
        yield break;
    }

    //// 닉네임 변경
    IEnumerator IPurchaseChangeNickname(string targetNickname)
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_Id", GlobalValue.userData.id);
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_NickName", targetNickname);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ModifyNicknameUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 닉네임 변경에 성공, 타이틀 화면으로 돌아가서 정보 다시 받아오기.
                UIPopup popup = UIPopup.GetPopup("ChangeNickname_Success");
                popup.Show();
            }
            else
            {
                // 닉네임이 중복되어 닉네임 변경 실패, 타이틀 화면으로 돌아가 닉네임 재설정하기.
                UIPopup popup = UIPopup.GetPopup("ChangeNickname_Failed");
                popup.Show();
            }
        }
    }

    IEnumerator IRegist_Receipt(string productId, int price, string receiptCode, int platform)
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);

        form.AddField("Input_ProductId", productId);
        form.AddField("Input_Price", price);
        form.AddField("Input_ReceiptCode", receiptCode);
        form.AddField("Input_Platform", platform);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RegistReceiptUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);
            if(sz.Contains("Success"))
            {

            }
            else
            {
                StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
            }
        }
        else
            StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }
    #endregion
}