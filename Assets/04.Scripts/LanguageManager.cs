using UnityEngine;

public static class LanguageManager
{
    /// <summary>
    /// 언어가 변경될 때 발생하는 이벤트.
    /// UI 텍스트 갱신이 필요한 컴포넌트에서 구독하세요.
    /// </summary>
    public static event System.Action<Language> OnLanguageChanged;

    /// <summary>
    /// 언어 변경. PlayerPrefs 저장 + 이벤트 발행.
    /// </summary>
    public static void SetLanguage(Language lang)
    {
        GlobalValue.g_Language = lang;
        PlayerPrefs.SetInt("Language", (int)lang);
        LocalizationTable.Load(lang);
        OnLanguageChanged?.Invoke(lang);
    }

    /// <summary>
    /// 앱 시작 시 저장된 언어 불러오기.
    /// GlobalValue Awake 또는 TitleManager Start에서 호출하세요.
    /// </summary>
    public static void LoadSavedLanguage()
    {
        GlobalValue.g_Language = (Language)PlayerPrefs.GetInt("Language", (int)Language.None);
        if (GlobalValue.g_Language != Language.None)
            LocalizationTable.Load(GlobalValue.g_Language);
    }

    /// <summary>
    /// 현재 언어 코드 반환. (예: "ko", "en", "zh", "ja")
    /// 서버 요청이나 로컬라이징 키 조합 시 활용하세요.
    /// </summary>
    public static string GetLanguageCode()
    {
        switch (GlobalValue.g_Language)
        {
            case Language.English:  return "en";
            case Language.ChineseTraditional: return "zh-TW";
            case Language.Japanese: return "ja";
            default:                return "ko";
        }
    }
}
