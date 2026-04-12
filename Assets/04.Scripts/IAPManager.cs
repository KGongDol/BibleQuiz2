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

    private const string _Android_Heartx100 = "heartx100";
    private const string _Android_Heartx300 = "heartx300";
    private const string _Android_Heartx500 = "heartx500";
    private const string _Android_RemoveAd  = "remove_ad";
    private const string _Android_ChangeNickname  = "change_nickname";

    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

    public GameObject msgPanel;

    UIPopup closePopup; // ���Ű� �Ϸ�Ǹ� �ݾ��� �˾�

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
        Debug.LogError("[IAP] Init failed: " + error);
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError("[IAP] Init failed: " + error + " / " + message);
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        Debug.LogError("[IAP] Purchase failed: " + product.definition.id + " / " + failureDescription.message);
        ShowPurchaseFailedMessage();
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.LogError("[IAP] Purchase failed: " + product.definition.id + " / " + failureReason);
        ShowPurchaseFailedMessage();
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

            string productId = ""; // ��ǰ id
            string receiptCode = ""; // ��ǰ �ڵ�
            int price = -1; // ��ǰ ����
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
            Debug.LogError("[IAP] Invalid receipt - purchase rejected");
            validPurchase = false;
            ShowPurchaseFailedMessage();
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
            // ������ ��� ������ ����
            WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
            wm.message = "�����ѵ� �ʰ� [�� 10����]";
            return;
        }
        
        if (IsInitialized())
        {
            var product = m_StoreController.products.WithID(productId);

            if (product != null && product.availableToPurchase)
            {
                // ����� ����â ����
                m_StoreController.InitiatePurchase(product);
            }
        }
    }

    public void DelegateOverlapCo(string targetNickname)
    {
        StartCoroutine(ICheckOverlapNickname(targetNickname));
    }

    string targetNickname;
    // �г��� ���� ����, �г��� �ߺ�Ȯ�� ����
    public void PurchaseChangeNickname(string targetNickname)
    {
        this.targetNickname = targetNickname.Trim();
        if(IsInitialized())
        {
            var product = m_StoreController.products.WithID(ProductId.change_nickname.ToString());

            if(product != null && product.availableToPurchase)
            {
                // ����� ����â ����
                m_StoreController.InitiatePurchase(product);
            }
        }
    }

    #region ���� �Ϸ�� ȣ���Լ�

    public void OnPurchase_Heart100_Success(string productId, int price, string receiptCode, int platform) // ��Ʈ 100�� ������ �������� �� ȣ��Ǵ� �Լ�.
    {
        // ���� �Ϸ� �� ��Ʈ ����Ʈ �߻�
        StartCoroutine(IPurchaseHeart(100));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_Heart300_Success(string productId, int price, string receiptCode, int platform) // ��Ʈ 100�� ������ �������� �� ȣ��Ǵ� �Լ�.
    {
        // ���� �Ϸ� �� ��Ʈ ����Ʈ �߻�
        StartCoroutine(IPurchaseHeart(350));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_Heart500_Success(string productId, int price, string receiptCode, int platform) // ��Ʈ 100�� ������ �������� �� ȣ��Ǵ� �Լ�.
    {
        // ���� �Ϸ� �� ��Ʈ ����Ʈ �߻�
        StartCoroutine(IPurchaseHeart(600));
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }

    public void OnPurchase_RemoveAd(string productId, int price, string receiptCode, int platform)
    {
        StartCoroutine(IPurchaseRemoveAd());
        StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform));
    }


    // ������ ��Ʈ DB������Ʈ
    IEnumerator IPurchaseHeart(int heartValue, int retry = 0)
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
            }
            else if (retry < 3)
            {
                yield return new WaitForSeconds(2f);
                StartCoroutine(IPurchaseHeart(heartValue, retry + 1));
            }
            else
            {
                Debug.LogError("[IAP] Heart grant failed after max retries");
                ShowPurchaseFailedMessage();
            }
        }
        else if (retry < 3)
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(IPurchaseHeart(heartValue, retry + 1));
        }
        else
        {
            Debug.LogError("[IAP] Heart grant network error after max retries: " + www.error);
            ShowPurchaseFailedMessage();
        }
    }

    // ���� ���� DB������Ʈ
    IEnumerator IPurchaseRemoveAd(int retry = 0)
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
                UIPopup popup = UIPopup.GetPopup("RemoveAdConfirm");
                popup.Show();
            }
            else if (retry < 3)
            {
                yield return new WaitForSeconds(2f);
                StartCoroutine(IPurchaseRemoveAd(retry + 1));
            }
            else
            {
                Debug.LogError("[IAP] RemoveAd grant failed after max retries");
                ShowPurchaseFailedMessage();
            }
        }
        else if (retry < 3)
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(IPurchaseRemoveAd(retry + 1));
        }
        else
        {
            Debug.LogError("[IAP] RemoveAd network error after max retries: " + www.error);
            ShowPurchaseFailedMessage();
        }
    }

    // �г��� �ߺ��˻�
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
                // �ߺ��Ǵ� �г����� ���

                yield break;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // ��밡���� �г����� ���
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

    //// �г��� ����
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
                // �г��� ���濡 ����, Ÿ��Ʋ ȭ������ ���ư��� ���� �ٽ� �޾ƿ���.
                UIPopup popup = UIPopup.GetPopup("ChangeNickname_Success");
                popup.Show();
            }
            else
            {
                // �г����� �ߺ��Ǿ� �г��� ���� ����, Ÿ��Ʋ ȭ������ ���ư� �г��� �缳���ϱ�.
                UIPopup popup = UIPopup.GetPopup("ChangeNickname_Failed");
                popup.Show();
            }
        }
    }

    // iOS 전용 구매 복원 (App Store 정책 필수)
    public void RestorePurchases()
    {
#if UNITY_IOS
        if (!IsInitialized())
        {
            Debug.LogWarning("[IAP] RestorePurchases: 초기화되지 않았습니다.");
            return;
        }

        var appleExtensions = m_StoreExtensionProvider.GetExtension<UnityEngine.Purchasing.IAppleExtensions>();
        appleExtensions.RestoreTransactions((result, error) =>
        {
            if (result)
                Debug.Log("[IAP] 구매 복원 완료");
            else
                Debug.LogWarning("[IAP] 구매 복원 실패: " + error);
        });
#endif
    }

    IEnumerator IRegist_Receipt(string productId, int price, string receiptCode, int platform, int retry = 0)
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_ProductId", productId);
        form.AddField("Input_Price", price);
        form.AddField("Input_ReceiptCode", receiptCode);
        form.AddField("Input_Platform", platform);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RegistReceiptUrl, form);
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);
            if (sz.Contains("Success"))
            {
                // receipt registered
            }
            else if (retry < 3)
            {
                yield return new WaitForSeconds(2f);
                StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform, retry + 1));
            }
            else
            {
                Debug.LogError("[IAP] Receipt registration failed after max retries: " + productId);
            }
        }
        else if (retry < 3)
        {
            yield return new WaitForSeconds(2f);
            StartCoroutine(IRegist_Receipt(productId, price, receiptCode, platform, retry + 1));
        }
        else
        {
            Debug.LogError("[IAP] Receipt registration network error after max retries: " + www.error);
        }
    }

    void ShowPurchaseFailedMessage()
    {
        if (msgPanel != null)
        {
            WarningMassege wm = Instantiate(msgPanel, GameObject.Find("PopupCanvas").transform).GetComponent<WarningMassege>();
            wm.message = "Purchase failed. Please try again.";
        }
    }
    #endregion
}