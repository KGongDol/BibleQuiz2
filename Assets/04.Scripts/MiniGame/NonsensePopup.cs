using UnityEngine;
using Doozy.Engine.UI;
using TMPro;

public class NonsensePopup : MonoBehaviour
{
    public UIButton okBtn;
    public TextMeshProUGUI guideText;
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.9f);
    }

    void Start()
    {
        if(GlobalValue.userData.isNonsense == true)
        {
            guideText.text = "오늘 이미 수행한 미션입니다.\n미션을 진행하더라도 보상은 얻을 수 없습니다.";
        }

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
            FindObjectOfType<GameManager>().TakeMoneyBack(GameObject.Find("MasterCanvas").transform.Find("UIView - PuzzleBalloon").transform);
        });     
    }
}