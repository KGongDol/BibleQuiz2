using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class CommunityNode : MonoBehaviour
{
    public AnimationCurve animCurve;
    UIButton myBtn;

    public TextMeshProUGUI noTxt;
    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI typeTxt;
    public TextMeshProUGUI conditionTxt;
    public TextMeshProUGUI memberTxt;
    public TextMeshProUGUI totalScoreTxt;
    public TextMeshProUGUI levelTxt;

    internal Community community;
    public Image logoImg;
    void Start()
    {
        GetComponent<RectTransform>().localScale = Vector2.zero;

        myBtn = GetComponent<UIButton>();
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 공동체 정보 팝업창 띄우기
            ShowCommunityInfo();
        });

        StartCoroutine(IPlayAnimOn());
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

    void ShowCommunityInfo()
    {
        UIPopup popup = UIPopup.GetPopup("CommunityInfoPopup");
        if(popup != null)
        {
            CommunityInfo info = popup.GetComponent<CommunityInfo>();
            info.community = community;
            info.nameTxt.text = community.name;
            info.introduceTxt.text = community.introduce;
            info.levelTxt.text =  "Lv " + community.level.ToString();
            info.typeTxt.text = community.commuTypeKor.ToString();
            if(community.condition)
                info.conditionTxt.text = LocalizationTable.Get("community.join.immediate");
            else
                info.conditionTxt.text = LocalizationTable.Get("community.join.approval");

            info.totalScoreTxt.text = community.totalScore.ToString("#,##0");

            community.gameAbility = new GameAbility[4];

            if (community.level == 1)
            {
                // 경험치
                community.gameAbility[0] = new GameAbility();
                community.gameAbility[0].type = GameAbilityType.ExpBonus;
                community.gameAbility[0].startValue = 0.6f;
                community.gameAbility[0].endValue = 0.6f;

                // 점수
                community.gameAbility[1] = new GameAbility();
                community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                community.gameAbility[1].startValue = 0.5f;
                community.gameAbility[1].endValue = 0.5f;

                // 달란트
                community.gameAbility[2] = new GameAbility();
                community.gameAbility[2].type = GameAbilityType.TalentBonus;
                community.gameAbility[2].startValue = 1.0f;
                community.gameAbility[2].endValue = 1.0f;

                // 하트
                community.gameAbility[3] = new GameAbility();
                community.gameAbility[3].type = GameAbilityType.HeartBonus;
                community.gameAbility[3].startValue = 0f;
                community.gameAbility[3].endValue = 0f;
            }
            else if (community.level == 2)
            {
                // 경험치
                community.gameAbility[0] = new GameAbility();
                community.gameAbility[0].type = GameAbilityType.ExpBonus;
                community.gameAbility[0].startValue = 1.0f;
                community.gameAbility[0].endValue = 1.0f;

                // 점수
                community.gameAbility[1] = new GameAbility();
                community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                community.gameAbility[1].startValue = 1.0f;
                community.gameAbility[1].endValue = 1.0f;

                // 달란트
                community.gameAbility[2] = new GameAbility();
                community.gameAbility[2].type = GameAbilityType.TalentBonus;
                community.gameAbility[2].startValue = 3.0f;
                community.gameAbility[2].endValue = 3.0f;

                // 하트
                community.gameAbility[3] = new GameAbility();
                community.gameAbility[3].type = GameAbilityType.HeartBonus;
                community.gameAbility[3].startValue = 0.2f;
                community.gameAbility[3].endValue = 0.2f;
            }
            else if (community.level == 3)
            {
                // 경험치
                community.gameAbility[0] = new GameAbility();
                community.gameAbility[0].type = GameAbilityType.ExpBonus;
                community.gameAbility[0].startValue = 1.5f;
                community.gameAbility[0].endValue = 1.5f;

                // 점수
                community.gameAbility[1] = new GameAbility();
                community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                community.gameAbility[1].startValue = 2.0f;
                community.gameAbility[1].endValue = 2.0f;

                // 달란트
                community.gameAbility[2] = new GameAbility();
                community.gameAbility[2].type = GameAbilityType.TalentBonus;
                community.gameAbility[2].startValue = 6.0f;
                community.gameAbility[2].endValue = 6.0f;

                // 하트
                community.gameAbility[3] = new GameAbility();
                community.gameAbility[3].type = GameAbilityType.HeartBonus;
                community.gameAbility[3].startValue = 0.5f;
                community.gameAbility[3].endValue = 0.5f;
            }
            else if (community.level == 4)
            {
                // 경험치
                community.gameAbility[0] = new GameAbility();
                community.gameAbility[0].type = GameAbilityType.ExpBonus;
                community.gameAbility[0].startValue = 2.1f;
                community.gameAbility[0].endValue = 2.1f;

                // 점수
                community.gameAbility[1] = new GameAbility();
                community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                community.gameAbility[1].startValue = 4.0f;
                community.gameAbility[1].endValue = 4.0f;

                // 달란트
                community.gameAbility[2] = new GameAbility();
                community.gameAbility[2].type = GameAbilityType.TalentBonus;
                community.gameAbility[2].startValue = 10.0f;
                community.gameAbility[2].endValue = 10.0f;

                // 하트
                community.gameAbility[3] = new GameAbility();
                community.gameAbility[3].type = GameAbilityType.HeartBonus;
                community.gameAbility[3].startValue = 1.0f;
                community.gameAbility[3].endValue = 1.0f;
            }
            else if (community.level == 5)
            {
                // 경험치
                community.gameAbility[0] = new GameAbility();
                community.gameAbility[0].type = GameAbilityType.ExpBonus;
                community.gameAbility[0].startValue = 3.0f;
                community.gameAbility[0].endValue = 3.0f;

                // 점수
                community.gameAbility[1] = new GameAbility();
                community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                community.gameAbility[1].startValue = 8.0f;
                community.gameAbility[1].endValue = 8.0f;

                // 달란트
                community.gameAbility[2] = new GameAbility();
                community.gameAbility[2].type = GameAbilityType.TalentBonus;
                community.gameAbility[2].startValue = 15.0f;
                community.gameAbility[2].endValue = 15.0f;

                // 하트
                community.gameAbility[3] = new GameAbility();
                community.gameAbility[3].type = GameAbilityType.HeartBonus;
                community.gameAbility[3].startValue = 1.6f;
                community.gameAbility[3].endValue = 1.6f;
            }

            for (int i =0; i< community.gameAbility.Length; i++)
            {
                if (community.gameAbility[i].startValue <= 0)
                    continue;

                GameAbility ga = community.gameAbility[i];

                if(ga.type == GameAbilityType.TalentBonus)
                {
                    info.talentAbility.text = LocalizationTable.Get("friend.ability.talent_bonus") + ga.startValue + "%";
                }
                else if(ga.type == GameAbilityType.ScoreBonus)
                {
                    info.talentAbility.text = LocalizationTable.Get("friend.ability.score_bonus") + ga.startValue + "%";
                }
                else if(ga.type == GameAbilityType.ExpBonus)
                {
                    info.talentAbility.text = LocalizationTable.Get("friend.ability.exp_bonus") + ga.startValue + "%";
                }
                else if(ga.type == GameAbilityType.HeartBonus)
                {
                    info.talentAbility.text = LocalizationTable.Get("friend.ability.balloon_bonus") + ga.startValue + "%";
                }
            }


            info.curMember = community.curMember;
            info.maxMember = community.maxMember;
            info.memberTxt.text = community.curMember + " / " + community.maxMember;
            info.leaderNo = community.leaderNo;
            info.no = community.no;
            info.markImg.sprite = FindObjectOfType<CommunityView>().markSprite[community.mark];
            popup.Show();
        }
    }
}