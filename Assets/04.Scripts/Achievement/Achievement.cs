using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using Doozy.Engine.UI;
using TMPro;
using AssetKits.ParticleImage;

public enum AchieveType
{
    Level   = 0,
    Desk    = 1,    // 책상 보유수
    Theme   = 2,    // 테마 보유수
    Friend  = 3,    // 친구 보유수
    Cloth   = 4,    // 의상 보유수
    
    Quiz    = 5,    // 전체 푼 문제수 (전체, 세부) -> 세부 카테고리 이용하기
    MCL     = 6,    // 최대도전레벨

    Community = 7,  // 공동체 가입 여부

    // (일일 도전과제형)
    DailyPlayTime,         // 접속시간
    DailyQuiz,                     // 오늘 푼 무제 수
    DailyPass,                     // 오늘 퀴즈통과 횟수
}

public enum RewardType
{
    // Money
    Talent,
    Heart,

    //Desk
    Desk,
    
    // Cloth
    Hair,
    Shirt,
    Pants,
    Shoes,
    
    // Accessory
    Glasses,
    Earing,
    Painting,
    
    // Face
    Eye,
    Lip,

    // Theme
    Theme,
    // Friend
    Friend,
}

public class AchieveData
{
    internal int no;
    internal string content;

    internal AchieveType achievetype;
    internal int achieveGoal;

    internal RewardType rewardType;
    internal int rewardCount;

    internal int rewardId;

    internal bool isDaily; // false(0)이면 영구 true(1)이면 일일
}

public class Achievement : MonoBehaviour
{
    public UIButton dailyAchieveBtn; // 일일 도전과제
    public UIButton achievementBtn;  // 지속 도전과제

    public TextMeshProUGUI talentText;
    public TextMeshProUGUI heartText;

    public TextMeshProUGUI titleText;

    public Transform talentImgTr;
    public Transform heartImgTr;

    public UIButton progressBtn;
    public UIButton completedBtn;

    public GameObject achievePrefab;
    public Transform contentTr;

    public Sprite[] rewardSprites;
    internal bool isNetworking = false;
    internal bool selDaily = true;

    public ParticleImage particleGetTalent;
    public ParticleImage particleGetTalent100;
    public ParticleImage particleGetHeart;
    public ParticleImage particleGetHeart100;

    private void OnEnable()
    {
        InitProgressAchievePrefab(selDaily);
        completedBtn.gameObject.SetActive(false);
        progressBtn.gameObject.SetActive(false);

        talentText.text = GlobalValue.userData.talent.ToString("#,##0");
        heartText.text = GlobalValue.userData.heart.ToString("#,##0");

        if (!GlobalValue.userData.removeAd)
#if !UNITY_IOS
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
#else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
#endif
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    private void OnDisable()
    {
        GameManager.Instance.NewAlarmConfirm();
    }

    private void Start()
    {
        dailyAchieveBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selDaily = true;
            InitProgressAchievePrefab(selDaily);
            completedBtn.gameObject.SetActive(false);
            progressBtn.gameObject.SetActive(false);

            titleText.text = LocalizationTable.Get("achievement.tab.daily");
        });

        achievementBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selDaily = false;
            InitProgressAchievePrefab(selDaily);
            completedBtn.gameObject.SetActive(true);
            progressBtn.gameObject.SetActive(true);

