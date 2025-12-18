using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine.Networking;

public class DeleteAccount : MonoBehaviour
{
    public UIButton okBtn;
    public UIButton cancelBtn;
    public TMP_InputField inputField;

    public TextMeshProUGUI guideText;
    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        okBtn.Interactable = false;

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestDeleteAccount());
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    void Update()
    {
        if (inputField.text == "계정삭제동의")
        {
            okBtn.Interactable = true;
        }
        else
            okBtn.Interactable = false;
    }

    IEnumerator IRequestDeleteAccount()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_No", GlobalValue.userData.no);
        form.AddField("Input_Id", GlobalValue.userData.id);
        form.AddField("Input_Nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestDeleteAccountUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 계정삭제에 성공했습니다. 팝업띄우기
                UIPopup popup = UIPopup.GetPopup("DeleteAccountAlarm");
                if(popup != null)
                {
                    popup.Show();
                }
            }
            else
            {
                // 실패했습니다. 메세지 띄우기
            }
        }
        else
        {

        }
    }
}