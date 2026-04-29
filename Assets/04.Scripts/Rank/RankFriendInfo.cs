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
                string abilityPrefix = "";
                switch (friend.gameAbility[i].type)
                {
                    case GameAbilityType.ExpBonus:
                        node.abilityImg.sprite = abilitySprs[2];
                        abilityPrefix = LocalizationTable.Get("friend.ability.exp_bonus");
                        break;
                    case GameAbilityType.TalentBonus:
                        node.abilityImg.sprite = abilitySprs[0];
                        abilityPrefix = LocalizationTable.Get("friend.ability.talent_bonus");
                        break;
                    case GameAbilityType.HeartBonus:
                        node.abilityImg.sprite = abilitySprs[3];
                        abilityPrefix = LocalizationTable.Get("friend.ability.balloon_bonus");
                        break;
                    case GameAbilityType.ScoreBonus:
                        node.abilityImg.sprite = abilitySprs[1];
                        abilityPrefix = LocalizationTable.Get("friend.ability.score_bonus");
                        break;
                }

                float curAbilityValue = (friend.gameAbility[i].startValue + ((friend.gameAbility[i].endValue - friend.gameAbility[i].startValue) / 9 * (level - 1))) / 100.0f;
                node.abilityText.text = abilityPrefix + (curAbilityValue * 100).ToString("F1") + "%";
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
