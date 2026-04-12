using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class FriendManager : MonoBehaviour
{
    public static List<Transform> deskTr = new List<Transform>();

    //public GameObject[] friendPrefabs;
    public static List<FriendController> assignedList = new List<FriendController>();

    public static bool isHeartCollector; // ��Ʈ �ݷ��Ͱ� �ִ���

    // 1. �׸��� ����Ǿ��� ��
    // 1-1. deskTr�� ���� �Ҵ�޾ƾ� �Ѵ�.
    // 1-2. ������ ģ�� Sprite�� ��� �����ϰ� �ٽ� ��ġ�ؾ� �Ѵ�.

    // 2. ģ����ġ�� �������� ��
    // 2-1. deskTr�� ���� �Ҵ���� �ʿ�� ����.
    // 2-2. ������ ģ�� Sprite�� ��� �����ϰ� �ٽ� ��ġ�ؾ� �Ѵ�.

    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero, 15.0f);
            if(hit.transform != null)
            {
                if(hit.transform.tag == "Friend")
                {
                    hit.transform.GetComponent<FriendController>().Interacting();
                    //Debug.Log(hit.transform.GetComponent<FriendController>().friend.name);
                }
            }
        }
    }

    public static void ClearFriendsByChangeTheme() // ����� �׸��� �ٲ� �� ģ���� �ʱ�ȭ
    {
        for (int i =0; i< deskTr.Count; i++)
        {
            Transform destroyTr = deskTr[i].Find("Friend");
            if(destroyTr != null)
            {
                Addressables.ReleaseInstance(destroyTr.gameObject);
                Destroy(destroyTr.gameObject);
            }
        }

        deskTr.Clear();
    }

    // ģ�� ��ġ ��û���� ��, ģ�� ��ġ ���� ��û���� ��, ģ�� ������ ���� ��, ThemeDirector.cs���� SetTheme() ȣ����� ��
    public void InitFriend()
    {
        isHeartCollector = false;

        for (int i = 0; i < deskTr.Count; i++)
        {
            Transform destroyTr = deskTr[i].Find("Friend");
            if (destroyTr != null)
            {
                //Addressables.Release(destroyTr.gameObject.GetComponent<SpriteRenderer>().material);
                Addressables.ReleaseInstance(destroyTr.gameObject);
                Destroy(destroyTr.gameObject);
            }
        }

        assignedList.Clear();


        for (int i = 0; i < GlobalValue.userFriendList.Count; i++)
        {
            if (GlobalValue.userFriendList[i].deskIndex > 1)
            {
                UserFriend node = GlobalValue.userFriendList[i];
                Addressables.InstantiateAsync(node.friend.path, deskTr[node.deskIndex - 1]).Completed += (obj) =>
                {
                    if (obj.Status != AsyncOperationStatus.Succeeded)
                    {
                        Debug.LogError("[FriendManager] 친구 프리팹 로드 실패: " + node.friend.path + " / " + obj.OperationException);
                        return;
                    }
                    GameObject friendObj = obj.Result;
                    FriendController nodeCtrl = friendObj.GetComponent<FriendController>();
                    nodeCtrl.userFriend = node;
                    for (int k = 0; k < GlobalValue.friendList.Count; k++)
                    {
                        if (nodeCtrl.userFriend.friendId == GlobalValue.friendList[k].no)
                        {
                            if (GlobalValue.friendList[k].specialAbility == SpecialAbility.HeartCollector)
                                isHeartCollector = true;
                            nodeCtrl.friend = GlobalValue.friendList[k];
                            nodeCtrl.characType = GlobalValue.friendList[k].characType;
                        }
                    }
                    friendObj.GetComponent<SpriteRenderer>().sortingOrder = 4;
                    friendObj.name = "Friend";
                    Chair chair = deskTr[node.deskIndex - 1].GetComponent<Chair>();
                    friendObj.transform.localPosition = new Vector2(chair.friendPosX, chair.friendPosY);
                    friendObj.transform.localScale = new Vector2(chair.friendScaleX, chair.friendScaleY);

                    assignedList.Add(friendObj.GetComponent<FriendController>());

                    InitGameAbility();
                };
            }
        }
        InitGameAbility();
    }

    void InitGameAbility()
    {
        GameAbilityText gat = FindObjectOfType<GameAbilityText>();

        if (gat != null)
        {
            if (gat.textCoList != null)
            {
                if (gat.textCoList.Count > 0)
                {
                    for (int i = 0; i < gat.textCoList.Count; i++)
                    {
                        gat.StopCoroutine(gat.textCoList[i]);
                    }
                    gat.textCoList.Clear();
                    gat.textCoCount = 0;
                }
            }

            gat.InitGameAbilityText();
        }
    }
}