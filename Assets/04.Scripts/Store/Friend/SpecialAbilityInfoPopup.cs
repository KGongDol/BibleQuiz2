using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class SpecialAbilityInfoPopup : MonoBehaviour
{
    public TextMeshProUGUI saNameText;
    public TextMeshProUGUI saDespText;
    public UIButton okBtn;
    public RectTransform contentBoxRect;

    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }
}
