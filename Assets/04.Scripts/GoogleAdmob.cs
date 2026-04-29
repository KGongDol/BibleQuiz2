using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using Doozy.Engine.UI;

public class GoogleAdmob : MonoBehaviour
{
    #region Unit ID

#if UNITY_IOS
    // 배너 (iOS)
    private readonly string test_unitID      = "ca-app-pub-3940256099942544/2934735716";
    private readonly string unitID           = "ca-app-pub-8494428425915220/2889880654";
    // 전면 (iOS)
    private readonly string test_full_unitID = "ca-app-pub-3940256099942544/4411468910";
    private readonly string full_unitID      = "ca-app-pub-8494428425915220/4011390633";
    // 보상형 (iOS)
    internal readonly static string test_reward_unitID = "ca-app-pub-3940256099942544/1712485313";
    internal readonly static string reward_unitID      = "ca-app-pub-8494428425915220/7759063956";
    // 보상형 전면 (iOS)
    internal readonly static string rewardFull_unitID  = "ca-app-pub-8494428425915220/4475471246";
#else
    // 배너 (Android)
    private readonly string test_unitID      = "ca-app-pub-3940256099942544/6300978111";
    private readonly string unitID           = "ca-app-pub-8494428425915220/9918607600";
    // 전면 (Android)
    private readonly string test_full_unitID = "ca-app-pub-3940256099942544/1033173712";
    private readonly string full_unitID      = "ca-app-pub-8494428425915220/8605525939";
    // 보상형 (Android)
    internal readonly static string test_reward_unitID = "ca-app-pub-3940256099942544/5224354917";
    internal readonly static string reward_unitID      = "ca-app-pub-8494428425915220/5148678410";
    // 보상형 전면 (Android)
    internal readonly static string rewardFull_unitID  = "ca-app-pub-8494428425915220/7180966883";
#endif

    #endregion

    private readonly string test_deviceID = "5c420ddde25152c9";

    [Header("테스트 모드 (출시 전 반드시 false로 변경)")]
    public bool isTestMode = false;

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

                Debug.LogWarning($"[Admob] removeAd={GlobalValue.userData.removeAd} | isTestMode={isTestMode}");

                if (!GlobalValue.userData.removeAd)
                    InitBannerAd();
                else
                    bannerHeight = 0;

                // 스테이터스 확인
                var statusMap = initStatus.getAdapterStatusMap();

                foreach (var status in statusMap)
                {
                    Debug.LogWarning($"[Admob] Adapter: {status.Key} | State={status.Value.InitializationState} | Desc={status.Value.Description}");
                }
            }
        );
    }

    #region 배너광고
    private int bannerRetryCount = 0;
    private bool bannerTopOffsetApplied = false;

    private void InitBannerAd()
    {
        bannerRetryCount = 0;
        string id = isTestMode ? test_unitID : unitID;
        Debug.LogWarning($"[Admob] InitBannerAd | id={id}");

        if (banner != null)
        {
            DestroyBannerAd();
        }

#if UNITY_IOS
        banner = new BannerView(id, AdSize.SmartBanner, AdPosition.Top);
#else
        banner = new BannerView(id, AdSize.SmartBanner, position);
#endif
        banner.OnBannerAdLoaded += () =>
        {
            bannerRetryCount = 0;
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
#if UNITY_IOS
            // iOS: 최초 1회만 Background top에 배너 높이 적용 (갱신 시 중복 적용 방지)
            if (!bannerTopOffsetApplied)
            {
                bannerTopOffsetApplied = true;
                SafeAreaTopApplier.Instance?.AddTopBannerOffset(bannerHeight);
            }
#endif
            Debug.LogWarning("Banner Load Success!!");
        };

        banner.OnBannerAdLoadFailed += (cause) =>
        {
            bannerRetryCount++;
            float delay = Mathf.Min(Mathf.Pow(2f, bannerRetryCount), 60f); // 2s, 4s, 8s ... 최대 60s
            Invoke("LoadBannerAd", delay);
            Debug.LogWarning($"Banner load failed (retry {bannerRetryCount}, next in {delay}s): {cause}");
        };

        LoadBannerAd();
    }

    public void LoadBannerAd()
    {
        AdRequest adRequest = new AdRequest();
        banner.LoadAd(adRequest);
    }

    public void SetFooterUI() // 하단 광고배너에 따른 푸터 ui조절
    {
        float safeBottomOffset = 0f;
#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
        RectTransform masterCanvasRect = GameObject.Find("MasterCanvas").GetComponent<RectTransform>();
        if (masterCanvasRect != null && Screen.height > 0)
            safeBottomOffset = (Screen.safeArea.y / Screen.height) * masterCanvasRect.rect.height;
#endif

#if UNITY_IOS
        // iOS: 배너가 상단에 있으므로 푸터는 바닥에 딱 붙임
        for (int i = 0; i < footerRects.Length; i++)
            footerRects[i].anchoredPosition = new Vector2(footerRects[i].anchoredPosition.x, 0);
#else
        // Android: 배너가 하단에 있으므로 푸터는 배너 높이 + safe area만큼 올림
        for (int i = 0; i < footerRects.Length; i++)
            footerRects[i].anchoredPosition = new Vector2(footerRects[i].anchoredPosition.x, bannerHeight + safeBottomOffset);
#endif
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
        // 광고 제거 구매 계정은 전면광고 미노출
        if (GlobalValue.userData.removeAd) return;

        string id = isTestMode ? test_full_unitID : full_unitID;

        // Clean up the old ad before loading a new one.
        if (frontAd != null)
        {
            frontAd.Destroy();
            frontAd = null;
        }

        Debug.Log("Loading the interstitial ad.");

        AdRequest adRequest = new AdRequest();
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
