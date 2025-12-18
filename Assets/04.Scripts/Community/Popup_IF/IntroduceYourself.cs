using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;
using System.Text.RegularExpressions;

public class IntroduceYourself : MonoBehaviour
{
    public TMP_InputField introduceField;
    public TextMeshProUGUI introduceText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    internal CommunityInfo commuInfo;

    string myStr;
    bool isFocused = false;

    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 자기소개 버튼에 텍스트 넣기
            commuInfo.introduceYourselfTxt.text = introduceText.text;
            commuInfo.introduceYourselfTxt.color = Color.black;
            GetComponent<UIPopup>().Hide();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        introduceField.onValueChanged.AddListener(delegate
        {
            introduceField.text = Regex.Replace(introduceField.text, @"[']", string.Empty, RegexOptions.Singleline);
            myStr = introduceField.text;
        });

        introduceField.onSubmit.AddListener(delegate
        {
            // 자기소개 버튼에 텍스트 넣기
            commuInfo.introduceYourselfTxt.text = introduceText.text;
            commuInfo.introduceYourselfTxt.color = Color.black;
            GetComponent<UIPopup>().Hide();
        });
    }

    private void Update()
    {
        if (!introduceField.isFocused && !isFocused)
        {
            introduceField.ActivateInputField();
        }

        if (introduceField.isFocused)
            isFocused = true;
    }
}
