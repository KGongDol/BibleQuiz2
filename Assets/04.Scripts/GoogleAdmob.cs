using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using Doozy.Engine.UI;

public class GoogleAdmob : MonoBehaviour
{
    #region Test Unit ID
    // 배너
    private readonly string test_unitID = "ca-app-pub-3940256099942544/6300978111";
    private readonly string unitID = "ca-app-pub-8494428425915220/9918607600";
    // 앱 오프닝
    //private readonly string test_opening_unitID = "ca-app-pub-3940256099942544/9257395921";
    // 전면
    private readonly string test_full_unitID = "ca-app-pub-3940256099942544/1033173712";
    private readonly string full_unitID = "ca-app-pub-8494428425915220/8605525939";
    // 보상형
    internal readonly static string test_reward_unitID = "ca-app-pub-3940256099942544/5224354917";
    internal readonly static string reward_unitID = "ca-app-pub-8494428425915220/5148678410";
    // 보상형 전면
    internal readonly static string rewardFull_unitID = "ca-app-pub-8494428425915220/7180966883";
    // 네이티브
    //private readonly string test_native_unitID = "ca-app-pub-3940256099942544/2247696110";
    #endregion

    private readonly string test_deviceID = "5c420ddde25152c9";

    private BannerView banner;
    InterstitialAd frontAd;

    public AdPosition position;

    public static float bannerHeight = 0;

    [Header("배너광고에 맞춰 위치 조정될 여러 Footer들")]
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
        // 콜백함수는 함수 한 개만 실행할 경우 이렇게도 작성할 수 있다.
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

                // 스테이터스 확인
                var statusMap = initStatus.getAdapterStatusMap();

                foreach (var status in statusMap)
                {
                    Debug.Log($"{status.Key} : {status.Value}");
                }
            }
        );
    }

    #region 배너광고
    private void InitBannerAd()
    {
        string id = unitID; // Build 옵션에서 Development build에 체크했다면 test_unitID 아니면 unitID
        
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
            // 배너광고용 캔버스를 찾아서 Y의 스케일 구하기.
            GameObject bannerObj = GameObject.Find("SMART_BANNER(Clone)");

            if(bannerObj == null)
            {
                bannerObj = GameObject.Find("BANNER(Clone)");
            }

            RectTransform bannerCanvasRect = bannerObj.GetComponent<RectTransform>();
#endif
            // 일부 해상도의 경우 마스터캔버스의 스케일도 변경됨.
            RectTransform masterCanvas = GameObject.Find("MasterCanvas").GetComponent<RectTransform>();
            float masterScaleY = masterCanvas.localScale.y;

#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
            float scaleY = bannerCanvasRect.localScale.y * 100;
#else
            float scaleY = bannerCanvasRect.localScale.y;
#endif
            // 배너 높이의 스케일값을 곱하면 간단하게 해결!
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

    public void SetFooterUI() // 하단 광고배너에 따른 푸터 ui조절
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

#region 전면광고

    // 다음에 띄울 전면 광고를 미리 로드하기.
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
        string id = full_unitID;

        // Clean up the old ad before loading a new one.
        if (frontAd != null)
        {
            frontAd.Destroy();
            frontAd = null;
        }

        Debug.Log("Loading the interstitial ad.");

        AdRequest adRequest = new AdRequest.Builder().Build();
        //AdRequest adRequest = new AdRequest();
        InterstitialAd.Load(id, adRequest, (InterstitialAd ad, LoadAdError error)=>
        {
            // if error is not null, the load request failed.
            if(error != null || ad == null)
            {
                Debug.LogError("interstitial ad failed to load an ad " +
                    "with error : " + error);
                return;
            }

            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());

            frontAd = ad;

            ShowInterstitialAd();
        });
    }

    // 전면광고 표시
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

    // 전면광고 이벤트 수신
    private void RegisterEventHandler(InterstitialAd interstitialAd)
    {
        // Raised when the ad is estimated to have earned money. (수익 창출시)
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(string.Format("Interstitial ad paid {0} {1}.", adValue.Value, adValue.CurrencyCode));
        };

        // Raised when an impression is recorded for an ad. (광고 노출시)
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };

        // Raised when a click is recorded for an ad. (광고 클릭, 즉 전환을 의미하는 듯)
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

    // 보상형 광고 ( 광고하트풍선 & 하트상점에서 광고시청하고 무료로 하트 얻기 ) => HeartGenerator.cs 에서 정의

}
