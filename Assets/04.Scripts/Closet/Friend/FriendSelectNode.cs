using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;
using UnityEngine.Networking;

public class FriendSelectNode : MonoBehaviour
{
    public AnimationCurve animCurve;
    public Image friendSelectImg;
    UIButton myBtn;

    internal UserFriend userFriend;
    Coroutine removeCo;
    void Start()
    {
        StartCoroutine(IPlayAnimOn());
        myBtn = GetComponent<UIButton>();
        if(myBtn != null)
        {
            myBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                myBtn.enabled = false;

                // DB DeskIndex -1로 변경
                if(removeCo == null)
                { 
                    removeCo = StartCoroutine(IRequestRemoveFriendAssigned());
                    GlobalValue.HapticVibration();
                }

            });
        }
    }
    
    IEnumerator IRequestRemoveFriendAssigned()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_UserFriendNo", userFriend.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RemoveAssignFriendUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 교실 배치에서 제거
                RemoveFriendAtClass();
                StartCoroutine(IGetUserFriend());
            }
        }
    }

    void RemoveFriendAtClass()
    {
        int targetIndex = userFriend.deskIndex;

        ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
        int childCount = closetFriend.themesContentTr.childCount;

        for (int i = 0; i < childCount; i++)
        {
            if(closetFriend.themesContentTr.GetChild(i).gameObject.activeSelf)
            {
                ThemeUI themeUI = closetFriend.themesContentTr.GetChild(i).GetComponentInChildren<ThemeUI>();
                if(themeUI != null)
                {
                    Transform friend = themeUI.deskGroup.GetChild(targetIndex-1).Find("friend");
                    if(friend != null)
                    {
                        Destroy(friend.gameObject);
                    }
                }
            }
        }
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }

    // Select Node 제거
    IEnumerator IPlayAnimOff() 
    {
        float timer = 1.0f;
        while(true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if(timer <= 0.0f)
            {
                Destroy(gameObject);
                yield break;
            }

            timer -= Time.deltaTime * 5;
            yield return null;
        }
    }

    public IEnumerator IGetUserFriend()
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

                var N = SimpleJSON.JSON.Parse(sz);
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
                }

                // Select Node 제거
                StartCoroutine(IPlayAnimOff());
                ClosetFriend closetFriend = GameObject.Find("View - Friend").GetComponent<ClosetFriend>();
                closetFriend.InitFriendCardNode();
                FindObjectOfType<FriendManager>().InitFriend();
            }
        }
    }
}
