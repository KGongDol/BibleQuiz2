using UnityEngine;

/// <summary>
/// MasterCanvas에 부착.
/// Safe Area 상단 인셋(노치/Dynamic Island)만큼 Background top 오프셋을 적용합니다.
/// iOS에서는 상단 배너가 로드된 후 AddTopBannerOffset()을 통해 배너 높이만큼 추가로 내립니다.
/// [DefaultExecutionOrder(-1000)] 으로 Doozy보다 먼저 실행됩니다.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class SafeAreaTopApplier : MonoBehaviour
{
    public static SafeAreaTopApplier Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        Debug.Log("[SafeAreaTop] Awake called");
        Apply();
    }

    void Apply()
    {
        Debug.Log($"[SafeAreaTop] Apply - Screen.height={Screen.height}");

        if (Screen.height == 0)
        {
            Debug.LogWarning("[SafeAreaTop] Screen.height==0, skip");
            return;
        }

        // 상단 인셋 = 화면 상단 ~ Safe Area 상단 까지의 픽셀
        float safeTopPx = Screen.height - Screen.safeArea.yMax;

        Debug.Log($"[SafeAreaTop] Screen=({Screen.width}x{Screen.height}) " +
                  $"SafeArea=(x={Screen.safeArea.x},y={Screen.safeArea.y},w={Screen.safeArea.width},h={Screen.safeArea.height}) " +
                  $"safeTopPx={safeTopPx:F1}");

        if (safeTopPx <= 1f)
        {
            Debug.LogWarning($"[SafeAreaTop] safeTopPx={safeTopPx:F1} <= 1, skip (노치 없는 기기 or 에디터)");
            return;
        }

        RectTransform canvasRect = GetComponent<RectTransform>();
        if (canvasRect == null) return;

        // 캔버스 높이 기준으로 픽셀 → 캔버스 단위 변환
        float canvasHeight = canvasRect.rect.height;
        float safeTopCanvas = safeTopPx / Screen.height * canvasHeight;

        // SafeArea 이미지 높이를 safe area 인셋만큼 설정
        Transform safeAreaObj = transform.Find("SafeArea");
        if (safeAreaObj != null)
        {
            RectTransform safeAreaRect = safeAreaObj.GetComponent<RectTransform>();
            if (safeAreaRect != null)
                safeAreaRect.sizeDelta = new Vector2(safeAreaRect.sizeDelta.x, safeTopCanvas);
        }

        // Background top 오프셋 적용 (safe area만큼)
        int applied = ApplyOffsetToBackgrounds(safeTopCanvas);

        Debug.Log($"[SafeAreaTop] safeTopCanvas={safeTopCanvas:F1} canvasHeight={canvasHeight:F0} applied={applied}");
    }

    /// <summary>
    /// iOS 상단 배너 로드 후 호출. Background top을 배너 높이만큼 추가로 내립니다.
    /// </summary>
    public void AddTopBannerOffset(float bannerCanvasHeight)
    {
        int applied = ApplyOffsetToBackgrounds(bannerCanvasHeight);

        // SafeArea 이미지도 배너 높이만큼 확장
        Transform safeAreaObj = transform.Find("SafeArea");
        if (safeAreaObj != null)
        {
            RectTransform safeAreaRect = safeAreaObj.GetComponent<RectTransform>();
            if (safeAreaRect != null)
                safeAreaRect.sizeDelta = new Vector2(safeAreaRect.sizeDelta.x,
                    safeAreaRect.sizeDelta.y + bannerCanvasHeight);
        }

        Debug.Log($"[SafeAreaTop] AddTopBannerOffset={bannerCanvasHeight:F1} applied={applied}");
    }

    private int ApplyOffsetToBackgrounds(float offset)
    {
        int applied = 0;
        foreach (Transform view in transform)
        {
            // QuizHeader: Background should cover the notch area visually.
            // Push the inner content (QuizHeader) down instead of the Background.
            // if (view.name == "View - QuizHeader")
            // {
            //     Transform bgTransform = view.Find("Background");
            //     if (bgTransform != null)
            //     {
            //         Transform contentTransform = bgTransform.Find("QuizHeader");
            //         if (contentTransform != null)
            //         {
            //             RectTransform contentRt = contentTransform.GetComponent<RectTransform>();
            //             if (contentRt != null)
            //             {
            //                 contentRt.offsetMax = new Vector2(contentRt.offsetMax.x, contentRt.offsetMax.y - offset);
            //                 applied++;
            //             }
            //         }
            //     }
            //     continue;
            // }

            Transform bg = view.Find("Background");
            if (bg == null) continue;

            RectTransform rt = bg.GetComponent<RectTransform>();
            if (rt == null) continue;

            rt.offsetMax = new Vector2(rt.offsetMax.x, rt.offsetMax.y - offset);
            applied++;
        }
        return applied;
    }
}
