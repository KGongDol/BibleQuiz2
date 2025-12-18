using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;
using System.Text.RegularExpressions;

public class CommunityIntroduce : MonoBehaviour
{
    public TMP_InputField introduceField;
    public TextMeshProUGUI introduceText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    internal TextMeshProUGUI originalText;
    string myStr;
    bool isFocused = false;

    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            originalText.text = introduceText.text;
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
            originalText.text = introduceText.text;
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
