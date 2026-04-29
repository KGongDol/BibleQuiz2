using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine.AddressableAssets;
public class FriendInfo : MonoBehaviour
{
    public AnimationCurve animCurve;

    [Header("Default UI")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI level;
    public TextMeshProUGUI typeText;
    public Image friendImage;
    public UIButton assignBtn;
    public UIButton backBtn;

    [Header("Ability")]
    public Transform abilityContentTr;
    public GameObject abilityNodePrefab;
    public ScrollRect scrollRect;

    [Header("LevelUp")]
    public UIButton levelUpBtn;
    public Image levelGaugeImg;
    public TextMeshProUGUI levelUpExpanseText;

    [Header("SpecialAbility")]
    //public GameObject specialAbilityGroup;
    public TextMeshProUGUI specialAbility;
    internal SpecialAbility sa;
    public UIButton saQuestionBtn;

    internal CharacType characType;
    public UIButton typeQuestionBtn;

    [Header("Ability Sprites")]
    public Sprite talentSpr;
    public Sprite expSpr;
    public Sprite scoreSpr;
    public Sprite heartSpr;
    public Sprite sectionSpr;

    //UIView view;
    internal UserFriend userFriend;

    bool isAssigned = false;
    bool isNetworking = false;
    float buttonTimer = 0.0f;

    float sumTimer = 0;

    int priceValue = 0;
    Payment paymentValue;

    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
        StartCoroutine(IPlayAnimOn());
    }

