using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using Doozy.Engine.UI;

public class GoogleAdmob : MonoBehaviour
{
    #region Test Unit ID
    // ���
    private readonly string test_unitID = "ca-app-pub-3940256099942544/6300978111";
    private readonly string unitID = "ca-app-pub-8494428425915220/9918607600";
    // �� ������
    //private readonly string test_opening_unitID = "ca-app-pub-3940256099942544/9257395921";
    // ����
    private readonly string test_full_unitID = "ca-app-pub-3940256099942544/1033173712";
    private readonly string full_unitID = "ca-app-pub-8494428425915220/8605525939";
    // ������
    internal readonly static string test_reward_unitID = "ca-app-pub-3940256099942544/5224354917";
    internal readonly static string reward_unitID = "ca-app-pub-8494428425915220/5148678410";
    // ������ ����
    internal readonly static string rewardFull_unitID = "ca-app-pub-8494428425915220/7180966883";
    // ����Ƽ��
    //private readonly string test_native_unitID = "ca-app-pub-3940256099942544/2247696110";
    #endregion

    private readonly string test_deviceID = "5c420ddde25152c9";

    private BannerView banner;
    InterstitialAd frontAd;

    public AdPosition position;

    public static float bannerHeight = 0;

    [Header("��ʱ����� ���� ��ġ ������ ���� Footer��")]
    public RectTransform[] footerRects;

    private static GoogleAdmob instance = null;

    public static GoogleAdmob Instance
    {
        get
        {
            if (instance == null)
                return null;

            return instance;
        }
    }

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // �ݹ��Լ��� �Լ� �� ���� ������ ��� �̷��Ե� �ۼ��� �� �ִ�.
        //MobileAds.Initialize( (initStatus) => InitAd() );
    }

    public void InitAdSystem()
    {
        Debug.LogWarning("AdmobSetting...");

        MobileAds.Initialize(
            (initStatus) =>
            {
                Debug.LogWarning("AdmobSetting!!");

                RequestConfiguration requestConfiguration = new RequestConfiguration();
                //requestConfiguration.TestDeviceIds.Add("5c420ddde25152c9");
                MobileAds.SetRequestConfiguration(requestConfiguration);

                if (!GlobalValue.userData.removeAd)
                    InitBannerAd();
                else
                    bannerHeight = 0;

                // �������ͽ� Ȯ��
                var statusMap = initStatus.getAdapterStatusMap();

                foreach (var status in statusMap)
                {
                    Debug.Log($"{status.Key} : {status.Value}");
                }
            }
        );
    }

    #region ��ʱ���
    private void InitBannerAd()
    {
        string id = unitID; // Build �ɼǿ��� Development build�� üũ�ߴٸ� test_unitID �ƴϸ� unitID
        
        if (banner != null)
        {
            DestroyBannerAd();
        }

        banner = new BannerView(id, AdSize.SmartBanner, position);
        banner.OnBannerAdLoaded += () =>
        {
#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
            RectTransform bannerCanvasRect = new RectTransform();
            Canvas[] canvases = FindObjectsOfType<Canvas>();
            if(canvases.Length > 0)
            {
                for(int i =0; i< canvases.Length; i++)
                {
                    if (canvases[i].name =="Canvas")
                    {
                        bannerCanvasRect = canvases[i].GetComponent<RectTransform>();
                    }
                }
            }
#else
            // ��ʱ����� ĵ������ ã�Ƽ� Y�� ������ ���ϱ�.
            GameObject bannerObj = GameObject.Find("SMART_BANNER(Clone)");

            if(bannerObj == null)
            {
                bannerObj = GameObject.Find("BANNER(Clone)");
            }

            RectTransform bannerCanvasRect = bannerObj.GetComponent<RectTransform>();
#endif
            // �Ϻ� �ػ��� ��� ������ĵ������ �����ϵ� �����.
            RectTransform masterCanvas = GameObject.Find("MasterCanvas").GetComponent<RectTransform>();
            float masterScaleY = masterCanvas.localScale.y;

#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
            float scaleY = bannerCanvasRect.localScale.y * 100;
#else
            float scaleY = bannerCanvasRect.localScale.y;
#endif
            // ��� ������ �����ϰ��� ���ϸ� �����ϰ� �ذ�!
            bannerHeight = banner.GetHeightInPixels() * scaleY / masterScaleY;
            SetFooterUI();
            Debug.LogWarning("Banner Load Success!!");
        };

        banner.OnBannerAdLoadFailed += (cause) =>
        {
            Invoke("LoadBannerAd",1.0f);
            Debug.LogError(cause);
            //InitBannerAd();
        };

        LoadBannerAd();
    }

    public void LoadBannerAd()
    {
        AdRequest adRequest = new AdRequest.Builder().Build();
        //AdRequest adRequest = new AdRequest();
        banner.LoadAd(adRequest);
    }

    public void SetFooterUI() // �ϴ� ������ʿ� ���� Ǫ�� ui����
    {
        for(int i =0; i< footerRects.Length; i++)
        { 
            footerRects[i].anchoredPosition = new Vector2(footerRects[i].anchoredPosition.x, bannerHeight);
        }
    }

    public void ToggleBannerAd(bool active)
    {
        if (active)
        {
            banner.Show();
        }
        else
        {
            banner.Hide();
        }
    }

    public void DestroyBannerAd()
    {
        Debug.LogWarning("Destory Banner!!!!");
        banner.Destroy();
    }
