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
        // ¿Œ«≤« µÂ ¡ÔΩ√ π›¿¿ ø¿∞‘ ∏∏µÂ¥¬ πÊπ˝ : searchFieldøÕ searchText∏¶ µ— ¥Ÿ »∞øÎ«ÿæﬂ «‘.
        if (prevSearchWord != searchText.text)
        {
            searchField.text = searchField.text.Trim();

            Regex regex = new Regex(@"[∞°-∆Ra-zA-Z0-9]{2,12}$"); // 2±€¿⁄¿ÃªÛ 12±€¿⁄¿Ã«œ
            myStr = Regex.Replace(searchText.text, @"[^∞°-∆Ra-zA-Z0-9§°-§æ§ø-§”<u></u>]", string.Empty, RegexOptions.Singleline);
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