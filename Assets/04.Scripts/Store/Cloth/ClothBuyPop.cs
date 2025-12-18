using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.Networking;

public class ClothBuyPop : MonoBehaviour
{
    public TextMeshProUGUI productName;
    public TextMeshProUGUI category;
    public TextMeshProUGUI userMoney;
    public TextMeshProUGUI price;
    public TextMeshProUGUI result;
    public Image payment1;
    public Image payment2;
    public Image payment3;
    public UIButton buyBtn;
    public Item item;

    private void Start()
    {
        buyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IRequestBuyItem());
        });
    }

    IEnumerator IRequestBuyItem()
    {
        // 유저에게 충분한 재화가 있는지...
        if (item.payment == Payment.talent)
        {
            if (GlobalValue.userData.talent >= item.price)
            {

            }
            else
            {
                yield break;
            }
        }
        else if (item.payment == Payment.heart)
        {
            if (GlobalValue.userData.talent >= item.price)
            {

            }
            else
            {
                yield break;
            }
        }

        WWWForm form = new WWWForm();

        form.AddField("Input_itemid", item.no);
        form.AddField("Input_userid", GlobalValue.userData.id);
        form.AddField("Input_payment", (int)item.payment);
        form.AddField("Input_price", item.price);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyItemUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 구매완료 & 구매연출
            }
        }

        StartCoroutine(IGetUserItem());

        yield break;
    }

    internal IEnumerator IGetUserData()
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

                var N = SimpleJSON.JSON.Parse(sz);

                GlobalValue.userData.nickName = N["data"]["nickname"];
                GlobalValue.userData.level = N["data"]["level"];
                GlobalValue.userData.exp = N["data"]["exp"];
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.CBL = N["data"]["CBL"];
                GlobalValue.userData.church = N["data"]["church"];
            }

            // 재화, 레벨, 경험치 새로고침
            FindObjectOfType<Store>().RefreshUI();
            FindObjectOfType<GameManager>().UpdateUserMoney();
        }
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
                var N = SimpleJSON.JSON.Parse(sz);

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
                StartCoroutine(IGetUserData());
                GlobalValue.closetUpdate = true;
            }
        }
            
        if((int)item.itemType > 10 && (int)item.itemType < 20)
            GameObject.Find("View - Cloth").GetComponent<ShelfView>().InitClothProduct(10);
        else if((int)item.itemType == 4)
            GameObject.Find("View - Cloth").GetComponent<ShelfView>().InitClothProduct(1);
        else
            GameObject.Find("View - Cloth").GetComponent<ShelfView>().InitClothProduct((int)item.itemType);

        GetComponent<UIPopup>().Hide();
        yield break;
    }
}
