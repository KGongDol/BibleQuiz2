using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class FriendGrowthPreview : MonoBehaviour
{
    public TextMeshProUGUI friendNameText;
    public Image friendImage;
    public TextMeshProUGUI levelText;

    public TextMeshProUGUI price;
    public Image payment;
    public Sprite[] paymentSprites;
    public UIButton growthBtn;
    
    public Transform abilityContentTr;
    public GameObject abilityNodePrefab;

    internal UserFriend userFriend;

    internal int priceValue;
    internal Payment paymentValue;
    bool isNetworking;

    void Start()
    {
        InitAbility();
        InitGrowthPrivew();

        growthBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(isNetworking == false)
                StartCoroutine(IRequestGrowthFriend());
        });
    }

    private void Update()
    {
        if (isNetworking)
            growthBtn.Interactable = false;
        else
            growthBtn.Interactable = true;
    }

    private void OnDisable()
    {
        Destroy(gameObject);
    }

    void InitPrice()
    {
        // 레벨 + 능력 (달란트의 경우)
        // 10 -> 11 : 레벨비용 (캐릭터 구매 금액의 20%) + 능력비용 1%당 ( 500원 )
        // 11 -> 12 : 레벨비용 (캐릭터 구매 금액의 20%) + 능력비용 1%당 ( 500원 )
        // 캐릭터의 구매재화가 하트의 경우 -> 200% (최대 3000원)
        int startPrice = 0;
        int abilityPrice = 0;
        if (userFriend.friend.payment == Payment.talent)
        {
            startPrice = (int)(userFriend.friend.price * 0.2f);
            if (startPrice > 3000)
                startPrice = 3000;
        }
        else if (userFriend.friend.payment == Payment.heart)
        {
            startPrice = userFriend.friend.price * 2;
            if (startPrice > 3000)
                startPrice = 3000;
        }

        float sum = 0;
        if (userFriend.friend.gameAbility != null)
        {
            for (int i = 0; i < userFriend.friend.gameAbility.Length; i++)
            {
                sum += (userFriend.friend.gameAbility[i].endValue - userFriend.friend.gameAbility[i].startValue) / 9;
            }
        }

        if (userFriend.friend.bibleAbilitiy != null)
        {
            for (int i = 0; i < userFriend.friend.bibleAbilitiy.Length; i++)
            {
                sum += (userFriend.friend.bibleAbilitiy[i].endValue - userFriend.friend.bibleAbilitiy[i].startValue) / 9;
            }
        }

        abilityPrice = (int)(sum * 500);
        priceValue = startPrice + ((userFriend.level - 1) * 500) + abilityPrice;
    }

    void InitGrowthPrivew()
    {
        price.text = priceValue.ToString("#,##0");
        payment.sprite = paymentSprites[(int)paymentValue];

        if (userFriend.level >= 10)
        {
            growthBtn.Interactable = false;
            price.text = "Lv Max";
            price.color = Color.red;
            payment.gameObject.SetActive(false);
        }

        if (paymentValue == Payment.talent)
        {
            if (GlobalValue.userData.talent < priceValue)
            {
                growthBtn.Interactable = false;
                price.color = Color.red;
            }
        }
        else if (paymentValue == Payment.heart)
        {
            if (GlobalValue.userData.heart < priceValue)
            {
                growthBtn.Interactable = false;
                price.color = Color.red;
            }
        }
    }

    void InitAbility()
    {
        int childCount = abilityContentTr.childCount;
        for(int i=0; i< childCount; i++)
        {
            Destroy(abilityContentTr.GetChild(i).gameObject);
        }

        float nodeTimer = 0.2f;
        float interval = 0.1f;

        if (userFriend.friend.gameAbility != null)
        {
            for (int i = 0; i < userFriend.friend.gameAbility.Length; i++)
            {
                GrowthFriendAbilityNode node = Instantiate(abilityNodePrefab, abilityContentTr).GetComponent<GrowthFriendAbilityNode>();

                string abilityName = "";
                switch (userFriend.friend.gameAbility[i].type)
                {
                    case GameAbilityType.ExpBonus:
                        abilityName = LocalizationTable.Get("friend.ability.exp_name");
                        break;
                    case GameAbilityType.TalentBonus:
                        abilityName = LocalizationTable.Get("friend.ability.talent_name");
                        break;
                    case GameAbilityType.HeartBonus:
                        abilityName = LocalizationTable.Get("friend.ability.balloon_name");
                        break;
                    case GameAbilityType.ScoreBonus:
                        abilityName = LocalizationTable.Get("friend.ability.score_name");
                        break;
                }

                float step = (userFriend.friend.gameAbility[i].endValue - userFriend.friend.gameAbility[i].startValue) / 9;
                float curAbilityValue = (userFriend.friend.gameAbility[i].startValue + (step * (userFriend.level - 1))) / 100.0f;
                node.abilityText.text = abilityName + "  [ " + (curAbilityValue * 100).ToString("F1") + "% -> "+ (curAbilityValue+(step)/100.0f).ToString("F1") +"% ]";
                node.fullAbilityValue = userFriend.friend.gameAbility[i].endValue / 100.0f;
                
                node.curAbilityValue = curAbilityValue;
                
                node.nextAbilityValue = curAbilityValue + (step / 100.0f);

                node.timer = nodeTimer;
                nodeTimer += interval;
            }
        }

        if (userFriend.friend.bibleAbilitiy != null)
        {
            for (int i = 0; i < userFriend.friend.bibleAbilitiy.Length; i++)
            {
                GrowthFriendAbilityNode node = Instantiate(abilityNodePrefab, abilityContentTr).GetComponent<GrowthFriendAbilityNode>();

                float step = (userFriend.friend.bibleAbilitiy[i].endValue - userFriend.friend.bibleAbilitiy[i].startValue) / 9;
                float curAbilityValue = (userFriend.friend.bibleAbilitiy[i].startValue + (step * (userFriend.level - 1))) / 100.0f;

                node.abilityText.text = userFriend.friend.bibleAbilitiy[i].sectionNameKor + "  [ " + (curAbilityValue * 100).ToString("F1") + "% -> "+ (curAbilityValue + (step) / 100.0f).ToString("F1") + "% ]";
                node.fullAbilityValue = userFriend.friend.bibleAbilitiy[i].endValue / 100.0f;
                node.curAbilityValue = curAbilityValue;

                node.nextAbilityValue = curAbilityValue + (step / 100.0f);

                node.timer = nodeTimer;
                nodeTimer += interval;
            }
        }
    }

    IEnumerator IRequestGrowthFriend()
    {
        if(userFriend.level >= 10)
        {
            yield break;
        }

        if(paymentValue == Payment.talent)
        {
            if(GlobalValue.userData.talent < priceValue)
            {
                yield break;
            }
        }
        else if(paymentValue == Payment.heart)
        {
            if(GlobalValue.userData.heart < priceValue)
            {
                yield break;
            }
        }

        isNetworking = true;

        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_FriendNo", userFriend.no);
        form.AddField("Input_Price", priceValue);
        form.AddField("Input_Payment", (int)paymentValue);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestGrowthFriendUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 유저 돈 다시 받아오기
                StartCoroutine(IGetUserData());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;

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

                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.deskCount = N["data"]["deskCount"];
                isNetworking = false;
            }
            else
                isNetworking = false;

            // 재화, 레벨, 경험치 새로고침
            Growth growth = FindObjectOfType<Growth>();
            growth.userTalentText.text = GlobalValue.userData.talent.ToString("#,##0");
            growth.userHeartText.text = GlobalValue.userData.heart.ToString("#,##0");
            GlobalValue.NotifyCurrencyUpdated();

            // 친구 목록 다시 받아오기
            StartCoroutine(IGetUserFriend());
        }
        else
        {
            isNetworking = false;
        }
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

                var N = SimpleJSON.JSON.Parse(sz);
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
                // 메인화면 친구들 다시 설정
                FindObjectOfType<FriendManager>().InitFriend();
                // 현재 성장 화면 친구들 다시 설정
                for(int i =0; i< GlobalValue.userFriendList.Count; i++)
                {
                    if(GlobalValue.userFriendList[i].no == userFriend.no)
                    {
                        userFriend = GlobalValue.userFriendList[i];
                        // 가격 다시 설정
                        InitPrice();
                        // 버튼들(색깔, 누를 수 있는지) 다시 설정
                        InitGrowthPrivew();
                        // 능력치 다시 설정
                        InitAbility();
                    }
                }
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }
}
