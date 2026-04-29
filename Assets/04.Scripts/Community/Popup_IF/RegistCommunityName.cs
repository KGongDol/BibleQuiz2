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

        // 인풋필드 즉시 반응 오게 만드는 방법 : searchField와 searchText를 둘 다 활용해야 함.
        if (prevName != nameText.text)
        {
            isCheck = false;
            nameField.text = nameField.text.Trim();

            if (string.IsNullOrWhiteSpace(nameField.text))
            {
                // 닉네임 입력란
                warningText.gameObject.SetActive(true);
                warningText.text = LocalizationTable.Get("community.name_empty");
                realBack.color = Color.white;
                result = false;
            }

            Regex regex = new Regex(@"^[가-힣a-zA-Z][가-힣a-zA-Z0-9]{1,11}$"); // 2글자이상 12글자이하
            myStr = Regex.Replace(nameText.text, @"[^가-힣a-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);
            myStr = myStr.Replace("<u>", string.Empty);
            myStr = myStr.Replace("</u>", string.Empty);

            realText.text = myStr;
            if (regex.IsMatch(myStr))
            {
                // 정규식 닉네임 매치되는 경우
                // 중복검사
                // 아래 코드는 웹 코루틴에서 동작
                StartCoroutine(ICheckOverlapCommuName(myStr));
                result = true;
            }
            else
            {
                // 정규식 닉네임 매치되지 않는 경우
                warningText.gameObject.SetActive(true);
                warningText.text = LocalizationTable.Get("community.name_invalid");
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
                // 중복되는 닉네임일 경우
                warningText.text = LocalizationTable.Get("community.name_duplicate");
                realBack.color = Color.white;
                isOverlapNick = true;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // 사용가능한 닉네임일 경우
                warningText.text = LocalizationTable.Get("nickname.available");
                realBack.color = enableColor;
                isOverlapNick = false;
            }
        }

        isCheck = true;
        yield break;
    }
}
