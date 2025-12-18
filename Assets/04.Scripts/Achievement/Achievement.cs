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
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    private void OnDisable()
    {
        FindObjectOfType<GameManager>().NewAlarmConfirm();
    }

    private void Start()
    {
        dailyAchieveBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selDaily = true;
            InitProgressAchievePrefab(selDaily);
            completedBtn.gameObject.SetActive(false);
            progressBtn.gameObject.SetActive(false);

            titleText.text = "일일 도전";
        });

        achievementBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selDaily = false;
            InitProgressAchievePrefab(selDaily);
            completedBtn.gameObject.SetActive(true);
            progressBtn.gameObject.SetActive(true);

            titleText.text = "영구 도전";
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

        titleText.text = "일일 도전";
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

        // 같은 계열의 도전과제들은 가장 가까운 목표 한 개만 보여주기 위해서...
        bool[] isExist = new bool[System.Enum.GetValues(typeof(AchieveType)).Length];
        for (int j = 0; j < isExist.Length; j++)
        {
            isExist[j] = false;
        }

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

            bool isDailyComplete = false; // 일일도전과제는 그냥 바로 확인할 수 있게
            if(data.isDaily)
            {
                foreach(KeyValuePair<int, bool> dailyDict in GlobalValue.dailyAchievementIdList)
                {
                    if(dailyDict.Key == data.no)
                    {
                        // 이미 완료한 일일과제라면 넘기기
                        if (dailyDict.Value)
                            isDailyComplete = true;
                    }
                }
            }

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


            float progressValue = 0;

            if (data.isDaily)
                node.isDaily = true;

            switch (data.achievetype)
            {
                case AchieveType.Level:
                    progressValue = GlobalValue.userData.level;
                    break;
                case AchieveType.Desk:
                    progressValue = GlobalValue.userData.deskCount;
                    break;
                case AchieveType.Theme:
                    progressValue = GlobalValue.userThemeList.Count;
                    break;
                case AchieveType.Friend:
                    progressValue = GlobalValue.userFriendList.Count;
                    break;
                case AchieveType.Cloth:
                    progressValue = GlobalValue.userItemList.Count;
                    break;
                case AchieveType.Quiz:
                    progressValue = GlobalValue.userData.totalQuizNum;
                    break;
                case AchieveType.DailyPlayTime:
                    float playTimeValue = GlobalValue.playTime / 60;
                    if (playTimeValue > data.achieveGoal)
                        playTimeValue = data.achieveGoal;
                    progressValue = playTimeValue;
                    break;
                case AchieveType.DailyPass:
                    float dailyPassValue = (float)GlobalValue.dailyPass;
                    if (dailyPassValue > data.achieveGoal)
                        dailyPassValue = data.achieveGoal;
                    progressValue = dailyPassValue;
                    break;
                case AchieveType.DailyQuiz:
                    float dailyQuizValue = (float)GlobalValue.userData.dailyQuizNum;
                    if (dailyQuizValue > data.achieveGoal)
                        dailyQuizValue = data.achieveGoal;
                    progressValue = dailyQuizValue;
                    break;
                case AchieveType.Community:
                    if (GlobalValue.userData.churchNo > 1)
                        progressValue = 1;
                    else
                        progressValue = 0;
                    break;
                case AchieveType.MCL:
                    progressValue = GlobalValue.userData.MCL;
                    break;
            }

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

            #region Reward Switch
            string path = "";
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
                    node.rewardCount.text = "책상";
                    break;
                
                case RewardType.Hair:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Shirt:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Pants:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Shoes:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Glasses:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Earing:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Painting:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                
                case RewardType.Eye:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Eye/" + path + "_1" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Lip:
                    for (int j = 0; j < GlobalValue.productList.Count; j++)
                    {
                        if (GlobalValue.productList[j].no == data.rewardId)
                        {
                            path = GlobalValue.productList[j].path;
                            rewardName = GlobalValue.productList[j].name;
                        }
                    }
                    //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Lip/" + path + "_1" + path);
                    node.rewardImg.sprite = rewardSprites[3];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;

                case RewardType.Theme:
                    for(int j =0; j< GlobalValue.themeList.Count; j++)
                    {
                        if(GlobalValue.themeList[j].no == data.rewardId)
                        {
                            rewardName = GlobalValue.themeList[j].korName;
                        }
                    }
                    node.rewardImg.sprite = rewardSprites[4];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
                case RewardType.Friend:
                    for(int j =0; j < GlobalValue.friendList.Count; j++)
                    {
                        if(GlobalValue.friendList[j].no == data.rewardId)
                        {
                            rewardName = GlobalValue.friendList[j].name;
                        }
                    }
                    node.rewardImg.sprite = rewardSprites[5];
                    node.rewardCount.text = rewardName;
                    node.rewardId = data.rewardId;
                    break;
            }
            #endregion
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
                    float progressValue = 0;

                    switch (data.achievetype)
                    {
                        case AchieveType.Level:
                            progressValue = GlobalValue.userData.level;
                            break;
                        case AchieveType.Desk:
                            progressValue = GlobalValue.userData.deskCount;
                            break;
                        case AchieveType.Theme:
                            progressValue = GlobalValue.userThemeList.Count;
                            break;
                        case AchieveType.Friend:
                            progressValue = GlobalValue.userFriendList.Count;
                            break;
                        case AchieveType.Cloth:
                            progressValue = GlobalValue.userItemList.Count;
                            break;
                        case AchieveType.Quiz:
                            progressValue = GlobalValue.userData.totalQuizNum;
                            break;
                        case AchieveType.DailyPlayTime:
                            float playTimeValue = GlobalValue.playTime / 60;
                            if (playTimeValue > data.achieveGoal)
                                playTimeValue = data.achieveGoal;
                            progressValue = playTimeValue;
                            break;
                        case AchieveType.DailyPass:
                            float dailyPassValue = (float)GlobalValue.dailyPass;
                            if (dailyPassValue > data.achieveGoal)
                                dailyPassValue = data.achieveGoal;
                            progressValue = dailyPassValue;
                            break;
                        case AchieveType.DailyQuiz:
                            float dailyQuizValue = (float)GlobalValue.userData.dailyQuizNum;
                            if (dailyQuizValue > data.achieveGoal)
                                dailyQuizValue = data.achieveGoal;
                            progressValue = dailyQuizValue;
                            break;
                    }

                    node.goalCount = data.achieveGoal;
                    node.progressValue = progressValue;
                    node.achieveId = data.no;
                    node.rewardType = data.rewardType;
                    node.rewardCountValue = data.rewardCount;

                    #region Reward Switch
                    string path = "";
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
                            node.rewardCount.text = "책상";
                            break;

                        case RewardType.Hair:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Shirt:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Pants:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Shoes:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Glasses:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Earing:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Painting:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;

                        case RewardType.Eye:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Eye/" + path + "_1" + path);
                            node.rewardImg.sprite = rewardSprites[3];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                        case RewardType.Lip:
                            for (int j = 0; j < GlobalValue.productList.Count; j++)
                            {
                                if (GlobalValue.productList[j].no == data.rewardId)
                                {
                                    path = GlobalValue.productList[j].path;
                                    rewardName = GlobalValue.productList[j].name;
                                }
                            }
                            //node.rewardImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Lip/" + path + "_1" + path);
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
                                }
                            }
                            node.rewardImg.sprite = rewardSprites[5];
                            node.rewardCount.text = rewardName;
                            node.rewardId = data.rewardId;
                            break;
                    }
                    #endregion
                }
            }
        }
    }

    #region 달란트 이펙트
    // 1. 받기 시작 (파티클 이펙트 재생)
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
                FindObjectOfType<GameManager>().UpdateUserMoney();
                isNetworking = false;

                FindObjectOfType<GameManager>().NewAlarmConfirm();
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }
}