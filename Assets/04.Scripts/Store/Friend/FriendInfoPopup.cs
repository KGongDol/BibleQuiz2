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
                        node.abilityText.text = LocalizationTable.Get("friend.ability.exp_name");
                        node.abilityImg.sprite = expSpr;
                        break;
                    case GameAbilityType.TalentBonus:
                        node.abilityText.text = LocalizationTable.Get("friend.ability.talent_name");
                        node.abilityImg.sprite = talentSpr;
                        break;
                    case GameAbilityType.HeartBonus:
                        node.abilityText.text = LocalizationTable.Get("friend.ability.balloon_name");
                        node.abilityImg.sprite = heartSpr;
                        break;
                    case GameAbilityType.ScoreBonus:
                        node.abilityText.text = LocalizationTable.Get("friend.ability.score_name");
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
            GlobalValue.NotifyCurrencyUpdated();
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
