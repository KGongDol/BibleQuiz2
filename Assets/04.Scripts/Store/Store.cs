using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.Networking;
using AssetKits.ParticleImage;

public class Store : MonoBehaviour
{
    public UIButton backBtn;

    [Header("Player Profile")]
    public TextMeshProUGUI nicknameText;
    public TextMeshProUGUI commuNameText;
    public TextMeshProUGUI levelText;
    public Image expGaugeImg;

    public Image headSkinImg;
    public Image bodySkinImg;

    public Image hairImg;
    public Image shirtImg;

    public Image eyeImg;
    public Image lipImg;

    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;




    [Header("Category Buttons")]
    public UIButton clothBtn;
    public UIButton themeBtn;
    public UIButton friendBtn;
    public UIButton heartBtn;
    public UIButton profileBtn;

    [Header("Category UIView")]
    public UIView clothView;
    public UIView themeView;
    public UIView friendView;
    public UIView profileView;

    [Header("Button State Images")]
    public Image clothOnOffImg;
    public Image themeOnOffImg;
    public Image friendOnOffImg;
    public Image heartOnOffImg;
    public Image profileOnOffImg;

    [Header("Button Sprites")]
    public Sprite[] clothOnOffSprites;
    public Sprite[] themeOnOffSprites;
    public Sprite[] friendOnOffSprites;
    public Sprite[] heartOnOffSprites;
    public Sprite[] profileOnOffSprites;

    [Header("Shelves")]
    public Transform[] shelves;
    public TextMeshProUGUI talentText;
    public TextMeshProUGUI heartText;
    public Transform userHeartImgTr;

    public Doozy.Engine.Nody.GraphController storeGraphCtrl;

    public GameObject heartEffectPrefab;
    public GameObject heart100EffectPrefab;


    private void OnEnable()
    {
        SetPlayerProfile();

        clothOnOffImg.sprite = clothOnOffSprites[1];

        themeOnOffImg.sprite = themeOnOffSprites[0];

        friendOnOffImg.sprite = friendOnOffSprites[0];

        heartOnOffImg.sprite = heartOnOffSprites[0];

        profileOnOffImg.sprite = profileOnOffSprites[0];

        // view의 인스펙터뷰에서 시작설정을 hide로 해놓고 여기서 Show를 해줘도 이 함수보다 view의 hide가 늦게 호출되기 때문에 숨겨진다.
        // 따라서 뒤늦게 Show를 해주도록 한다.
        //view.Visibility = VisibilityState.NotVisible;
        //view.Show();

        talentText.text = GlobalValue.userData.talent.ToString("#,##0");
        heartText.text  = GlobalValue.userData.heart.ToString("#,##0");

        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.Store));

        storeGraphCtrl.GoToNodeByName("Cloth");

        if (!GlobalValue.userData.removeAd)
