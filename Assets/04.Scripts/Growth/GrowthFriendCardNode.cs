using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
public class GrowthFriendCardNode : MonoBehaviour
{
    public Image characterImg;
    public TextMeshProUGUI nameText;
    UIButton myBtn;

    internal UserFriend userFriend;

    public GameObject previewViewObj;

    void Start()
    {
        myBtn = GetComponent<UIButton>();
        if (myBtn != null)
        {
            myBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                FriendGrowth friendGrowth = FindObjectOfType<FriendGrowth>();

                if (friendGrowth.previewView != null)
                {
                    friendGrowth.previewView.Hide();
                }

                GameObject prefab = Instantiate(previewViewObj, friendGrowth.transform);
                UIView view = prefab.GetComponent<UIView>();
                friendGrowth.previewView = view;
                view.Hide();
                view.Show();

                FriendGrowthPreview previewNode = prefab.GetComponent<FriendGrowthPreview>();
                previewNode.friendNameText.text = userFriend.friend.name;
                previewNode.friendImage.sprite = Resources.Load<Sprite>("Friend_Stand/" + userFriend.friend.path);
                previewNode.levelText.text = "Lv " + userFriend.level + " -> " + (userFriend.level+1);
                previewNode.userFriend = userFriend;


                // 레벨 + 능력 (달란트의 경우)
                // 10 -> 11 : 레벨비용 (캐릭터 구매 금액의 20%) + 능력비용 1%당 ( 500원 )
                // 11 -> 12 : 레벨비용 (캐릭터 구매 금액의 20%) + 능력비용 1%당 ( 500원 )
                // 캐릭터의 구매재화가 하트의 경우 -> 200% (최대 3000원)
                int startPrice = 0;
                int abilityPrice = 0;
                if(userFriend.friend.payment == Payment.talent)
                {
                    startPrice = (int)(userFriend.friend.price * 0.2f);
                    if (startPrice > 3000)
                        startPrice = 3000;
                }
                else if(userFriend.friend.payment == Payment.heart)
                {
                    startPrice = userFriend.friend.price * 2;
                    if (startPrice > 3000)
                        startPrice = 3000;
                }

                float sum = 0;
                if(userFriend.friend.gameAbility != null)
                { 
                    for (int i = 0; i < userFriend.friend.gameAbility.Length; i++)
                    {
                        sum += (userFriend.friend.gameAbility[i].endValue - userFriend.friend.gameAbility[i].startValue) / 9;
                    }
                }

                if(userFriend.friend.bibleAbilitiy != null)
                { 
                    for (int i =0; i < userFriend.friend.bibleAbilitiy.Length; i++)
                    {
                        sum += (userFriend.friend.bibleAbilitiy[i].endValue - userFriend.friend.bibleAbilitiy[i].startValue) / 9;
                    }
                }

                abilityPrice = (int)(sum * 500);
                int price = startPrice + ((userFriend.level - 1) * 500) + abilityPrice;
                previewNode.priceValue = price;
                previewNode.paymentValue = 0;
            });
        }
    }
}
