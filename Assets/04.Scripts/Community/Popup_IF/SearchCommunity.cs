using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using System.Text.RegularExpressions;

public class SearchCommunity : MonoBehaviour
{
    public TMP_InputField searchField;
    public TextMeshProUGUI searchText;
    public UIButton searchBtn;
    public UIButton cancelBtn;

    public Image realBack; 
    public TextMeshProUGUI realText;

    string prevSearchWord;
    bool isFocused = false;

    void Start()
    {
        searchBtn.Interactable = false;
        CommunityView commuView = FindObjectOfType<CommunityView>();

        searchBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            commuView.PageSet(searchField.text);
            GetComponent<UIPopup>().Hide();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        searchField.text = commuView.searchRecord;
    }

    string myStr;

    private void Update()
    {
        if (!searchField.isFocused && !isFocused)
        {
            searchField.ActivateInputField();
            realBack.color = Color.gray;
        }
        else
            realBack.color = Color.white;
        if (searchField.isFocused)
            isFocused = true;
        // 인풋필드 즉시 반응 오게 만드는 방법 : searchField와 searchText를 둘 다 활용해야 함.
        if (prevSearchWord != searchText.text)
        {
            searchField.text = searchField.text.Trim();

            Regex regex = new Regex(@"[가-힣a-zA-Z0-9]{2,12}$"); // 2글자이상 12글자이하
            myStr = Regex.Replace(searchText.text, @"[^가-힣a-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);
            myStr = myStr.Replace("<u>", string.Empty);
            myStr = myStr.Replace("</u>", string.Empty);

            realText.text = myStr;
            if (!regex.IsMatch(myStr))
                searchBtn.Interactable = false;
            else
                searchBtn.Interactable = true;

            prevSearchWord = searchText.text;
        }
    }
}