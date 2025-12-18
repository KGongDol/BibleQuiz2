using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class FriendShelfPageNode : MonoBehaviour
{
    public GameObject friendProduct;
    public Friend[] products;
    public Transform contentTr;

    List<Sprite> sprList = new List<Sprite>();

    public void InitProduct()
    {
        int childCount = contentTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(contentTr.GetChild(i).gameObject);        
        }

        for(int i =0; i< products.Length; i++)
        {
            FriendProduct product = Instantiate(friendProduct, contentTr).GetComponent<FriendProduct>();
            product.friend = products[i];

            foreach(UserFriend userFriend in GlobalValue.userFriendList)
            {
                if(userFriend.friendId == products[i].no)
                {
                    product.soldOutObj.SetActive(true);
                    product.myBtn.Interactable = false;
                }
            }

            string assetAddress = "Friend_Stand/" + products[i].path + ".png";

            Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
            {
                product.productImage.sprite = spr.Result;
                sprList.Add(spr.Result);
            };

            product.priceText.text = products[i].price.ToString("#,##0");
            product.pageNode = this;
        }
    }
}