#endregion

#region ���鱤��

    // ������ ��� ���� ������ �̸� �ε��ϱ�.
    private void RegisterReloadHandler(InterstitialAd interstitialAd)
    {
        // Raised when the ad closed full screen content.
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial Ad full screen content closed.");

            // Reload the ad so that we can show another as soon as possible.
            LoadFrontAd();
        };

        // Raised when the ad failed to open full screen content.
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                "with error : " + error);

            // Reload the ad so that we can show another as soon as possible.
            LoadFrontAd();
        };
    }

    // 전면광고 로드
    public void LoadFrontAd()
    {
        // 광고 제거 구매 계정은 전면광고 미노출
        if (GlobalValue.userData.removeAd) return;

        string id = full_unitID;

        // Clean up the old ad before loading a new one.
        if (frontAd != null)
        {
            frontAd.Destroy();
            frontAd = null;
        }

        Debug.Log("Loading the interstitial ad.");

        AdRequest adRequest = new AdRequest.Builder().Build();
        InterstitialAd.Load(id, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("interstitial ad failed to load an ad with error : " + error);
                return;
            }

            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());

            frontAd = ad;
            RegisterReloadHandler(frontAd);
            ShowInterstitialAd();
        });
    }

    // ���鱤�� ǥ��
    public void ShowInterstitialAd()
    {
        if(frontAd != null && frontAd.CanShowAd())
        {
            Debug.Log("Showing interstitial ad.");
            frontAd.Show();
        }
        else
        {
            Debug.LogError("Interstitial ad is not ready yet.");
        }
    }

    // ���鱤�� �̺�Ʈ ����
    private void RegisterEventHandler(InterstitialAd interstitialAd)
    {
        // Raised when the ad is estimated to have earned money. (���� â���)
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(string.Format("Interstitial ad paid {0} {1}.", adValue.Value, adValue.CurrencyCode));
        };

        // Raised when an impression is recorded for an ad. (���� �����)
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };

        // Raised when a click is recorded for an ad. (���� Ŭ��, �� ��ȯ�� �ǹ��ϴ� ��)
        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked");
        };

        // Raised when an ad opened full screen content.
        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opended.");
        };

        // Raised when the ad closed full screen content.
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content screen.");
        };

        // Raised when the ad failed to open full screen content.
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                "with error : " + error);
        };
    }

    public void DestroyInterstitialAd()
    {
        frontAd.Destroy();
    }
#endregion

    // ������ ���� ( ������Ʈǳ�� & ��Ʈ�������� ������û�ϰ� ����� ��Ʈ ��� ) => HeartGenerator.cs ���� ����

}