#if !UNITY_IOS
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
#else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
#endif
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    private void Start()
    {
        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayLobbyBGM();
        });

        clothBtn.OnClick.OnTrigger.Event.AddListener(() => {
            clothOnOffImg.sprite = clothOnOffSprites[1];

            themeOnOffImg.sprite = themeOnOffSprites[0];

            friendOnOffImg.sprite = friendOnOffSprites[0];

            heartOnOffImg.sprite = heartOnOffSprites[0];

            profileOnOffImg.sprite = profileOnOffSprites[0];

            //view.Visibility = VisibilityState.NotVisible;
            //view.Show();
        });

        themeBtn.OnClick.OnTrigger.Event.AddListener(() => {
            clothOnOffImg.sprite = clothOnOffSprites[0];

            themeOnOffImg.sprite = themeOnOffSprites[1];

            friendOnOffImg.sprite = friendOnOffSprites[0];

            heartOnOffImg.sprite = heartOnOffSprites[0];

            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        friendBtn.OnClick.OnTrigger.Event.AddListener(() => {
            clothOnOffImg.sprite = clothOnOffSprites[0];

            themeOnOffImg.sprite = themeOnOffSprites[0];

            friendOnOffImg.sprite = friendOnOffSprites[1];

            heartOnOffImg.sprite = heartOnOffSprites[0];

            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        heartBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            clothOnOffImg.sprite = clothOnOffSprites[0];

            themeOnOffImg.sprite = themeOnOffSprites[0];

            friendOnOffImg.sprite = friendOnOffSprites[0];

            heartOnOffImg.sprite = heartOnOffSprites[1];

            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        profileBtn.OnClick.OnTrigger.Event.AddListener(() => {
            clothOnOffImg.sprite = clothOnOffSprites[0];

            themeOnOffImg.sprite = themeOnOffSprites[0];

            friendOnOffImg.sprite = friendOnOffSprites[0];

            heartOnOffImg.sprite = heartOnOffSprites[0];

            profileOnOffImg.sprite = profileOnOffSprites[1];
        });
    }
    
    public void SetPlayerProfile()
    {
        nicknameText.text = GlobalValue.userData.nickName;
        levelText.text = GlobalValue.userData.level.ToString();
        expGaugeImg.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]);
        commuNameText.text = GlobalValue.userData.church;
    }

    // 아이템 구매 후 유저 재화 업데이트
    public void RefreshUI()
    {
        talentText.text = GlobalValue.userData.talent.ToString("#,##0");
        heartText.text = GlobalValue.userData.heart.ToString("#,##0");
    }

    public void HeartIncreaseEffect()
    {
        string temp = heartText.text.Replace(",", "");
        int prevValue = int.Parse(temp);
        prevValue++;
        heartText.text = prevValue.ToString("#,##0");
        SoundManager.instance.PlaySFXSound(SFX.heart);
        GlobalValue.HapticVibration();
    }

    public void Heart100IncreaseEffect()
    {
        string temp = heartText.text.Replace(",", "");
        int prevValue = int.Parse(temp);
        prevValue += 100;
        heartText.text = prevValue.ToString("#,##0");
        SoundManager.instance.PlaySFXSound(SFX.heart);

        GlobalValue.HapticVibration();
    }

    IEnumerator IGetUserData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = SimpleJSON.JSON.Parse(sz);
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.talent = N["data"]["talent"];
            }
            else
                IGetUserData();

            GlobalValue.NotifyCurrencyUpdated();
        }
        else
            IGetUserData();
    }

    public void AdBalloonParticleEffect(int value)
    {
        int under100 = value % 100;
        int upper100 = value / 100;

        if(under100 == 0 && upper100 > 0)
        {
            under100 = 100;
            upper100 -= 1;
        }

        // 하트 이펙트 먼저 -> 이펙트 끝나면 유저 정보 가져오기
        if (under100 > 0)
        {
            ParticleImage particle = Instantiate(heartEffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, under100);

            // Attract는 상점의 하트란
            if (userHeartImgTr != null)
            {
                particle.attractorTarget = userHeartImgTr;
            }
            particle.onFirstParticleFinished.AddListener(() =>
            {
                userHeartImgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });
            particle.onAnyParticleFinished.AddListener(() =>
            {
                HeartIncreaseEffect();
            });
            particle.onLastParticleFinished.AddListener(() =>
            {
                // 내 정보 가져오기는 이펙트가 모두 끝나면...
                StartCoroutine(IGetUserData());
                userHeartImgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });
            particle.onParticleStop.AddListener(() =>
            {
                Destroy(particle.gameObject);
            });

            particle.Play();

        }

        if (upper100 > 0)
        {
            ParticleImage particle100 = Instantiate(heart100EffectPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<ParticleImage>();
            particle100.SetBurst(0, 0, upper100);
            particle100.onFirstParticleFinished.AddListener(() =>
            {
                userHeartImgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });


            // 유저 하트 커졌다 작아졌다 하는거 연출
            // 유저 하트 숫자 올라가는 연출
            particle100.onAnyParticleFinished.AddListener(() =>
            {
                Heart100IncreaseEffect();
            });

            // 끝나면 하트 커졌다 작아졌다 하는 연출 정지
            // 끝나면 유저 하트 숫자 최종 업데이트


            particle100.onLastParticleFinished.AddListener(() =>
            {
                // 내 정보 가져오기는 이펙트가 모두 끝나면...
                StartCoroutine(IGetUserData());
                userHeartImgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });


            particle100.onParticleStop.AddListener(() =>
            {
                Destroy(particle100.gameObject);
            });

            particle100.Play();
        }
    }
}