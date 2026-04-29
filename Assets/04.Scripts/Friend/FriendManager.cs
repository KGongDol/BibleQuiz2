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

    public static bool isHeartCollector; // 하트 콜렉터가 있는지

    // 1. 테마가 변경되었을 때
    // 1-1. deskTr을 새로 할당받아야 한다.
    // 1-2. 기존의 친구 Sprite를 모두 제거하고 다시 배치해야 한다.

    // 2. 친구배치를 변경했을 때
    // 2-1. deskTr을 새로 할당받을 필요는 없다.
    // 2-2. 기존의 친구 Sprite를 모두 제거하고 다시 배치해야 한다.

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

    public static void ClearFriendsByChangeTheme() // 적용된 테마가 바뀔 때 친구들 초기화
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

    // 친구 배치 요청했을 때, 친구 배치 제거 요청했을 때, 친구 레벨업 했을 때, ThemeDirector.cs에서 SetTheme() 호출됐을 때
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