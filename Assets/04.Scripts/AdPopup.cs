using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;
using GoogleMobileAds.Api;
using System;
using TMPro;

public class AdPopup : MonoBehaviour
{
    public UIButton okBtn;
    public UIButton cancelBtn;

    private RewardedAd _rewardedAd;
    internal AdBalloonCtrl adBalloon;

    public GameObject loading;

    public TextMeshProUGUI remainTimeText;
    public TextMeshProUGUI guideText;
    float remainTimer = 15.0f;
    bool timerStart = false;
    bool isLoadSuccess = false;
    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }

    void Start()
    {
        loading.SetActive(false);
        guideText.gameObject.SetActive(false);
        remainTimeText.gameObject.SetActive(false);

        // 일시정지
        GameManager.isPause = true;

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            okBtn.Interactable = false;
            // 리워드 광고 보기
            //LoadRewardedAd();

            // 보상형 전면 광고 보기
            LoadRewardedInterstitialAd();
            loading.SetActive(true);
            timerStart = true;
            remainTimeText.gameObject.SetActive(true);
            guideText.gameObject.SetActive(true);
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            cancelBtn.Interactable = false;
            // 닫기
            GetComponent<UIPopup>().Hide();
        });
    }

    void Update()
    {
        if (loading.activeSelf)
        {
            loading.transform.Rotate(new Vector3(0,0,360.0f * Time.unscaledDeltaTime));
        }

        if(timerStart && !isLoadSuccess)
        { 
            remainTimer -= Time.unscaledDeltaTime;
            remainTimeText.text = ((int)remainTimer).ToString() + "초";
        }

        if (remainTimer <= 0)
        {
            remainTimeText.gameObject.SetActive(false);
            Reward();
        }
    }

    void Reward()
    {
        if (adBalloon != null)
        {
            if (adBalloon.isNetworking == false)
            {
                FindObjectOfType<HeartGenerator>().GetHeartCoDelegate(adBalloon);
                SoundManager.instance.PlaySFXSound(SFX.pop);
            }
        }

        // 광고 닫기
        GetComponent<UIPopup>().Hide();
    }

    private void OnDestroy()
    {
        GameManager.isPause = false;
    }

    public void LoadRewardedAd()
    {
        // Clean up the old ad before loading a new one.
        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }

        Debug.Log("Loading the rewarded ad.");

        // create our request used to load the ad.
        var adRequest = new AdRequest();

        // send the request to load the ad.
        string rewardId = GoogleAdmob.Instance.isTestMode ? GoogleAdmob.test_reward_unitID : GoogleAdmob.reward_unitID;
        RewardedAd.Load(rewardId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            // if error is not null, the load request failed.
            if (error != null || ad == null)
            {
                Debug.LogError("Rewarded ad failed to load an ad " + "with error : " + error);
                //Invoke("LoadRewardedAd", 1.0f);
                return;
            }
            else
                isLoadSuccess = true;

            Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());

            _rewardedAd = ad;
            ShowRewardedAd();
        });
    }

    // 리워드 콜백으로 보상형 광고 표시
    public void ShowRewardedAd()
    {
        const string rewardMsg = "Rewarded ad rewarded the user. Type:{0}, amount:{1}.";

        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show((Reward reward) =>
            {
                // Todo : reward the user.
                Debug.Log(string.Format(rewardMsg, reward.Type, reward.Amount));
                Debug.Log("여기에 풍선 터뜨리고 하트주기");
                if(adBalloon != null)
                {
                    if (adBalloon.isNetworking == false)
                    {
                        FindObjectOfType<HeartGenerator>().GetHeartCoDelegate(adBalloon);
                        SoundManager.instance.PlaySFXSound(SFX.pop);
                    }
                }
                
                // 광고 닫기
                GetComponent<UIPopup>().Hide();
            });
        }
    }

    private void RegisterEventHandlers(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(string.Format("Rewarded ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad. (광고 노출시)
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
        };
    }

    private RewardedInterstitialAd _rewardedInterstitialAd;
    public void LoadRewardedInterstitialAd()
    {
        // Clean up the old ad before loading a new one.
        if (_rewardedInterstitialAd != null)
        {
            _rewardedInterstitialAd.Destroy();
            _rewardedInterstitialAd = null;
        }

        Debug.Log("Loading the rewarded interstitial ad.");

        // create our request used to load the ad.
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        // send the request to load the ad.
        string rewardFullId = GoogleAdmob.Instance.isTestMode ? GoogleAdmob.test_reward_unitID : GoogleAdmob.rewardFull_unitID;
        RewardedInterstitialAd.Load(rewardFullId, adRequest,
            (RewardedInterstitialAd ad, LoadAdError error) =>
            {
                // if error is not null, the load request failed.
                if (error != null || ad == null)
                {
                    Debug.LogError("rewarded interstitial ad failed to load an ad " +
                                   "with error : " + error);
                    //LoadRewardedInterstitialAd();
                    if(remainTimer > 4.0f)
                        Invoke("LoadRewardedInterstitialAd", 2.0f);

                    return;
                }
                else
                    isLoadSuccess = true;

                Debug.Log("Rewarded interstitial ad loaded with response : "
                          + ad.GetResponseInfo());

                _rewardedInterstitialAd = ad;

                //ad.OnAdFullScreenContentClosed += () =>
                //{
                //    GetComponent<UIPopup>().Hide();
                //};

                ShowRewardedInterstitialAd();
            });
    }

    public void ShowRewardedInterstitialAd()
    {
        const string rewardMsg =
            "Rewarded interstitial ad rewarded the user. Type: {0}, amount: {1}.";

        if (_rewardedInterstitialAd != null && _rewardedInterstitialAd.CanShowAd())
        {
            _rewardedInterstitialAd.Show((Reward reward) =>
            {
                // TODO: Reward the user.
                Debug.Log(String.Format(rewardMsg, reward.Type, reward.Amount));
                Debug.Log("여기에 풍선 터뜨리고 하트주기");
                if (adBalloon != null)
                {
                    if (adBalloon.isNetworking == false)
                    {
                        FindObjectOfType<HeartGenerator>().GetHeartCoDelegate(adBalloon);
                        SoundManager.instance.PlaySFXSound(SFX.pop);
                    }
                }

                // 광고 닫기
                GetComponent<UIPopup>().Hide();
            });
        }
    }
}
