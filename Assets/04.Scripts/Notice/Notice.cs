using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;

public class Notice : MonoBehaviour
{
    [SerializeField]
    private string url;
    public WebViewObject noticeWebViewObj;
    public RectTransform baseRect;
    public UIButton closeBtn;

    public Image loadImg;

    void Start()
    {
        closeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        baseRect.sizeDelta = new Vector2(Screen.width * 0.9f, Screen.height * 0.7f);
        //WebView_Show(url);
    }

    private void Update()
    {
        loadImg.rectTransform.Rotate(new Vector3(0,0, -360 * Time.deltaTime));    
    }

    public void WebView_Hide()
    {
        url = string.Empty;
        if (noticeWebViewObj != null)
            Destroy(noticeWebViewObj);
    }

    public void WebView()
    {
        int[] margins = new int[4];
        Vector3[] coners = new Vector3[4];

        // 캔버스 모드가 Overlay일 경우에는 GetWorldCorners시 위치가 그대로 찍힌다.
        baseRect.GetWorldCorners(coners);

        margins[0] = (int)coners[0].x;
        margins[1] = (int)(Screen.height - coners[2].y);
        margins[2] = (int)(Screen.width - coners[2].x);
        margins[3] = (int)coners[0].y;

        //margins[0] = 0;
        //margins[1] = 0;
        //margins[2] = 0;
        //margins[3] = 0;

        Debug.LogWarning("margins 0 : " + margins[0] + "\nmargins 1 : " + margins[1] + "\nmargins 2 : " + margins[2] + "\nmargins 3 : " + margins[3]);

        noticeWebViewObj = (new GameObject("WebViewObject")).AddComponent<WebViewObject>();
        noticeWebViewObj.Init(
            ld: (msg) => Debug.Log(string.Format("CallOnLoaded[{0}]", msg)),
            enableWKWebView: true);

        noticeWebViewObj.LoadURL(url);
        
        noticeWebViewObj.SetMargins(margins[0], margins[1], margins[2], margins[3]);
        noticeWebViewObj.SetVisibility(true);
    }
}
