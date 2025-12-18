using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class BuffNode : MonoBehaviour
{
    UIButton buffBtn; // 버프 버튼을 누르면 설명 띄우기

    public TextMeshProUGUI chanceText;
    public TextMeshProUGUI effectText;
    
    internal int chance;
    internal float effect;

    public Sprite talentBuffSpr;
    public Sprite heartBuffSpr;
    public Sprite expBuffSpr;
    public Sprite scoreBuffSpr;

    internal Buff buff = Buff.Talent;

    private void Awake()
    {
        buffBtn = GetComponent<UIButton>();
    }

    void Start()
    {
        chanceText.text = chance.ToString();
        effectText.text = (effect * 100) + "%";

        buffBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SpecialAbilityInfo");
            if (popup != null)
            {
                SpecialAbilityInfoPopup infoNode = popup.GetComponent<SpecialAbilityInfoPopup>();

                switch(buff)
                {
                    case Buff.Talent:
                        infoNode.saNameText.text = "달란트 획득률 상승";
                        infoNode.saDespText.text = "<color=red>" + chance + "회</color> 동안 퀴즈를 도전하면 획득하는 달란트가 <color=red>" + (effect*100) + "%</color> 만큼 증가합니다.";
                        infoNode.saNameText.fontSize = 50;
                        infoNode.saDespText.fontSize = 40;
                        break;
                }
                
                RectTransform rect = buffBtn.GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x;
                float posY = rect.position.y;
                infoNode.contentBoxRect.position = new Vector2(posX + (rect.sizeDelta.x / 2), posY + (rect.sizeDelta.y));

                popup.Show();
            }
        });
    }
}
