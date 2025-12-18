using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class AttachInfoPopup : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI categoryText;
    public Image attachImg;
    public GameObject dummy;
    public UIButton myBtn;
    public RectTransform contentBoxRect;

    public RectTransform containerRect;

    void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.2f);
    }

    void Start()
    {
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });  
    }
}
