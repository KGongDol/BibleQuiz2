using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class FriendInfoPopup : MonoBehaviour
{
    public Image friendImg;
    public TextMeshProUGUI friendName;
    public TextMeshProUGUI friendDescription;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI characTypeText;
    public Image paymentImg;

    public GameObject abilityPrefab;
    public Transform abilityContentTr;

    public UIButton buyBtn;
    public UIButton backBtn;

    internal Friend friend;

    bool isNetworking = false;
    internal FriendShelfPageNode pageNode;

    public GameObject specialAbilityGroup;
    internal SpecialAbility sa = SpecialAbility.None;
    internal CharacType characType;
    public TextMeshProUGUI specialAility;
    public UIButton saQuestionBtn;
    public UIButton typeQuestionBtn;

    internal UIView parentUIView;

    public Sprite talentSpr;
    public Sprite expSpr;
    public Sprite scoreSpr;
    public Sprite heartSpr;
    public Sprite sectionSpr;

    public RectTransform containerRect;

    private void OnEnable()
    {
        //GlobalValue.ResizeRect(containerRect, 0.8f);
    }
    void Start()
    {
        parentUIView = GameObject.Find("View - Friend").GetComponent<UIView>();
        if (friend.payment == Payment.talent)
        {
            if(GlobalValue.userData.talent < friend.price)
            {
                buyBtn.Interactable = false;
                priceText.color = Color.red;
            }
        }
        else if(friend.payment == Payment.heart)
        {
            if(GlobalValue.userData.heart < friend.price)
            {
                buyBtn.Interactable = false;
                priceText.color = Color.red;
            }
        }

        buyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(isNetworking == false)
                StartCoroutine(IRequestBuyFriend());
        });

        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        typeQuestionBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if (popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();
                infoNode.saNameText.text = ((CharacTypeKor)characType).ToString();

                switch (characType)
                {
                    case CharacType.Bold:
                        // 대담한
                        infoNode.saDespText.text = "가끔은 과도한 자신감으로 인해 확신이 없어도 정답인양 말하곤 합니다.";
                        break;
                    case CharacType.Careful:
                        // 신중한
                        infoNode.saDespText.text = "신중함은 때로 소심함이 되어 자신없는 대답을 할 때도 있습니다. 하지만 끝까지 신중한 만큼 그들의 자신있는 대답은 신뢰할만 합니다.";
                        break;
                    case CharacType.Detailed:
                        // 꼼꼼한
                        infoNode.saDespText.text = "이 친구들은 당신이 풀었던 문제들을 기록하는 습관이 있습니다. 이미 풀었던 문제에서 이 친구들은 큰 도움이 될 것입니다.";
                        break;
                    case CharacType.Fast:
                        // 성급한
                        infoNode.saDespText.text = "이 친구들은 두뇌회전이 굉장히 빠릅니다. 누구보다 빠르게 결론에 도달할 가능성이 크죠!";
                        break;
                    case CharacType.Impromptu:
                        // 즉흥적인
                        infoNode.saDespText.text = "자주 기분이 변화하는 이 친구들은 기분에 따라 흥미도 변합니다. 흥미가 생긴 문제는 평소보다 잘 풀지도?";
                        break;
                    case CharacType.Irresolution:
                        // 우유부단
                        infoNode.saDespText.text = "그들은 쉽게 결정하지 못하는 성격으로 인해 자신의 생각을 잘 표현하지 않지만 그들이 내린 결정은 다른 친구들보다 더 많은 과정을 거친 결과입니다.";
                        break;
                }

                RectTransform rect = typeQuestionBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;

                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2) - (infoNode.contentBoxRect.sizeDelta.x), posY + (rect.sizeDelta.y / 2));

                popup.Show();
            }
        });

        saQuestionBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if(popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();
                infoNode.saNameText.text = ((SpecialAbilityKor)sa).ToString();
                
                switch(sa)
                {
                    case SpecialAbility.Hero:
                        // 영웅
                        infoNode.saDespText.text = "친구를 탭할 경우 <color=#509c80>도전당 한 번</color> 정답을 알아냅니다.\n(친구 Lv 10 도달시 사용가능)";
                        break;

                    case SpecialAbility.Buttinsky:
                        // 참견쟁이
                        infoNode.saDespText.text = "문제마다 플레이어가 <color=#509c80>처음으로 선택한 답</color>이 오답일 경우 <color=#509c80>일정 확률</color>로 오답임을 알려줍니다.(친구 Lv10 기준 15%)";
                        break;

                    case SpecialAbility.ThinEar:
                        // 팔랑귀
                        infoNode.saDespText.text = "모든 계산이 끝난 후 자신의 <color=#509c80>정답 확률이 50%</color>일 경우, <color=#509c80>50%의 확률</color>로 교실에서 가장 능력치가 높은 친구의 답안을 따라합니다.";
                        break;

                    case SpecialAbility.GuessMaster:
                        // 찍기고수
                        infoNode.saDespText.text = "모든 계산이 끝난 후 자신의 <color=#509c80>정답 확률이 25%</color>일 경우, <color=#509c80>일정 확률로 발동</color>되며 <color=#509c80>40%의 확률로 정답</color>을 맞춘다." +
                        "\n(친구 Lv10 기준 100%)";
                        break;

                    case SpecialAbility.HeartCollector:
                        // 하트수집가
                        infoNode.saDespText.text = "교실에 등장하는 하트풍선을 자동으로 수집합니다.";
                        break;
                }

                RectTransform rect = saQuestionBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;

                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2) - (infoNode.contentBoxRect.sizeDelta.x), posY + (rect.sizeDelta.y / 2) + 20);
                popup.Show();
            }
        });

        InitAbility();
    }

    private void Update()
    {
        if(parentUIView.IsHiding)
        {
            GetComponent<UIPopup>().Hide();
        }
    }

    IEnumerator IRequestBuyFriend()
    {
        if (friend.payment == Payment.talent)
        {
            if (GlobalValue.userData.talent < friend.price)
            {
                yield break;
            }
        }
        else if (friend.payment == Payment.heart)
        {
            if (GlobalValue.userData.heart < friend.price)
            {
                yield break;
            }
        }

        // 이미 해당 상품을 가지고 있는 경우
        for(int i =0; i < GlobalValue.userFriendList.Count; i++)
        {
            if(GlobalValue.userFriendList[i].friendId == friend.no)
            {
                yield break;
            }
        }

        isNetworking = true;

        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_UserId", GlobalValue.userData.id);
        form.AddField("Input_FriendNo", friend.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyFriendUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetUserData());
                //Debug.Log("캐릭터 구매 성공");
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    void InitAbility()
    {
        float nodeTimer = 0.2f;
        float interval = 0.1f;
        int index = 0;
        if (friend.gameAbility != null)
        {
            for (int i = 0; i < friend.gameAbility.Length; i++)
            {
                AbilityNode node = Instantiate(abilityPrefab, abilityContentTr).GetComponent<AbilityNode>();

                switch (friend.gameAbility[i].type)
                {
                    case GameAbilityType.ExpBonus:
                        node.abilityText.text = "경험치 추가 획득";
                        node.abilityImg.sprite = expSpr;
                        break;
                    case GameAbilityType.TalentBonus:
                        node.abilityText.text = "달란트 추가 획득";
                        node.abilityImg.sprite = talentSpr;
                        break;
                    case GameAbilityType.HeartBonus:
                        node.abilityText.text = "하트풍선 출현 빈도 증가";
                        node.abilityImg.sprite = heartSpr;
                        break;
                    case GameAbilityType.ScoreBonus:
                        node.abilityText.text = "퀴즈 점수 추가 획득";
                        node.abilityImg.sprite = scoreSpr;
                        break;
                }

                float curAbilityValue = friend.gameAbility[i].startValue / 100.0f;
                node.fullValue = friend.gameAbility[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;

                if (index % 2 == 0)
                {
                    node.GetComponent<Image>().enabled = false;
                }

                index++;

            }
        }

        if (friend.bibleAbilitiy != null)
        {
            for (int i = 0; i < friend.bibleAbilitiy.Length; i++)
            {
                AbilityNode node = Instantiate(abilityPrefab, abilityContentTr).GetComponent<AbilityNode>();
                float curAbilityValue = friend.bibleAbilitiy[i].startValue / 100.0f;

                node.abilityText.text = friend.bibleAbilitiy[i].sectionNameKor;
                node.fullValue = friend.bibleAbilitiy[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;

                if (index % 2 == 0)
                {
                    node.GetComponent<Image>().enabled = false;
                }
                node.abilityImg.sprite = sectionSpr;
                index++;
            }
        }
    }

    internal IEnumerator IGetUserData()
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
                //Debug.Log("유저 데이터 가져오기 성공");
            }
            else
                isNetworking = false;

            // 재화, 레벨, 경험치 새로고침
            FindObjectOfType<Store>().RefreshUI();
            FindObjectOfType<GameManager>().UpdateUserMoney();
            // 유저 프렌드 리프레시
            StartCoroutine(IGetUserFriend());
        }
        else
            isNetworking = false;
    }

    public IEnumerator IGetUserFriend()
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
                //Debug.Log("유저 친구 데이터 가져오기 성공");
            }
            else
                isNetworking = false;

            // 상품 리프레시
            pageNode.InitProduct();
            GetComponent<UIPopup>().Hide();
        }
        else
            isNetworking = false;
    }
}
