using UnityEngine;
using TMPro;

/// <summary>
/// TMP_Text에 부착하면 언어가 바뀔 때 자동으로 텍스트를 갱신합니다.
/// Inspector의 _key 필드에 Localization JSON 키를 입력하세요.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _key;

    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        LocalizationTable.OnTableLoaded += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        LocalizationTable.OnTableLoaded -= Refresh;
    }

    private void Refresh()
    {
        if (string.IsNullOrEmpty(_key)) return;
        _text.text = LocalizationTable.Get(_key);
    }

    /// <summary>
    /// 런타임에서 키를 동적으로 바꿀 때 사용합니다.
    /// </summary>
    public void SetKey(string key)
    {
        _key = key;
        Refresh();
    }
}
