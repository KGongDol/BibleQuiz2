using UnityEngine;
using UnityEngine.UI;

public class SelectLanguageOverlay : MonoBehaviour
{
    public Button btnKor;
    public Button btnEng;
    public Button btnChnTd;
    public Button btnJap;

    void Start()
    {
        btnKor.onClick.AddListener(() => SelectLanguage(Language.Korean));
        btnEng.onClick.AddListener(() => SelectLanguage(Language.English));
        btnChnTd.onClick.AddListener(() => SelectLanguage(Language.ChineseTraditional));
        btnJap.onClick.AddListener(() => SelectLanguage(Language.Japanese));
    }

    void SelectLanguage(Language lang)
    {
        LanguageManager.SetLanguage(lang);
        gameObject.SetActive(false);
    }
}