            titleText.text = LocalizationTable.Get("achievement.tab.permanent");
        });

        progressBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            InitProgressAchievePrefab(selDaily);
            GlobalValue.HapticVibration();
        });

        completedBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            InitCompletedAchievePrefab();
            GlobalValue.HapticVibration();
        });

        titleText.text = LocalizationTable.Get("achievement.tab.daily");
    }

    private void Update()
    {
        if(addTalentList.Count > 0)
        {
            string temp = talentText.text.Replace(",", "");
            int prevValue = int.Parse(temp);
            prevValue += addTalentList[0];
            talentText.text = prevValue.ToString("#,##0");
            addTalentList.RemoveAt(0);

            SoundManager.instance.PlaySFXSound(SFX.talent);
            GlobalValue.HapticVibration();
        }
    }

    // 미완료된 도전과제 (완료됐지만 보상 수령하지 않은거 포함)
    public void InitProgressAchievePrefab(bool isDaily)
    {
        int childCount = contentTr.childCount;
        for(int i =0; i< childCount; i++)
        {
            Destroy(contentTr.GetChild(i).gameObject);
        }

        bool[] isExist = new bool[System.Enum.GetValues(typeof(AchieveType)).Length];

        for (int i =0; i < GlobalValue.achieveDataList.Count; i++)
        {
            AchieveData data = GlobalValue.achieveDataList[i];
            bool isDone = false;

            // 같은 타입은 가장 가까운 목표만
            if (isExist[(int)data.achievetype] == true)
                continue;

            if (data.isDaily != isDaily)
                continue;

            // 이미 보상을 수령한 도전과제들은 넘기기
            for (int j =0; j < GlobalValue.userData.achievementList.Length; j++)
            {
                if(GlobalValue.userData.achievementList[j] == data.no)
                {
                    isDone = true;
                }
            }

            bool isDailyComplete = data.isDaily
                && GlobalValue.dailyAchievementIdList.TryGetValue(data.no, out bool dailyDone)
                && dailyDone;

            if (isDone)
                continue;

            AchieveNode node = Instantiate(achievePrefab, contentTr).GetComponent<AchieveNode>();

            if (isExist[(int)data.achievetype] == false && !isDaily)
                isExist[(int)data.achievetype] = true;

            if (isDailyComplete)
                node.isComplete = true;
            else
                node.completedMessage.SetActive(false);


            node.contentText.text = data.content;


            if (data.isDaily)
                node.isDaily = true;

            float progressValue = GetProgressValue(data);

            node.goalCount = data.achieveGoal;
            node.progressValue = progressValue;
            node.achieveId = data.no;
            node.rewardType = data.rewardType;
            node.rewardCountValue = data.rewardCount;

            // 완료된 미션일 경우 맨 위로 보내기
            if ((progressValue / data.achieveGoal) >= 1)
            {
                node.transform.SetAsFirstSibling();
            }

            ApplyRewardVisual(node, data);
        }
    }

    void InitCompletedAchievePrefab() // 완료된 도전과제
    {
        int childCount = contentTr.childCount;
        for(int i =0; i< childCount; i++)
        {
            Destroy(contentTr.GetChild(i).gameObject);
        }

        for(int i =0; i< GlobalValue.achieveDataList.Count; i++)
        {
            AchieveData data = GlobalValue.achieveDataList[i];

            for (int k = 0; k < GlobalValue.userData.achievementList.Length; k++)
            {
                if (GlobalValue.userData.achievementList[k] == data.no)
                {
                    AchieveNode node = Instantiate(achievePrefab, contentTr).GetComponent<AchieveNode>();
                    node.contentText.text = data.content;
                    node.rewardCount.text = data.achieveGoal.ToString("#,##0");
                    node.getBtn.gameObject.SetActive(false);
                    node.isComplete = true;
                    float progressValue = GetProgressValue(data);

                    node.goalCount = data.achieveGoal;
                    node.progressValue = progressValue;
                    node.achieveId = data.no;
                    node.rewardType = data.rewardType;
                    node.rewardCountValue = data.rewardCount;

                    ApplyRewardVisual(node, data);
                }
            }
        }
    }

    // ---------- helpers ----------

    float GetProgressValue(AchieveData data)
    {
        switch (data.achievetype)
        {
            case AchieveType.Level:         return GlobalValue.userData.level;
            case AchieveType.Desk:          return GlobalValue.userData.deskCount;
            case AchieveType.Theme:         return GlobalValue.userThemeList.Count;
            case AchieveType.Friend:        return GlobalValue.userFriendList.Count;
            case AchieveType.Cloth:         return GlobalValue.userItemList.Count;
            case AchieveType.Quiz:          return GlobalValue.userData.totalQuizNum;
            case AchieveType.MCL:           return GlobalValue.userData.MCL;
            case AchieveType.Community:     return GlobalValue.userData.churchNo > 1 ? 1f : 0f;
            case AchieveType.DailyPlayTime: return Mathf.Min(GlobalValue.playTime / 60f, data.achieveGoal);
            case AchieveType.DailyPass:     return Mathf.Min((float)GlobalValue.dailyPass,          data.achieveGoal);
            case AchieveType.DailyQuiz:     return Mathf.Min((float)GlobalValue.userData.dailyQuizNum, data.achieveGoal);
            default:                        return 0f;
        }
    }

    void ApplyRewardVisual(AchieveNode node, AchieveData data)
    {
        string rewardName = "";
        switch (data.rewardType)
        {
            case RewardType.Talent:
                node.rewardImg.sprite = rewardSprites[0];
                node.rewardCount.text = "x " + data.rewardCount.ToString("#,##0");
                break;
            case RewardType.Heart:
                node.rewardImg.sprite = rewardSprites[1];
                node.rewardCount.text = "x " + data.rewardCount.ToString("#,##0");
                break;
            case RewardType.Desk:
                node.rewardImg.sprite = rewardSprites[2];
                node.rewardCount.text = LocalizationTable.Get("achievement.reward.desk");
                break;
            case RewardType.Hair:
            case RewardType.Shirt:
            case RewardType.Pants:
            case RewardType.Shoes:
            case RewardType.Glasses:
            case RewardType.Earing:
            case RewardType.Painting:
            case RewardType.Eye:
            case RewardType.Lip:
                for (int j = 0; j < GlobalValue.productList.Count; j++)
                {
                    if (GlobalValue.productList[j].no == data.rewardId)
                    {
                        rewardName = GlobalValue.productList[j].name;
                        break;
                    }
                }
                node.rewardImg.sprite = rewardSprites[3];
                node.rewardCount.text = rewardName;
                node.rewardId = data.rewardId;
                break;
            case RewardType.Theme:
                for (int j = 0; j < GlobalValue.themeList.Count; j++)
                {
                    if (GlobalValue.themeList[j].no == data.rewardId)
                    {
                        rewardName = GlobalValue.themeList[j].korName;
                        break;
                    }
                }
                node.rewardImg.sprite = rewardSprites[4];
                node.rewardCount.text = rewardName;
                node.rewardId = data.rewardId;
                break;
            case RewardType.Friend:
                for (int j = 0; j < GlobalValue.friendList.Count; j++)
                {
                    if (GlobalValue.friendList[j].no == data.rewardId)
                    {
                        rewardName = GlobalValue.friendList[j].name;
                        break;
                    }
                }
                node.rewardImg.sprite = rewardSprites[5];
                node.rewardCount.text = rewardName;
                node.rewardId = data.rewardId;
                break;
        }
    }

    #region 달란트 이펙트
    // 1. 달리기 이펙트 (파티클 이펙트 용)
    public void GetTalent(int value)
    {
        int under100 = value % 100;
        int upper100 = value / 100;

        if (under100 == 0 && upper100 > 0)
        {
            under100 = 100;
            upper100 -= 1;
        }

        if(under100 > 0)
        {
            // 값을 받아 그 숫자만큼 올리는 연출
            ParticleImage particle = particleGetTalent.GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, under100);
            particle.attractorTarget = talentImgTr;

            particle.onAnyParticleFinished.RemoveAllListeners();
            particle.onAnyParticleFinished.AddListener(() =>
            {
                TalentIncreaseEffect();
                talentImgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });
            //particle.onLastParticleFinished.RemoveAllListeners();
            particle.onLastParticleFinished.AddListener(() =>
            {
                //EndTalentIncreaseEffect();
                talentImgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });

            particle.Play();
        }
        
        if(upper100 > 0)
        {
            // 값을 받아 그 숫자만큼 올리는 연출
            ParticleImage particle = particleGetTalent100.GetComponent<ParticleImage>();
            particle.SetBurst(0, 0, upper100);
            particle.attractorTarget = talentImgTr;

            particle.onAnyParticleFinished.RemoveAllListeners();
            particle.onAnyParticleFinished.AddListener(() =>
            {
                Talent100IncreaseEffect();
                talentImgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });
            //particle.onLastParticleFinished.RemoveAllListeners();
            particle.onLastParticleFinished.AddListener(() =>
            {
                //EndTalentIncreaseEffect();
                talentImgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });

            particle.Play();
        }
    }

    // 2. 파티클 끝날 때마다 연출
    void TalentIncreaseEffect()
    {
        AddMoneyText(1);
        //string temp = talentText.text.Replace(",", "");
        //int prevValue = int.Parse(temp);
        //prevValue++;
        //talentText.text = prevValue.ToString("#,##0");
        //SoundManager.instance.PlaySFXSound(SFX.talent);
        //GlobalValue.HapticVibration();
    }
    void Talent100IncreaseEffect()
    {
        AddMoneyText(100);

        //string temp = talentText.text.Replace(",", "");
        //int prevValue = int.Parse(temp);
        //prevValue += 100;
        //talentText.text = prevValue.ToString("#,##0");
        //SoundManager.instance.PlaySFXSound(SFX.talent);
        //GlobalValue.HapticVibration();
    }

    List<int> addTalentList = new List<int>();

    void AddMoneyText(int addVal)
    {
        addTalentList.Add(addVal);    
    }

    // 3. 파티클 종료 신호
    public void EndTalentIncreaseEffect()
    {
        StartCoroutine(IGetUserData());
    }
    #endregion

    #region 하트 이펙트
    public void GetHeart(int value)
    {
        // 값을 받아 그 숫자만큼 올리는 연출
        ParticleImage particle = particleGetHeart.GetComponent<ParticleImage>();
        if (value > 80)
            value = 80;
        particle.SetBurst(0, 0, value);
        particle.attractorTarget = heartImgTr;
        //particle.onAnyParticleFinished.RemoveAllListeners();
        particle.onAnyParticleFinished.AddListener(() =>
        {
            HeartIncreaseEffect();
            heartImgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
        });
        //particle.onLastParticleFinished.RemoveAllListeners();
        particle.onLastParticleFinished.AddListener(() =>
        {
            EndHeartIncreaseEffect();
            heartImgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
        });

        particle.Play();
    }
    // 2. 파티클 끝날 때마다 연출
    void HeartIncreaseEffect()
    {
        string temp = heartText.text.Replace(",", "");
        int prevValue = int.Parse(temp);
        prevValue++;
        heartText.text = prevValue.ToString("#,##0");
        SoundManager.instance.PlaySFXSound(SFX.heart);
        GlobalValue.HapticVibration();
    }

    // 3. 파티클 종료 신호
    public void EndHeartIncreaseEffect()
    {
        StartCoroutine(IGetUserData());
    }
    #endregion

    // 4. 정보 받아오기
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
                var N = JSON.Parse(sz);
                GlobalValue.userData.talent = N["data"]["talent"].AsInt;
                GlobalValue.userData.heart = N["data"]["heart"].AsInt;
                GlobalValue.userData.deskCount = N["data"]["deskCount"].AsInt;

                GlobalValue.userData.dailyGetTalent = N["data"]["dailyGetTalent"].AsInt;
                GlobalValue.userData.dailyGetHeart = N["data"]["dailyGetHeart"].AsInt;

                var clearAchieveList = JSON.Parse(N["data"]["clearAchieveList"]);
                GlobalValue.userData.achievementList = new int[clearAchieveList["Achievement"].Count];
                for (int i = 0; i < clearAchieveList["Achievement"].Count; i++)
                {
                    GlobalValue.userData.achievementList[i] = clearAchieveList["Achievement"][i].AsInt;
                }

                talentText.text = GlobalValue.userData.talent.ToString("#,##0");
                heartText.text = GlobalValue.userData.heart.ToString("#,##0");
                GlobalValue.NotifyCurrencyUpdated();
                isNetworking = false;

                GameManager.Instance.NewAlarmConfirm();
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }
}