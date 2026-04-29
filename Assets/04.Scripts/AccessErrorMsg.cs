using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;
using System.Collections;

public class AccessErrorMsg : MonoBehaviour
{
    public TextMeshProUGUI messageText;
    internal string message = "";

    public UIButton okBtn;

    void Start()
    {
        if (!string.IsNullOrEmpty(message))
            messageText.text = message;
        else
            messageText.text = "서버 접속 장애가 발생했습니다.\n확인을 누르면 앱이 재시작됩니다.";

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 오류 DB등록
            StartCoroutine(IUpdateAcccessErrorLog());
        });
    }

    IEnumerator IUpdateAcccessErrorLog()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_Content", "서버 접속 장애");

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateErrorLogUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 앱 재실행
                UnityEngine.SceneManagement.SceneManager.LoadScene("01.Logo");
            }
            else
            {
                // 앱 재실행
                UnityEngine.SceneManagement.SceneManager.LoadScene("01.Logo");
            }
        }
        else
        {
            // 앱 재실행
            UnityEngine.SceneManagement.SceneManager.LoadScene("01.Logo");
        }
    }
}
