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
        if (message != null || !string.IsNullOrEmpty(message))
        {
            messageText.text = message;
        }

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
