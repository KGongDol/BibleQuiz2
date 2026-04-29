using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;

public static class LocalizationTable
{
    /// <summary>
    /// 테이블이 새로 로드됐을 때 발생. LocalizedText가 구독해서 텍스트를 갱신합니다.
    /// </summary>
    public static event System.Action OnTableLoaded;

    private static Dictionary<string, string> _table = new Dictionary<string, string>();
    private static bool _isLoaded = false;

    // -------------------------------------------------------
    // 언어 코드 → 파일명 매핑
    // -------------------------------------------------------
    private static string FileNameOf(Language lang)
    {
        switch (lang)
        {
            case Language.English:           return "en";
            case Language.ChineseTraditional:return "zh-TW";
            case Language.Japanese:          return "ja";
            default:                         return "ko";
        }
    }

    // -------------------------------------------------------
    // 로드 (LanguageManager.SetLanguage / LoadSavedLanguage 에서 호출)
    // -------------------------------------------------------
    public static void Load(Language lang)
    {
        string fileName = FileNameOf(lang);
        TextAsset asset = Resources.Load<TextAsset>($"Localization/{fileName}");

        if (asset == null)
        {
            Debug.LogWarning($"[LocalizationTable] '{fileName}.json' 없음 → 한국어로 폴백");
            asset = Resources.Load<TextAsset>("Localization/ko");
        }

        if (asset == null)
        {
            Debug.LogError("[LocalizationTable] ko.json도 없습니다. Localization 폴더를 확인하세요.");
            return;
        }

        _table.Clear();
        var json = JSON.Parse(asset.text);
        foreach (var kv in json)
            _table[kv.Key] = kv.Value.Value;

        _isLoaded = true;
        OnTableLoaded?.Invoke();
        Debug.Log($"[LocalizationTable] 로드 완료 → {fileName} ({_table.Count}개 키)");
    }

    // -------------------------------------------------------
    // 번역 조회
    // -------------------------------------------------------
    /// <summary>
    /// key에 해당하는 번역 문자열을 반환합니다.
    /// 없으면 key 자체를 반환합니다. (오타 확인 용이)
    /// </summary>
    public static string Get(string key)
    {
        if (!_isLoaded)
            Load(GlobalValue.g_Language);

        if (_table.TryGetValue(key, out string value))
            return value;

        Debug.LogWarning($"[LocalizationTable] 키 없음: '{key}'");
        return key;
    }

    /// <summary>
    /// string.Format 패턴 지원 버전.
    /// 예: LocalizationTable.Get("quiz.score_format", score)
    /// </summary>
    public static string Get(string key, params object[] args)
    {
        string raw = Get(key);
        try { return string.Format(raw, args); }
        catch { return raw; }
    }
}
