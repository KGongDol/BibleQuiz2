using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using System.Text.RegularExpressions;

public class RegistCommunityName : MonoBehaviour
{
    public TMP_InputField nameField;
    public TextMeshProUGUI nameText;
    public UIButton okBtn;
    public UIButton cancelBtn;

    public Image realBack;
    public TextMeshProUGUI realText;
    public TextMeshProUGUI warningText;

    internal CreateCommunity createCommu;
    
    string prevName;
    string myStr;

    //Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
    Color enableColor = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);

    bool result;
    bool isOverlapNick;
    bool isCheck = false;
    bool isFocused = false;
    void Start()
    {
        okBtn.Interactable = false;
        nameText.text = createCommu.nameText.text;

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            createCommu.nameText.text = nameText.text;
            createCommu.isNameCheck = true;
            GetComponent<UIPopup>().Hide();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        nameField.onValueChanged.AddListener(delegate
        {
            realText.color = Color.black;
        });
    }

    private void Update()
    {
        if (!nameField.isFocused && !isFocused)
        {
            nameField.ActivateInputField();
        }

        if (nameField.isFocused)
            isFocused = true;

        // ÀÎÇ²ÇÊµå Áï½Ã ¹ÝÀÀ ¿À°Ô ¸¸µå´Â ¹æ¹ý : searchField¿Í searchText¸¦ µÑ ´Ù È°¿ëÇØ¾ß ÇÔ.
        if (prevName != nameText.text)
        {
            isCheck = false;
            nameField.text = nameField.text.Trim();

            if (string.IsNullOrWhiteSpace(nameField.text))
            {
                // ´Ð³×ÀÓ ÀÔ·Â¶õ
                warningText.gameObject.SetActive(true);
                warningText.text = "ÀÌ¸§À» ÀÔ·ÂÇØÁÖ¼¼¿ä.";
                realBack.color = Color.white;
                result = false;
            }

            Regex regex = new Regex(@"^[°¡-ÆRa-zA-Z][°¡-ÆRa-zA-Z0-9]{1,11}$"); // 2±ÛÀÚÀÌ»ó 12±ÛÀÚÀÌÇÏ
            myStr = Regex.Replace(nameText.text, @"[^°¡-ÆRa-zA-Z0-9¤¡-¤¾¤¿-¤Ó<u></u>]", string.Empty, RegexOptions.Singleline);
            myStr = myStr.Replace("<u>", string.Empty);
            myStr = myStr.Replace("</u>", string.Empty);

            realText.text = myStr;
            if (regex.IsMatch(myStr))
            {
                // Á¤±Ô½Ä ´Ð³×ÀÓ ¸ÅÄ¡µÇ´Â °æ¿ì
                // Áßº¹°Ë»ç
                // ¾Æ·¡ ÄÚµå´Â À¥ ÄÚ·çÆ¾¿¡¼­ µ¿ÀÛ
                StartCoroutine(ICheckOverlapCommuName(myStr));
                result = true;
            }
            else
            {
                // Á¤±Ô½Ä ´Ð³×ÀÓ ¸ÅÄ¡µÇÁö ¾Ê´Â °æ¿ì
                warningText.gameObject.SetActive(true);
                warningText.text = "¼ýÀÚ·Î ½ÃÀÛÇÏÁö ¾Ê´Â 2~12±æÀÌÀÇ ÇÑ±Û ¹× ¿µ¹® ´ë¼Ò¹®ÀÚ";
                realBack.color = Color.white;
                result = false;
            }

            prevName = nameText.text;
        }

        if (result && !isOverlapNick && isCheck)
            okBtn.Interactable = true;
        else
            okBtn.Interactable = false;
    }

    IEnumerator ICheckOverlapCommuName(string commuName)
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_CommuName", commuName.Trim());
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.CheckOverlapCommuNameUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("NickName already exist"))
            {
                // Áßº¹µÇ´Â ´Ð³×ÀÓÀÏ °æ¿ì
                warningText.text = "ÀÌ¹Ì Á¸ÀçÇÏ´Â ´Ð³×ÀÓ ÀÔ´Ï´Ù.";
                realBack.color = Color.white;
                isOverlapNick = true;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // »ç¿ë°¡´ÉÇÑ ´Ð³×ÀÓÀÏ °æ¿ì
                warningText.text = "»ç¿ë °¡´ÉÇÑ ´Ð³×ÀÓ ÀÔ´Ï´Ù.";
                realBack.color = enableColor;
                isOverlapNick = false;
            }
        }

        isCheck = true;
        yield break;
    }
}
