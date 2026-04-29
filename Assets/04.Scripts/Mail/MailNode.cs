using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;

public class MailNode : MonoBehaviour
{
    public Image backgroundImg;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI fromText;
    public TextMeshProUGUI expireText;

    public Transform contentTr;
    public GameObject attachedPrefab;
    
    public UIButton myBtn;

    public Sprite[] assetSpr;
    public Sprite[] cardSpr;

    internal int no;
    internal int send;
    internal int receive;
    internal string sendNickname;

    internal string title;
    internal string content;

    internal int remainDay;

    internal int talent = 0;
    internal int heart = 0;
    internal int[] clothes;
    internal int[] friends;
    internal bool isRead = false;

    public Sprite readSpr;

    
    void Start()
    {
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 편지 팝업 띄우기
            UIPopup popup = UIPopup.GetPopup("MailContentPopup");
            if(popup != null)
            {
                MailContent mc = popup.GetComponent<MailContent>();

                mc.titleText.text = title;
                mc.contentText.text = content;
                mc.fromText.text = fromText.text;
                mc.mailNo = no;
                mc.talent = talent;
                mc.heart = heart;
                if(clothes != null)
                    mc.clothes = clothes;
                if(friends != null)
                    mc.friends = friends;
                mc.isRead = isRead;
                int childCount = contentTr.childCount;
                for(int i =0; i<childCount; i++)
                {
                    Instantiate(contentTr.GetChild(i).gameObject, mc.contentTr);
                }

                popup.Show();
            }
        });
    }

    internal void MailNodeInit()
    {
        titleText.text = title;
        expireText.text = LocalizationTable.Get("mail.expire_fmt", 30 - remainDay);
        AttachNode attach = new AttachNode();
        // 누가 보냈는지 찾기
        if (send == -1)
        {
            // GM
            fromText.text = "From. 운영진";
        }
        else
        {
            fromText.text = "From. " + sendNickname;
        }

        // 첨부 아이템
        if(talent > 0)
        {
            attach = Instantiate(attachedPrefab, contentTr).GetComponent<AttachNode>();
            attach.attachImg.sprite = assetSpr[0];
            attach.countText.text = talent.ToString("#,##0");

            if (isRead)
                attach.checkObj.SetActive(true);
            attach.dummy.SetActive(false);
            attach.effect_1.gameObject.SetActive(true);
            attach.backgroundImg.sprite = cardSpr[0];
            attach.attachName = "달란트";
            attach.category = "재화";
        }

        if (heart > 0)
        {
            attach = Instantiate(attachedPrefab, contentTr).GetComponent<AttachNode>();
            attach.attachImg.sprite = assetSpr[1];
            attach.countText.text = heart.ToString("#,##0");

            if (isRead)
                attach.checkObj.SetActive(true);

            attach.backgroundImg.sprite = cardSpr[0];
            attach.effect_3.gameObject.SetActive(true);
            attach.dummy.SetActive(false);


            attach.attachName = "하트";
            attach.category = "재화";
        }

        if (clothes != null)
        {
            for(int i =0; i< clothes.Length; i++)
            {
                attach = Instantiate(attachedPrefab, contentTr).GetComponent<AttachNode>();
                for(int j =0; j < GlobalValue.productList.Count; j++)
                {
                    if(GlobalValue.productList[j].no == clothes[i])
                    {
                        Item attachItem = GlobalValue.productList[j];
                        //attach.attachImg.sprite =  GlobalValue.GetItemSprite(attachItem.no);
                        
                        if (GlobalValue.productList[j].no == attachItem.no)
                        {
                            Item item = GlobalValue.productList[j];
                            attach.attachImg.rectTransform.sizeDelta = new Vector2(80, 80);
                            attach.attachImg.rectTransform.anchoredPosition = new Vector2(0, 2.7f);
                            attach.isAddress = true;
                            switch (GlobalValue.productList[j].itemType)
                            {
                                case ItemType.hair:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.shirt:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.tightShirt:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.pants:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.shoes:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.eye:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + item.path + "/" + item.path + "_" + GlobalValue.userData.eyeColor + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.lip:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + item.path + "/" + item.path + "_" + GlobalValue.userData.lipColor + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.glasses:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.earing:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.painting:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        attach.attachImg.sprite = spr.Result;
                                    };
                                    break;
                                case ItemType.effect:
                                    attach.attachImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Effect/S_F_" + item.path);
                                    break;
                            }
                        }


                        attach.attachName = attachItem.name;
                    }
                }
                attach.countText.gameObject.SetActive(false);
                attach.dummy.SetActive(true);
                attach.effect_2.gameObject.SetActive(true);
                attach.backgroundImg.sprite = cardSpr[1];
                attach.category = "의상";

                if (isRead)
                    attach.checkObj.SetActive(true);
            }
        }

        if (friends != null)
        {
            for (int i = 0; i < friends.Length; i++)
            {
                attach = Instantiate(attachedPrefab, contentTr).GetComponent<AttachNode>();
                for (int j = 0; j < GlobalValue.friendList.Count; j++)
                {
                    if (GlobalValue.friendList[j].no == friends[i])
                    {
                        Friend attachFriend = GlobalValue.friendList[j];

                        Addressables.LoadAssetAsync<Sprite>("Friend_Stand/" + attachFriend.path + ".png").Completed += (spr) =>
                        {
                            attach.attachImg.sprite = spr.Result;
                        };
                        attach.attachName = attachFriend.name;
                        attach.isAddress = true;
                    }
                }
                attach.countText.gameObject.SetActive(false);
                attach.dummy.SetActive(false);

                if (isRead)
                    attach.checkObj.SetActive(true);

                attach.effect_2.gameObject.SetActive(true);
                attach.backgroundImg.sprite = cardSpr[2];
                attach.category = "친구";
            }
        }
    }
}
