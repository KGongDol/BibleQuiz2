using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using TMPro;
using Doozy.Engine.UI;

public class MailPopup : MonoBehaviour
{
    public Transform contentTr;
    public GameObject mailPrefab;
    public TextMeshProUGUI mailCountText;
    public UIButton backBtn;
    public UIButton deleteBtn;

    public RectTransform containerRect;

    void OnEnable()
    {
        StartCoroutine(IGetMyMail());
        GlobalValue.ResizeRect(containerRect, 0.8f);
    }

    private void Start()
    {
        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        deleteBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IDeleteMail());
        });
    }

    IEnumerator IDeleteMail()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.DeleteMailUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);    

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetMyMail());
            }
        }
    }

    internal IEnumerator IGetMyMail()
    {
        int childCount = contentTr.childCount;
        for (int i = 0; i < childCount; i++)
            Destroy(contentTr.GetChild(i).gameObject);

        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetMailUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                int noneRead = 0;
                foreach(var n in N["data"])
                {
                    MailNode mail       = Instantiate(mailPrefab, contentTr).GetComponent<MailNode>();
                    
                    mail.no             = n.Value["mail_no"];
                    mail.title          = n.Value["mail_title"];
                    mail.content        = n.Value["mail_content"];
                    mail.receive        = n.Value["mail_receive"];
                    mail.send           = n.Value["mail_send"];
                    mail.sendNickname   = n.Value["nickname"];
                    mail.remainDay      = n.Value["remain"].AsInt;
                    mail.isRead         = System.Convert.ToBoolean(n.Value["mail_read"].AsInt);

                    if (!mail.isRead)
                    {
                        noneRead++;
                    }
                    else
                    {
                        mail.backgroundImg.sprite = mail.readSpr;
                        mail.titleText.color = Color.black;
                        mail.fromText.color = Color.black;
                        mail.expireText.color = Color.black;
                    }

                    var mail_attach = JSON.Parse(n.Value["mail_attach"]);
                    foreach (var nn in mail_attach)
                    {
                        if (nn.Key == "Talent")
                        {
                            mail.talent = nn.Value[0];
                        }
                        else if (nn.Key == "Heart")
                        {
                            mail.heart = nn.Value[0];
                        }
                        else if(nn.Key == "Cloth")
                        {
                            mail.clothes = new int[nn.Value.Count];
                            for(int i =0; i < nn.Value.Count; i++)
                            {
                                mail.clothes[i] = nn.Value[i];
                            }
                        }
                        else if(nn.Key == "Friend")
                        {
                            mail.friends = new int[nn.Value.Count];
                            for (int i = 0; i < nn.Value.Count; i++)
                            {
                                mail.friends[i] = nn.Value[i];
                            }
                        }
                    }

                    mailCountText.text = LocalizationTable.Get("mail.unread_fmt", noneRead.ToString("#,##0"));

                    mail.MailNodeInit();
                }
            }
        }
    }
}
