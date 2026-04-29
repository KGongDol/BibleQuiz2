using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class AttachNode : MonoBehaviour
{
    public TextMeshProUGUI countText;
    public Image attachImg;
    public UIButton myBtn;
    public GameObject dummy;
    public GameObject checkObj;

    public Image backgroundImg;
    public GameObject effect_1;
    public GameObject effect_2;
    public GameObject effect_3;

    public string attachName;
    public string category;

    internal bool isAddress = false;
    private void OnDestroy()
    {
        if (attachImg.sprite != null && isAddress)
            Addressables.Release(attachImg.sprite);
    }
    void Start()
    {
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("AttachInfo");
            if(popup != null)
            {
                AttachInfoPopup infoNode = popup.GetComponent<AttachInfoPopup>();
                infoNode.nameText.text = attachName;
                infoNode.categoryText.text = "[" + category + "]";
                infoNode.attachImg.sprite = attachImg.sprite;
                infoNode.attachImg.rectTransform.sizeDelta = new Vector2(100, 100);
                if (category == "의상")
                {
                    infoNode.dummy.SetActive(true);
                }
                else
                    infoNode.dummy.SetActive(false);

                RectTransform rect = GetComponent<RectTransform>();

                // 노드 가운데 포지션 구하기
                float posX = rect.position.x - (Screen.width / 2); 
                float posY = rect.position.y - (Screen.height / 2);

                infoNode.contentBoxRect.anchoredPosition = new Vector2(posX + (rect.sizeDelta.x/2), posY + (rect.sizeDelta.y/2));
                //Debug.Log(infoNode.contentBoxRect.anchoredPosition);

                popup.Show();
            }
        });  
    }
}
