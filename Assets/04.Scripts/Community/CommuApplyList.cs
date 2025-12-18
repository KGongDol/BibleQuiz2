using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;

public class CommuApplyList : MonoBehaviour
{
    public TextMeshProUGUI countText;

    public Transform contentTr;
    public GameObject nodePrefab;

    public UIButton closeBtn;

    internal int commuNo;
    internal Community myCommunity;

    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.8f);
    }

    void Start()
    {
        closeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        StartCoroutine(IGetMyCommuApplyList());
    }

    public void DelegateInitApplyListCo()
    {
        StartCoroutine(IGetMyCommuApplyList());
    }

    IEnumerator IGetMyCommuApplyList()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_CommuNo", commuNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityApplyListUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                int childCount = contentTr.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    Destroy(contentTr.GetChild(i).gameObject);
                }

                var N = JSON.Parse(sz);
                countText.text = "항목수 : " + N["data"].Count.ToString("#,##0");
                foreach (var n in N["data"])
                {
                    CommuApplyNode node = Instantiate(nodePrefab, contentTr).GetComponent<CommuApplyNode>();
                    
                    if (myCommunity.curMember >= myCommunity.maxMember)
                        node.acceptBtn.Interactable = false;

                    node.parentClass = this;
                    node.applyId = n.Value["apply_no"].AsInt;
                    node.userNo = n.Value["user"]["no"].AsInt;
                    node.churchNo = commuNo;
                    node.nicknameText.text = n.Value["apply_nickname"];
                    node.levelText.text = "Lv " + n.Value["user"]["level"].AsInt;
                    node.introduceText.text = n.Value["apply_introduce"];
                    int skinColor = n.Value["user"]["skinColor"].AsInt;
                    int eyeColor = n.Value["user"]["eyeColor"].AsInt;
                    int lipColor = n.Value["user"]["lipColor"].AsInt;
                    string genderPath = "Male";

                    for (int i = 0; i < n.Value["item"].Count; i++)
                    {
                        if (n.Value["item"][i]["item_gender"].AsInt == 1)
                        {
                            genderPath = "Female";
                        }

                        // 신체
                        Sprite headSpr = Resources.Load<Sprite>("Skin/Stand/Head/Head_" + skinColor);
                        Sprite bodySpr = Resources.Load<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor);
                        Sprite legSpr = Resources.Load<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor);
                        node.headSkinClothImg.sprite = headSpr;
                        node.bodySkinClothImg.sprite = bodySpr;
                        node.legSkinClothImg.sprite = legSpr;

                        ItemType type = (ItemType)n.Value["item"][i]["item_type"].AsInt;

                        if (type == ItemType.hair)
                        {
                            Sprite hairSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + n.Value["item"][i]["item_path"]);
                            node.hairClothImg.sprite = hairSpr;
                        }
                        else if (type == ItemType.shirt || type == ItemType.tightShirt)
                        {
                            Sprite shirtSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + n.Value["item"][i]["item_path"]);
                            node.shirtClothImg.sprite = shirtSpr;
                        }
                        else if (type == ItemType.pants)
                        {
                            Sprite pantsSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + n.Value["item"][i]["item_path"]);
                            node.pantsClothImg.sprite = pantsSpr;
                        }
                        else if (type == ItemType.shoes)
                        {
                            Sprite shoesSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + n.Value["item"][i]["item_path"]);
                            node.shoesClothImg.sprite = shoesSpr;
                        }
                        else if (type == ItemType.glasses)
                        {
                            Sprite glassesSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + n.Value["item"][i]["item_path"]);
                            node.glassesClothImg.sprite = glassesSpr;
                            node.glassesClothImg.gameObject.SetActive(true);
                        }
                        else if (type == ItemType.painting)
                        {
                            Sprite paintingSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + n.Value["item"][i]["item_path"]);
                            node.paintingClothImg.sprite = paintingSpr;
                            node.paintingClothImg.gameObject.SetActive(true);
                        }
                        else if (type == ItemType.earing)
                        {
                            Sprite earingSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + n.Value["item"][i]["item_path"]);
                            node.earingClothImg.sprite = earingSpr;
                            node.earingClothImg.gameObject.SetActive(true);
                        }
                        else if (type == ItemType.eye)
                        {
                            string itemPath = n.Value["item"][i]["item_path"];
                            Sprite eyeSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + eyeColor);
                            node.eyesClothImg.sprite = eyeSpr;
                        }
                        else if (type == ItemType.lip)
                        {
                            string itemPath = n.Value["item"][i]["item_path"];
                            Sprite lipSpr = Resources.Load<Sprite>(GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + lipColor);
                            node.lipClothImg.sprite = lipSpr;
                        }
                    }
                }
            }
        }
    }
}
