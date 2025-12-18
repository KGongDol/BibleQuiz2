using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class FriendGrowth : MonoBehaviour
{
    public GameObject growthCardNodePrefab;
    public Transform cardContentTr;

    internal UIView previewView;

    private void OnEnable()
    {
        InitFriendCardNode();
    }

    public void InitFriendCardNode()
    {
        int childCount = cardContentTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(cardContentTr.GetChild(i).gameObject);
        }

        for (int i = 0; i < GlobalValue.userFriendList.Count; i++)
        {
            GrowthFriendCardNode cardNode = Instantiate(growthCardNodePrefab, cardContentTr).GetComponent<GrowthFriendCardNode>();
            cardNode.characterImg.sprite = Resources.Load<Sprite>("Friend_Stand/" + GlobalValue.userFriendList[i].friend.path);
            cardNode.nameText.text = GlobalValue.userFriendList[i].friend.name;
            cardNode.userFriend = GlobalValue.userFriendList[i];
        }
    }
}
