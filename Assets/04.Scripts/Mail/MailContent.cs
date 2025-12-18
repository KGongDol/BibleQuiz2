using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using SimpleJSON;

public class MailContent : MonoBehaviour
{
    public RectTransform containerRect;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI contentText;
    public TextMeshProUGUI fromText;

    public UIButton okBtn;
    public UIButton backBtn;

    public Transform contentTr;
    public GameObject attachPrefab;

    internal bool isRead;
    internal int mailNo;

    internal int talent = 0;
    internal int heart = 0;
    internal int[] clothes;
    internal int[] friends;

    bool isNetworking = false;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        OKBtnInit();

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 첨부파일이 있다면 && 읽지 않았다면 : 수령하기 -> 확인
            // 첨부파일이 있다면 && 읽었다면      : 확인
            // 첨부파일이 없다면                  : 확인

            // 이 버튼을 눌렀다면 무조건 isRead -> true로 업데이트 하기
            if(!isRead)
                StartCoroutine(IUpdateMailRead());
            else
                GetComponent<UIPopup>().Hide();
        });

        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    IEnumerator IUpdateMailRead()
    {
        isNetworking = true;

        WWWForm form = new WWWForm();

        form.AddField("Input_MailNo", mailNo);
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        // 첨부된 아이템...

        // talent
        form.AddField("Input_Talent", talent);
        // heart
        form.AddField("Input_Heart", heart);
        // cloth
        if(clothes != null)
        {
            form.AddField("Input_ClothCount", clothes.Length);
            for(int i =0; i < clothes.Length; i++)
            {
                form.AddField("Input_Cloth_" + i, clothes[i]);
            }
        }
        // friend
        if(friends != null)
        {
            form.AddField("Input_FriendCount", friends.Length);
            for(int i =0; i < friends.Length; i++)
            {
                form.AddField("Input_Friend_" + i, friends[i]);
            }
        }

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateMailReadUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                isRead = true;
                // 읽었다면 메일Popup 메일 리스트 다시하기.
                MailPopup mailPop = FindObjectOfType<MailPopup>();
                if(mailPop != null)
                {
                    StartCoroutine(mailPop.IGetMyMail());
                }

                // 현재 팝업의 첨부리스트 확인표시 출력하기.
                ChangeAttachCheck();
                OKBtnInit();
                FindObjectOfType<GameManager>().NewAlarmConfirm();

                // 정보 다시 가져오기는 첨부아이템이 있을 때만...
                if (talent > 0 || heart > 0 || (clothes != null && clothes.Length > 0) || (friends != null && friends.Length > 0) )
                    StartCoroutine(IGetUserData());
                else
                {
                    isNetworking = false;
                    GetComponent<UIPopup>().Hide();
                }
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    IEnumerator IGetUserData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];

                GameManager gm = FindObjectOfType<GameManager>();
                gm.talentText.text = GlobalValue.userData.talent.ToString("#,##0");
                gm.heartText.text = GlobalValue.userData.heart.ToString("#,##0");

                StartCoroutine(IGetUserItem());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    IEnumerator IGetUserItem()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserItemUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                GlobalValue.userItemList.Clear();
                foreach (var n in N["data"])
                {
                    UserItem node = new UserItem();

                    node.no = n.Value["useritem_no"].AsInt;
                    node.itemId = n.Value["useritem_itemid"].AsInt;
                    node.itemType = (ItemType)n.Value["item_type"].AsInt;

                    if (n.Value["useritem_equip"].AsInt == 0)
                        node.isEquip = false;
                    else
                        node.isEquip = true;

                    if (n.Value["item_gender"].AsInt == 0)
                        node.gender = true;
                    else
                        node.gender = false;

                    GlobalValue.userItemList.Add(node);
                }

                StartCoroutine(IGetUserFriend());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    IEnumerator IGetUserFriend()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserFriendUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                GlobalValue.userFriendList.Clear();

                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    UserFriend userFriend = new UserFriend();
                    userFriend.no = n.Value["userfriend_no"].AsInt;
                    userFriend.friendId = n.Value["userfriend_friendid"].AsInt;

                    userFriend.ownerId = n.Value["userfriend_ownerid"].AsInt;
                    userFriend.level = n.Value["userfriend_level"].AsInt;
                    userFriend.deskIndex = n.Value["userfriend_deskindex"].AsInt;
                    for (int i = 0; i < GlobalValue.friendList.Count; i++)
                    {
                        if (userFriend.friendId == GlobalValue.friendList[i].no)
                        {
                            userFriend.friend = GlobalValue.friendList[i];
                        }
                    }

                    GlobalValue.userFriendList.Add(userFriend);
                    isNetworking = false;
                    OKBtnInit();
                }
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    void ChangeAttachCheck()
    {
        int childCount = contentTr.childCount;
        for(int i=0; i < childCount; i++)
        {
            contentTr.GetChild(i).GetComponent<AttachNode>().checkObj.SetActive(true);
        }
    }

    void OKBtnInit()
    {
        int childCount = contentTr.childCount;
        if (childCount > 0 && !isRead)
            okBtn.TextMeshProLabel.text = "모두 수령";
        else
            okBtn.TextMeshProLabel.text = "확인";
    }
}
