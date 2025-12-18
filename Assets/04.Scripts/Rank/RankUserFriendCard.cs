using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class RankUserFriendCard : MonoBehaviour
{
    public Image friendImage;
    public TextMeshProUGUI friendName;
    public UIButton myBtn;
    internal int level;
    internal Friend friend;

    private void OnDestroy()
    {
        if (friendImage.sprite != null)
            Addressables.Release(friendImage.sprite);
    }

    void Start()
    {
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // ÆË¾÷ ¶ç¿ì±â
            UIPopup popup = UIPopup.GetPopup("RankFriendInfo");
            if(popup != null)
            {
                RankFriendInfo node = popup.GetComponent<RankFriendInfo>();
                node.friendImg.sprite = friendImage.sprite;
                node.friendName.text = friend.name;
                node.friendLevel.text = "Lv " + level;
                node.level = level;
                node.friend = friend;
                popup.Show();
            }
        });
    }
}