    void Start()
    {
        CalculateLevelUpExpanse();

        if (FindObjectOfType<ClosetFriend>().selectContentTr.childCount >= GlobalValue.userData.deskCount - 1)
        {
            assignBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.no_slot");
            assignBtn.TextMeshProLabel.color = Color.red;
            assignBtn.Interactable = false;
        }

        // 이미 배치되어 있는 경우
        if (userFriend.deskIndex > 1)
        {
            isAssigned = true;
            assignBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.unassign");
            assignBtn.TextMeshProLabel.color = Color.red;
        }

        assignBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            AssignBtnFunc();
            buttonTimer = 1.0f;
            GlobalValue.HapticVibration();
        });

        levelUpBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestGrowthFriend());
            buttonTimer = 1.0f;
            GlobalValue.HapticVibration();
        });

        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        saQuestionBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if(popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();
                infoNode.saNameText.text = ((SpecialAbilityKor)sa).ToString();

                switch (sa)
                {
                    case SpecialAbility.Hero:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.sa.hero.desp");
                        break;

                    case SpecialAbility.Buttinsky:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.sa.alert.desp");
                        break;

                    case SpecialAbility.ThinEar:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.sa.copycat.desp");
                        break;

                    case SpecialAbility.GuessMaster:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.sa.gambler.desp");
                        break;

                    case SpecialAbility.HeartCollector:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.sa.collector.desp");
                        break;
                }

                RectTransform rect = saQuestionBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;
                //Debug.Log(posX);
                //Debug.Log(posY);
                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2) + 20, posY + (rect.sizeDelta.y / 2) - 30);

                popup.Show();
            }
        });

        typeQuestionBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if (popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();
                infoNode.saNameText.text = LocalizationTable.Get("friend.type." + characType.ToString().ToLower());

                switch (characType)
                {
                    case CharacType.Bold:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.bold.desp");
                        break;
                    case CharacType.Careful:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.careful.desp");
                        break;
                    case CharacType.Detailed:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.detailed.desp");
                        break;
                    case CharacType.Fast:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.fast.desp");
                        break;
                    case CharacType.Impromptu:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.impromptu.desp");
                        break;
                    case CharacType.Irresolution:
                        infoNode.saDespText.text = LocalizationTable.Get("friend.type.irresolution.desp");
                        break;
                }

                RectTransform rect = typeQuestionBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;

                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2) + 20, posY + (rect.sizeDelta.y / 2) - 30);

                popup.Show();
            }
        });

        InitAbility();
    }
    private void Update()
    {
        if (buttonTimer > 0.0f)
            buttonTimer -= Time.deltaTime;

        if(!isNetworking && buttonTimer <= 0.0f)
        {
            assignBtn.Interactable = true;
            levelUpBtn.Interactable = true;
        }
        else
        {
            assignBtn.Interactable = false;
            levelUpBtn.Interactable = false;
        }
        if (sumTimer > 0.0f)
        {
            sumTimer -= Time.deltaTime;
            scrollRect.verticalScrollbar.value = 1;
        }
    }


    void AssignBtnFunc()
    {
        if(isAssigned) // 배치되어 있는 경우
        {
            StartCoroutine(IRequestRemoveFriendAssigned());
        }
        else // 배치되어 있지 않은 경우
        {
            StartCoroutine(RequestAssignFriend());
        }
    }

    private void OnDisable()
    {
        Destroy(gameObject);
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

    void InitAbility()
    {
        float nodeTimer = 0.2f;
        float interval = 0.02f;
        sumTimer = 0;

        int childCount = abilityContentTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(abilityContentTr.GetChild(i).gameObject);
        }

        if (userFriend.friend.gameAbility != null)
        {
            for(int i =0; i < userFriend.friend.gameAbility.Length; i++)
            {
                AbilityNode node = Instantiate(abilityNodePrefab, abilityContentTr).GetComponent<AbilityNode>();
                
                string abilityPrefix = "";
                switch(userFriend.friend.gameAbility[i].type)
                {
                    case GameAbilityType.ExpBonus:
                        abilityPrefix = LocalizationTable.Get("friend.ability.exp_bonus");
                        node.abilityImg.sprite = expSpr;
                        break;
                    case GameAbilityType.TalentBonus:
                        abilityPrefix = LocalizationTable.Get("friend.ability.talent_bonus");
                        node.abilityImg.sprite = talentSpr;
                        break;
                    case GameAbilityType.HeartBonus:
                        abilityPrefix = LocalizationTable.Get("friend.ability.balloon_bonus");
                        node.abilityImg.sprite = heartSpr;
                        break;
                    case GameAbilityType.ScoreBonus:
                        abilityPrefix = LocalizationTable.Get("friend.ability.score_bonus");
                        node.abilityImg.sprite = scoreSpr;
                        break;
                }

                float curAbilityValue = (userFriend.friend.gameAbility[i].startValue + ((userFriend.friend.gameAbility[i].endValue - userFriend.friend.gameAbility[i].startValue) / 9 * (userFriend.level-1))) / 100.0f;
                node.abilityText.text = abilityPrefix + (curAbilityValue*100).ToString("F1") +"%";
                node.fullValue = userFriend.friend.gameAbility[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;
                sumTimer += interval;
            }
        }

        if(userFriend.friend.bibleAbilitiy != null)
        { 
            for (int i =0; i<userFriend.friend.bibleAbilitiy.Length; i++)
            {
                AbilityNode node = Instantiate(abilityNodePrefab, abilityContentTr).GetComponent<AbilityNode>();
                float curAbilityValue = (userFriend.friend.bibleAbilitiy[i].startValue + ((userFriend.friend.bibleAbilitiy[i].endValue - userFriend.friend.bibleAbilitiy[i].startValue) / 9 * (userFriend.level-1))) / 100.0f;
                node.abilityImg.sprite = sectionSpr;
                node.abilityText.text = userFriend.friend.bibleAbilitiy[i].sectionNameKor + " +" + (curAbilityValue * 100).ToString("F1") + "%";
                node.fullValue = userFriend.friend.bibleAbilitiy[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;
                sumTimer += interval;
            }
        }
    }

    IEnumerator RequestAssignFriend()
    {
        isNetworking = true;
        // 조건
        int deskIndex = GetEmptyDeskIndex();
        if (deskIndex <= 0 && GlobalValue.userData.deskCount < 2)
            yield break;
        
        if(FindObjectOfType<ClosetFriend>().selectContentTr.childCount >= GlobalValue.userData.deskCount-1)
            yield break;

        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_DeskIndex", deskIndex);
        form.AddField("Input_UserFriendId", userFriend.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.AssignFriendUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 교실 화면 자리 친구 추가
                AddFriendClassDesk(deskIndex);
                StartCoroutine(IGetUserFriend());
                isAssigned = true;
                assignBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.unassign");
                assignBtn.TextMeshProLabel.color = Color.red;
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    void AddFriendSelectNode() // 화면 상단 셀렉트 노드에 추가
    {
        ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
        FriendSelectNode selectNode = Instantiate(closetFriend.selectNodePrefab, closetFriend.selectContentTr).GetComponent<FriendSelectNode>();

        string assetAddress = "Friend_Sit/" + userFriend.friend.path + "_S1.png";

        Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
        {
            selectNode.friendSelectImg.sprite = spr.Result;
            closetFriend.opSelectNode.Add(spr);
        };

        for (int i = 0; i < GlobalValue.userFriendList.Count; i++)
        {
            if (GlobalValue.userFriendList[i].no == userFriend.no)
            {
                selectNode.userFriend = GlobalValue.userFriendList[i];
            }
        }
    }

    void AddFriendClassDesk(int targetIdx) // 교실 화면 책상에 추가
    {
        ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
        int childCount = closetFriend.themesContentTr.childCount;

        for(int i =0; i < childCount; i++)
        {
            if(closetFriend.themesContentTr.GetChild(i).gameObject.activeSelf == true)
            {

                // 기존 학생 제거 -> 기존 학생을 왜 제거해? 빈자리에 추가로 넣는건데...
                ThemeUI themeUI = closetFriend.themesContentTr.GetChild(i).GetComponentInChildren<ThemeUI>();
                if(themeUI != null)
                {

                    Transform targetDesk = themeUI.deskGroup.GetChild(targetIdx-1);
                    if(targetDesk != null)
                    {
                        Transform prevFriend = targetDesk.Find("friend");
                        if (prevFriend != null)
                            Destroy(prevFriend.gameObject);
                        // 여기에 학생을 넣는다.
                        GameObject friendObj = new GameObject("friend");
                        RectTransform rect = friendObj.AddComponent<RectTransform>();
                        Image img = friendObj.AddComponent<Image>();
                        friendObj.transform.parent = targetDesk;
                        rect.anchoredPosition = new Vector2(themeUI.friendPosX, themeUI.friendPosY);
                        rect.localScale = new Vector2(themeUI.friendScaleX, themeUI.friendScaleY);

                        string assetAddress = "Friend_Sit/" + userFriend.friend.path + "_S1.png";

                        Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                        {
                            img.sprite = spr.Result;
                            closetFriend.sitFriendSpr.Add(spr);
                        };

                        img.SetNativeSize();
                    }
                }
            }
        }
    }

    int GetEmptyDeskIndex() // 빈 책상의 인덱스
    {
        // 현재 유저가 가지고 있는 책상수
        int deskCount = GlobalValue.userData.deskCount;
        int deskIndex = 2;

        return IntFallback(deskIndex);
    }

    int IntFallback(int index)
    {
        for(int i =0; i< GlobalValue.userFriendList.Count; i++)
        {
            if (GlobalValue.userFriendList[i].deskIndex == index)
            {
                return IntFallback(index+1);
            }
        }

        return index;
    }

    public IEnumerator IGetUserFriend(bool isAdd = true)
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
                    if(this.userFriend.no == userFriend.no)
                    {
                        this.userFriend = userFriend;
                    }
                    GlobalValue.userFriendList.Add(userFriend);
                }

                // (배치하는 경우)화면 상단에 셀렉트 노드 추가.
                if(isAdd)
                    AddFriendSelectNode();
                else
                {
                    // (배치해제 하는 경우)화면 상단 셀렉트 노드 리프레쉬.
                    FindObjectOfType<ClosetFriend>().InitSelectNode();
                }
                ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
                closetFriend.InitFriendCardNode();
                FindObjectOfType<FriendManager>().InitFriend();

                // 능력치 다시 설정
                InitAbility();
                // 가격 다시 설정
                CalculateLevelUpExpanse();
            }
        }

        isNetworking = false;
    }

    // 배치제거
    IEnumerator IRequestRemoveFriendAssigned()
    {
        isNetworking = true;

        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_UserFriendNo", userFriend.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RemoveAssignFriendUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 교실 배치에서 제거
                RemoveFriendAtClass();
                StartCoroutine(IGetUserFriend(false));
                isAssigned = false;
                assignBtn.Interactable = true;
                assignBtn.TextMeshProLabel.text = LocalizationTable.Get("friend.assign_btn");
                assignBtn.TextMeshProLabel.color = Color.black;
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    void RemoveFriendAtClass()
    {
        int targetIndex = userFriend.deskIndex;

        ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
        int childCount = closetFriend.themesContentTr.childCount;

        for (int i = 0; i < childCount; i++)
        {
            if (closetFriend.themesContentTr.GetChild(i).gameObject.activeSelf)
            {
                ThemeUI themeUI = closetFriend.themesContentTr.GetChild(i).GetComponentInChildren<ThemeUI>();
                if (themeUI != null)
                {
                    Transform friend = themeUI.deskGroup.GetChild(targetIndex - 1).Find("friend");

                    for(int j =0; j < closetFriend.sitFriendSpr.Count; j++)
                    {
                        if(closetFriend.sitFriendSpr[j].Result.name == friend.GetComponent<Image>().sprite.name)
                        {
                            Addressables.Release(closetFriend.sitFriendSpr[j]);
                            closetFriend.sitFriendSpr.RemoveAt(j);
                        }
                    }

                    if (friend != null)
                    {
                        Destroy(friend.gameObject);
                    }
                }
            }
        }
    }

    #region 레벨업부분
    // 레벨업 비용 계산함수.
    void CalculateLevelUpExpanse()
    {
        levelGaugeImg.fillAmount = (float)userFriend.level / 10.0f;
        level.text = "Lv " + userFriend.level;

        if(userFriend.level >= 10)
        {
            levelUpExpanseText.text = "-";
            levelUpBtn.Interactable = false;
            levelUpBtn.TextMeshProLabel.color = Color.blue;
            levelUpBtn.TextMeshProLabel.text = LocalizationTable.Get("game.label.max_level");
            return;
        }
        // 레벨 + 능력 (달란트의 경우) -> 이거 아님
        // 기본비용 + 레벨 * 레벨당 오르는 능력치의 값 * 100 -> 이거임.
        // 레벨비용 (캐릭터 구매 금액의 20%) + 능력비용 1%당 ( 500달란트 )
        // 캐릭터의 구매재화가 하트의 경우 -> 200% ( 최대 3000달란트 )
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

        abilityPrice = (int)(sum * 100);
        int price = startPrice + (abilityPrice * userFriend.level);
        paymentValue = Payment.talent;
        priceValue = price;

        if (paymentValue == Payment.talent)
        {
            if (GlobalValue.userData.talent < priceValue)
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.color = Color.red;
                levelUpExpanseText.text = price.ToString("#,##0");
            }
            else
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.color = Color.black;
                levelUpExpanseText.text = price.ToString("#,##0");
            }
        }
        else if (paymentValue == Payment.heart)
        {
            if (GlobalValue.userData.heart < priceValue)
            {
                levelUpBtn.Interactable = false;
                levelUpBtn.TextMeshProLabel.color = Color.red;
                levelUpExpanseText.text =price.ToString("#,##0");
            }
            else
            {
                levelUpBtn.Interactable = true;
                levelUpBtn.TextMeshProLabel.color = Color.black;
                levelUpExpanseText.text = price.ToString("#,##0");
            }
        }
    }

    IEnumerator IRequestGrowthFriend()
    {
        if (userFriend.level >= 10)
        {
            yield break;
        }

        if (paymentValue == Payment.talent)
        {
            if (GlobalValue.userData.talent < priceValue)
            {
                yield break;
            }
        }
        else if (paymentValue == Payment.heart)
        {
            if (GlobalValue.userData.heart < priceValue)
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
            }
            else
                isNetworking = false;

            // 재화, 레벨, 경험치 새로고침
            Closet closet = FindObjectOfType<Closet>();
            closet.talentText.text = GlobalValue.userData.talent.ToString("#,##0");
            closet.heartText.text = GlobalValue.userData.heart.ToString("#,##0");
            GlobalValue.NotifyCurrencyUpdated();

            // 친구 목록 다시 받아오기
            StartCoroutine(IGetUserFriend(false));
        }
        else
        {
            isNetworking = false;
        }
    }
    #endregion
}
