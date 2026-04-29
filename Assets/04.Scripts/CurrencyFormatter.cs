using System;
using System.Text;
using System.Globalization;

/// <summary>
/// 클리커 게임 스타일 숫자 표기 유틸리티
/// 0 ~ 999,999     : "999,999"  (쉼표 형식)
/// 1,000,000+      : "1.00A", "999.9A", "1.00B" ...
/// 단위: A=10^6, B=10^9, C=10^12 ... Z=10^81 / AA=10^84, AB=10^87 ...
/// </summary>
public static class CurrencyFormatter
{
    const long THRESHOLD = 1_000_000L; // 표기 전환 기준: 100만

    /// <summary>long 값 → 클리커 표기 문자열</summary>
    public static string Format(long value)
    {
        if (value < 0)         return "-" + Format(-value);
        if (value < THRESHOLD) return value.ToString("N0");

        // 1000씩 나눠서 d가 [1, 1000) 범위에 들어올 때까지 반복
        double d = (double)value;
        int tier = 0;
        while (d >= 1000.0)
        {
            d /= 1000.0;
            tier++;
        }
        // tier 2 → A(10^6), tier 3 → B(10^9), tier 4 → C(10^12) ...
        // suffixIndex: 1=A, 2=B, ..., 26=Z, 27=AA ...
        int suffixIndex = tier - 1;
        string suffix = GetSuffix(suffixIndex);

        // 표시 자릿수: 100 이상이면 정수, 10 이상이면 소수1, 그외 소수2
        string fmt = d >= 100.0 ? "F0" : d >= 10.0 ? "F1" : "F2";
        return d.ToString(fmt) + suffix;
    }

    /// <summary>int 오버로드</summary>
    public static string Format(int value) => Format((long)value);

    // ── suffix 생성 ──────────────────────────────────────────────────
    // index 1→A, 2→B, ..., 26→Z, 27→AA, 28→AB, ..., 702→ZZ, 703→AAA ...
    private static string GetSuffix(int index)
    {
        var sb = new StringBuilder();
        int t = index - 1; // 0-based
        do
        {
            sb.Insert(0, (char)('A' + (t % 26)));
            t = t / 26 - 1;
        }
        while (t >= 0);
        return sb.ToString();
    }

    // ── suffix → index 역변환 (파싱용) ──────────────────────────────
    private static int GetSuffixIndex(string suffix)
    {
        int index = 0;
        foreach (char c in suffix)
            index = index * 26 + (c - 'A' + 1);
        return index;
    }

    /// <summary>
    /// CurrencyFormatter 출력 문자열 → long 역변환
    /// 달란트 증가 애니메이션 등 연속 증가 효과용
    /// </summary>
    public static long Parse(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        s = s.Replace(",", "").Trim();

        // 순수 숫자이면 바로 파싱
        if (long.TryParse(s, out long v)) return v;

        // 숫자 끝 위치 탐색
        int numEnd = 0;
        while (numEnd < s.Length && !char.IsLetter(s[numEnd])) numEnd++;

        if (!double.TryParse(s.Substring(0, numEnd),
                NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) return 0;

        string suffix = s.Substring(numEnd);
        int suffixIndex = GetSuffixIndex(suffix); // 1=A, 2=B ...
        // multiplier = 1000^(suffixIndex + 1)  (A: 1000^2=10^6, B: 1000^3=10^9 ...)
        double multiplier = Math.Pow(1000.0, suffixIndex + 1);
        return (long)(d * multiplier);
    }
}
