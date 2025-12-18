using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;

public class AchieveNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public UIButton getBtn;

    public TextMeshProUGUI contentText;
    public TextMeshProUGUI progressText;
    
    public Image rewardImg;
    public TextMeshProUGUI rewardCount;
    
    public Image gaugeImg;

    public GameObject completedMessage;

    internal float goalCount;
    internal float progressValue;
    internal float percentage;
    float speed = 2f;
    internal int achieveId = -1;

    internal RewardType rewardType;
    internal int rewardCountValue;
    internal int rewardId;
    internal bool isComplete = false;
    // 보상 수령 후
    // 해당 노드는 줄어들면서 삭제
    // 삭제되는 순간 보상 이닛
    internal bool isDaily = false;
    Achievement achievement;

    void Start()
    {
        achievement = FindObjectOfType<Achievement>();

        gaugeImg.fillAmount = 0.0f;

        GetComponent<RectTransform>().localScale = Vector2.zero;

        StartCoroutine(IPlayAnimOn());
        
        percentage = progressValue / goalCount;
        if (percentage > 1.0f)
            percentage = 1.0f;

        getBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(isDaily == true)
            {
                UpdateDailyAchievement();
            }
            else
            {
                if(achievement.isNetworking == false)
                    StartCoroutine(IUpdateCompleteAchievement());
            }

            GlobalValue.HapticVibration();
        });

        getBtn.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (gaugeImg.fillAmount < percentage)
        {
            gaugeImg.fillAmount += speed * Time.deltaTime;
            if (gaugeImg.fillAmount > 1.0f)
                gaugeImg.fillAmount = 1.0f;
            progressText.text = (int)(gaugeImg.fillAmount * 100) + "%";
        }

        if (Mathf.Abs(percentage - gaugeImg.fillAmount) <= 0.02f)
        {
            if (percentage >= 1.0f && isComplete == false)
            {
                getBtn.gameObject.SetActive(true);
            }
        }

        if (achievement.isNetworking || isComplete)
        { 
            getBtn.Interactable = false;
        }
        else
        { 
            getBtn.Interactable = true;
        }
    }

    // 일일도전과제는 플레이어프랩스로
    void UpdateDailyAchievement()
    {
        getBtn.Interactable = false;
        achievement.isNetworking = true;

        GlobalValue.dailyAchievementIdList[achieveId] = true;
        PlayerPrefs.SetInt("DailyAchieve_" + achieveId + "_" + GlobalValue.userData.id, 1);

        // 보상 수령하기
        if (rewardType == RewardType.Talent || rewardType == RewardType.Heart || rewardType == RewardType.Desk)
        {
            StartCoroutine(IRewardNormal());
        }
        else if (rewardType == RewardType.Shirt || rewardType == RewardType.Hair || rewardType == RewardType.Pants || rewardType == RewardType.Shoes || rewardType == RewardType.Lip ||
            rewardType == RewardType.Eye || rewardType == RewardType.Glasses || rewardType == RewardType.Earing || rewardType == RewardType.Painting)
        {
            StartCoroutine(IRewardCloth());
        }
        else if (rewardType == RewardType.Theme)
        {
            StartCoroutine(IRewardTheme());
        }
        else if (rewardType == RewardType.Friend)
        {
            StartCoroutine(IRewardFriend());
        }
    }

    IEnumerator IUpdateCompleteAchievement()
    {
        if (achieveId < 0)
            yield break;

        getBtn.Interactable = false;

        achievement.isNetworking = true;

        WWWForm form = new WWWForm();
        form.AddField("Input_UserId", GlobalValue.userData.id);
        form.AddField("Input_NickName", GlobalValue.userData.nickName);
        form.AddField("Input_AchieveNo", achieveId);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateCompleteAchievementUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 보상 수령하기
                if (rewardType == RewardType.Talent || rewardType == RewardType.Heart || rewardType == RewardType.Desk)
                {
                    StartCoroutine(IRewardNormal());
                }
                else if (rewardType == RewardType.Shirt || rewardType == RewardType.Hair || rewardType == RewardType.Pants || rewardType == RewardType.Shoes || rewardType == RewardType.Lip ||
                    rewardType == RewardType.Eye || rewardType == RewardType.Glasses || rewardType == RewardType.Earing || rewardType == RewardType.Painting)
                {
                    StartCoroutine(IRewardCloth());
                }
                else if (rewardType == RewardType.Theme)
                {
                    StartCoroutine(IRewardTheme());
                }
                else if(rewardType == RewardType.Friend)
                {
                    StartCoroutine(IRewardFriend());
                }
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;

        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }

    // 아이템 id가 필요한 보상
    // 1. 옷
    // 2. 테마
    // 3. 친구

    // Reward Talent, Heart, Desk
    IEnumerator IRewardNormal()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserId", GlobalValue.userData.id);
        form.AddField("Input_NickName", GlobalValue.userData.nickName);
        form.AddField("Input_RewardType", rewardType.ToString());
        form.AddField("Input_RewardCount", rewardCountValue.ToString());

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RecieveNormalRewardUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 유저정보 다시 받기 & 재화 업데이트
                StartCoroutine(IGetUserData());
                if(rewardType == RewardType.Talent)
                    achievement.GetTalent(rewardCountValue);
                else if(rewardType == RewardType.Heart)
                    achievement.GetHeart(rewardCountValue);
            }
            else
                achievement.isNetworking = false;
            //StartCoroutine(IPlayAnimOff());
        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IRewardCloth()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_ClothId", rewardId);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.InsertClothRewardUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 유저의상 정보 다시 받기
                StartCoroutine(IGetUserItem());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IRewardTheme()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_ThemeId", rewardId);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.InsertThemeRewardUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 유저 테마 다시 받기
                StartCoroutine(IGetUserTheme());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IRewardFriend()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_FriendId", rewardId);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.InsertFriendRewardUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 유저 친구 다시 받기
                StartCoroutine(IGetUserFriend());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    internal IEnumerator IGetUserData()
    {
        Debug.LogWarning("호출");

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
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.deskCount = N["data"]["deskCount"];

                var clearAchieveList = JSON.Parse(N["data"]["clearAchieveList"]);
                GlobalValue.userData.achievementList = new int[clearAchieveList["Achievement"].Count];
                for (int i = 0; i < clearAchieveList["Achievement"].Count; i++)
                {
                    GlobalValue.userData.achievementList[i] = clearAchieveList["Achievement"][i];
                    Debug.LogWarning(GlobalValue.userData.achievementList[i]);
                }
                
                //achievement.talentText.text = GlobalValue.userData.talent.ToString("#,##0");
                //achievement.heartText.text = GlobalValue.userData.heart.ToString("#,##0");
                FindObjectOfType<GameManager>().UpdateUserMoney();
                achievement.isNetworking = false;
                
                if(rewardType == RewardType.Desk)
                    FindObjectOfType<ThemeDirector>().InitDesk();

                StartCoroutine(IPlayAnimOff());
                FindObjectOfType<GameManager>().NewAlarmConfirm();
            }
            else
                achievement.isNetworking = false;
        }
        else
            achievement.isNetworking = false;
    }

    IEnumerator IGetUserFriend()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserFriendUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                GlobalValue.userFriendList.Clear();

                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    UserFriend userFriend = new UserFriend();
                    userFriend.no = n.Value["userfriend_no"].AsInt;
                    userFriend.friendId = n.Value["userfriend_friendid"].AsInt;

                    userFriend.ownerId = n.Value["userfriend_ownerid"].AsInt;
                    userFriend.level = n.Value["userfriend_level"].AsInt;
                    userFriend.deskIndex = n.Value["userfriend_deskindex"].AsInt;
                    for (int i = 0; i < GlobalValue.friendList.Count; i++)
                    {
                        if (userFriend.friendId == GlobalValue.friendList[i].no)
                        {
                            userFriend.friend = GlobalValue.friendList[i];
                        }
                    }

                    GlobalValue.userFriendList.Add(userFriend);
                }
                // 도전과제 다시 받기
                StartCoroutine(IGetUserData());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IGetUserTheme()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserThemeUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string data = enc.GetString(www.downloadHandler.data);

            if (data.Contains("Success"))
            {
                var N = JSON.Parse(data);
                GlobalValue.userThemeList.Clear();

                foreach (var n in N["data"])
                {
                    UserTheme userTheme = new UserTheme();

                    userTheme.no = n.Value["usertheme_no"];
                    userTheme.themeId = n.Value["usertheme_themeid"];
                    userTheme.ownerId = n.Value["usertheme_ownerid"];
                    userTheme.level = n.Value["usertheme_level"];
                    if (n.Value["usertheme_equip"].AsInt == 1)
                        userTheme.isEquip = true;
                    else
                        userTheme.isEquip = false;

                    GlobalValue.userThemeList.Add(userTheme);
                }
                // 도전과제 다시 받기
                StartCoroutine(IGetUserData());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IGetUserItem()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserItemUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                GlobalValue.userItemList.Clear();

                foreach (var n in N["data"])
                {
                    UserItem node = new UserItem();

                    node.no = n.Value["useritem_no"].AsInt;
                    node.itemId = n.Value["useritem_itemid"].AsInt;
                    node.itemType = (ItemType)n.Value["item_type"].AsInt;

                    if (n.Value["useritem_equip"].AsInt == 0)
                        node.isEquip = false;
                    else
                        node.isEquip = true;

                    if (n.Value["item_gender"].AsInt == 0)
                        node.gender = true;
                    else
                        node.gender = false;

                    GlobalValue.userItemList.Add(node);
                }

                FindObjectOfType<PlayerController>().SetAvatar();
                // 도전과제 다시 받기
                StartCoroutine(IGetUserData());
            }
            else
                achievement.isNetworking = false;

        }
        else
            achievement.isNetworking = false;

    }

    IEnumerator IPlayAnimOff()
    {
        float timer = 1.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer <= 0.0f)
            {
                achievement.InitProgressAchievePrefab(achievement.selDaily);

                Destroy(gameObject);
                yield break;
            }

            timer -= Time.deltaTime * 5;
            yield return null;
        }
    }
}
