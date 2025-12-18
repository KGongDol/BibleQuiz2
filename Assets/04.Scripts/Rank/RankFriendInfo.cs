using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class RankFriendInfo : MonoBehaviour
{
    public Sprite[] abilitySprs;

    public TextMeshProUGUI friendName;
    public TextMeshProUGUI friendLevel;
    public Image friendImg;
    public UIButton exitBtn;
    public Transform contentTr;
    public GameObject abilityNode;
    public Image levelGauge;
    internal Friend friend;
    internal int level;

    public TextMeshProUGUI characTypeText;
    public TextMeshProUGUI specialAbilityText;

    public UIButton characTypeHelpBtn;
    public UIButton specialAbilityHelpBtn;

    internal SpecialAbility sa;
    internal CharacType characType;

    public RectTransform containerRect;
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        sa = friend.specialAbility;
        characType = friend.characType;

        exitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        characTypeHelpBtn.OnClick.OnTrigger.Event.AddListener(() =>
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

                RectTransform rect = characTypeHelpBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;

                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2), posY + (rect.sizeDelta.y / 2) -30);

                popup.Show();
            }
        });

        specialAbilityHelpBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if (popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();
                infoNode.saNameText.text = ((SpecialAbilityKor)sa).ToString();

                switch (sa)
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

                RectTransform rect = specialAbilityHelpBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;
                //Debug.Log(posX);
                //Debug.Log(posY);
                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2), posY + (rect.sizeDelta.y / 2) - 30);

                popup.Show();
            }
        });

        InitAbility();

        levelGauge.fillAmount = (float)level / 10.0f;
    }

    void InitAbility()
    {
        float nodeTimer = 0.2f;
        float interval = 0.1f;

        if (friend.gameAbility != null)
        {
            for (int i = 0; i < friend.gameAbility.Length; i++)
            {
                AbilityNode node = Instantiate(abilityNode, contentTr).GetComponent<AbilityNode>();
                node.abilityImg.sprite = abilitySprs[4];
                switch (friend.gameAbility[i].type)
                {
                    case GameAbilityType.ExpBonus:
                        node.abilityImg.sprite = abilitySprs[2];
                        node.abilityText.text = "경험치 획득 증가 +";
                        break;
                    case GameAbilityType.TalentBonus:
                        node.abilityImg.sprite = abilitySprs[0];
                        node.abilityText.text = "달란트 획득 증가 +";
                        break;
                    case GameAbilityType.HeartBonus:
                        node.abilityImg.sprite = abilitySprs[3];
                        node.abilityText.text = "하트풍선 등장 확률 증가 +";
                        break;
                    case GameAbilityType.ScoreBonus:
                        node.abilityImg.sprite = abilitySprs[1];
                        node.abilityText.text = "점수 획득 증가 +";
                        break;
                }

                float curAbilityValue = (friend.gameAbility[i].startValue + ((friend.gameAbility[i].endValue - friend.gameAbility[i].startValue) / 9 * (level - 1))) / 100.0f;
                node.abilityText.text += (curAbilityValue * 100).ToString("F1") + "%";
                node.fullValue = friend.gameAbility[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;
            }
        }

        if (friend.bibleAbilitiy != null)
        {
            for (int i = 0; i < friend.bibleAbilitiy.Length; i++)
            {
                AbilityNode node = Instantiate(abilityNode, contentTr).GetComponent<AbilityNode>();
                float curAbilityValue = (friend.bibleAbilitiy[i].startValue + ((friend.bibleAbilitiy[i].endValue - friend.bibleAbilitiy[i].startValue) / 9 * (level - 1))) / 100.0f;
                node.abilityImg.sprite = abilitySprs[4];
                node.abilityText.text = friend.bibleAbilitiy[i].sectionNameKor + " +" + (curAbilityValue * 100).ToString("F1") + "%";
                node.fullValue = friend.bibleAbilitiy[i].endValue / 100.0f;
                node.startValue = curAbilityValue;
                node.timer = nodeTimer;
                nodeTimer += interval;
            }
        }
    }
}
