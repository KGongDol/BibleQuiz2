using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using UnityEngine.Networking;

public class RestoreAccount : MonoBehaviour
{
    public UIButton okBtn;
    public UIButton restoreBtn;

    internal int userNo;
    internal string id;
    internal string nickname;
    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {

#if UNITY_IOS
            FindObjectOfType<TitleManager>().AppleLogout();
#else
            FindObjectOfType<TitleManager>().GoogleLogout();
#endif

            GetComponent<UIPopup>().Hide();
        });

        restoreBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestRestoreAccount());
        });
    }

    // ��������
    IEnumerator IRequestRestoreAccount()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", userNo);
        form.AddField("Input_Id", id);
        form.AddField("Input_Nickname", nickname);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RestoreAccountUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // ���������� ������ �����Ǿ����ϴ�.
                UIPopup popup = UIPopup.GetPopup("RestoreAccountAlarm");
                if(popup != null)
                {
                    popup.Show();
                    GetComponent<UIPopup>().Hide();
                }
            }
        }
    }
}
