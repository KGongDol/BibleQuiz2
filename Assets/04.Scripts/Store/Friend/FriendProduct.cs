using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class FriendProduct : MonoBehaviour
{
    public UIButton myBtn;

    public Image productImage;
    public TextMeshProUGUI priceText;
    public Image paymentImg;
    public GameObject soldOutObj;
    public Sprite[] paymentSprite;

    internal Friend friend;
    internal FriendShelfPageNode pageNode;

    void Start()
    {
        priceText.text = friend.price.ToString("#,##0");
        paymentImg.sprite = paymentSprite[(int)friend.payment];
        
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 친구 정보 팝업창 띄우기
            UIPopup popup = UIPopup.GetPopup("FriendProductInfo");
            if(popup != null)
            {
                FriendInfoPopup friendInfo = popup.GetComponent<FriendInfoPopup>();
                friendInfo.friendImg.sprite = productImage.sprite;
                friendInfo.friendName.text = friend.name;
                friendInfo.priceText.text = friend.price.ToString("#,##0");
                friendInfo.friendDescription.text = " " + friend.description;
                friendInfo.paymentImg.sprite = paymentImg.sprite;
                friendInfo.friend = friend;
                friendInfo.characType = friend.characType;
                if(friend.specialAbility != 0)
                {
                    friendInfo.specialAbilityGroup.SetActive(true);
                    friendInfo.sa = friend.specialAbility;
                    friendInfo.specialAility.text = ((SpecialAbilityKor)friend.specialAbility).ToString();
                }
                else
                    friendInfo.specialAbilityGroup.SetActive(false);

                if (friend.characType == CharacType.Careful)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.careful");
                else if(friend.characType == CharacType.Bold)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.bold");
                else if (friend.characType == CharacType.Detailed)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.detailed");
                else if (friend.characType == CharacType.Fast)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.fast");
                else if (friend.characType == CharacType.Impromptu)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.impromptu");
                else if (friend.characType == CharacType.Irresolution)
                    friendInfo.characTypeText.text = LocalizationTable.Get("friend.type.irresolution");

                //friendInfo.friendDescription.text = "";
                friendInfo.pageNode = pageNode;

                ShelfView shelfView = GameObject.Find("View - Friend").GetComponent<ShelfView>();

                if (shelfView.friendInfoPopup != null)
                    shelfView.friendInfoPopup.Hide();

                shelfView.friendInfoPopup = popup;

                popup.Show();
            }
        });
    }
}
