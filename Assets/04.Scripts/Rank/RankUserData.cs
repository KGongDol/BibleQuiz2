using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using TMPro;
using Doozy.Engine.UI;

public class RankUserData : MonoBehaviour
{
    [Header("View Button Params")]
    public UIButton defualtInfoBtn;
    public UIButton clothInfoBtn;
    public UIButton friendInfoBtn;
    public UIButton exitBtn;

    [Header("UIVIew Params")]
    public UIView defaultInfoView;
    public UIView clothInfoView;
    public UIView friendInfoView;

    [Header("Default Info GUI Params")]
    public Image headSkinImg;
    public Image bodySkinImg;
    public Image legSkinImg;

    public Image eyesImg;
    public Image lipImg;

    public Image hairImg;
    public Image shirtImg;
    public Image pantsImg;
    public Image shoesImg;

    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;
    public Transform effectFrontDefaultTr;
    public Transform effectBackDefaultTr;

    public TextMeshProUGUI nickNameText;
    public TextMeshProUGUI churchText;
    public TextMeshProUGUI levelText;
    public Image expGaugeImg;

    public TextMeshProUGUI totalQuizNumText;
    public TextMeshProUGUI totalQuizNumRankText;

    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI totalRankText;

    public TextMeshProUGUI maxCLText;

    public TextMeshProUGUI weekQuizNumText;
    public TextMeshProUGUI weekQuizNumRankText;

    public TextMeshProUGUI weekRankText;
    public TextMeshProUGUI weekScoreText;

    [Header("Cloth Info GUI Params")]
    public Image headSkinClothImg;
    public Image bodySkinClothImg;
    public Image legSkinClothImg;

    public Image eyesClothImg;
    public Image lipClothImg;

    public Image hairClothImg;
    public Image shirtClothImg;
    public Image pantsClothImg;
    public Image shoesClothImg;

    public Image glassesClothImg;
    public Image earingClothImg;
    public Image paintingClothImg;
    public Transform effectFrontClothTr;
    public Transform effectBackClothTr;

    [Header("Cloth Info PartNode Object Params")]
    public GameObject hairPartNode;
    public GameObject shirtPartNode;
    public GameObject pantsPartNode;
    public GameObject shoesPartNode;

    public GameObject glassesPartNode;
    public GameObject earingPartNode;
    public GameObject paintingPartNode;
    public GameObject effectPartNode;

    public GameObject eyePartNode;
    public GameObject lipPartNode;

    [Header("Cloth Info PartNode Text Params")]
    public TextMeshProUGUI hairNodeText;
    public TextMeshProUGUI shirtNodeText;
    public TextMeshProUGUI pantsNodeText;
    public TextMeshProUGUI shoesNodeText;

    public TextMeshProUGUI glassesNodeText;
    public TextMeshProUGUI earingNodeText;
    public TextMeshProUGUI paintingNodeText;
    public TextMeshProUGUI effectNodeText;

    public TextMeshProUGUI eyeNodeText;
    public TextMeshProUGUI lipNodeText;

    [Header("Friend Info GUI Params")]
    public Transform assignedContentTr;
    public Transform hasContentTr;
    public GameObject friendCardPrefab;

    // ----------------------------------- Normal Fields
    internal string nickName;

    Sprite headSkinSpr;
    Sprite bodySkinSpr;
    Sprite legSkinSpr;

    Sprite eyeSpr;
    Sprite lipSpr;

    Sprite hairSpr;
    Sprite shirtSpr;
    Sprite pantsSpr;
    Sprite shoesSpr;

    Sprite glassesSpr;
    Sprite earingSpr;
    Sprite paintingSpr;

    Sprite effectSpr;

    List<Item> itemList;
    List<GameObject> effectList = new List<GameObject>();

    public RectTransform containerRect;

    private void OnDestroy()
    {
        if (headSkinSpr != null)
            Addressables.Release(headSkinSpr);
        if (bodySkinSpr != null)
            Addressables.Release(bodySkinSpr);
        if (legSkinSpr != null)
            Addressables.Release(legSkinSpr);

        if (eyeSpr != null)
            Addressables.Release(eyeSpr);
        if (lipSpr != null)
            Addressables.Release(lipSpr);

        if (hairSpr != null)
            Addressables.Release(hairSpr);
        if (shirtSpr != null)
            Addressables.Release(shirtSpr);
        if (pantsSpr != null)
            Addressables.Release(pantsSpr);
        if (shoesSpr != null)
            Addressables.Release(shoesSpr);

        if (glassesSpr != null)
            Addressables.Release(glassesSpr);
        if (earingSpr != null)
            Addressables.Release(earingSpr);
        if (paintingSpr != null)
            Addressables.Release(paintingSpr);

        for(int i =0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
        }
    }
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        InitDefaultInfoView();

        defualtInfoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defaultInfoView.Show();
            clothInfoView.Hide();
            friendInfoView.Hide();

            InitDefaultInfoView();
        });

        clothInfoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defaultInfoView.Hide();
            clothInfoView.Show();
            friendInfoView.Hide();
        });

        friendInfoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defaultInfoView.Hide();
            clothInfoView.Hide();
            friendInfoView.Show();

            InitFriendInfoView();
        });

        exitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }

    void InitDefaultInfoView()
    {
        StartCoroutine(IGetRankUserData());
    }

    IEnumerator IGetRankUserData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_NickName", nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetRankUserDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                var n = N["data"];

                nickNameText.text = n["nickname"];
                churchText.text = n["church"];
                int level = n["level"].AsInt;
                float exp = (n["exp"].AsFloat / (float)GlobalValue.needExpArray[n["level"].AsInt-1]) * 100;
                levelText.text = "Lv " + level + " ( " + exp.ToString("F2") + "% )";
                expGaugeImg.fillAmount = (n["exp"].AsFloat / (float)GlobalValue.needExpArray[n["level"].AsInt - 1]);


                totalQuizNumText.text = n["totalQuizNum"].AsInt + " 개";
                totalQuizNumRankText.text = n["totalQuizNumRank"].AsInt + " 위";

                if (n["totalQuizNum"].AsInt <= 0 || n["totalQuizNumRank"].AsInt > 10000)
                {
                    totalQuizNumRankText.text = LocalizationTable.Get("rank.out_of_ranking");
                }

                totalScoreText.text = CurrencyFormatter.Format(n["totalScore"].AsLong) + " 점";
                totalRankText.text = n["totalScoreRank"].AsInt + " 위";

                if (n["totalScore"].AsInt <= 0 || n["totalScoreRank"].AsInt > 10000)
                {
                    totalRankText.text = LocalizationTable.Get("rank.out_of_ranking");
                }

                weekQuizNumText.text = n["weeklyQuizNum"].AsInt + " 개";
                weekQuizNumRankText.text = n["weeklyQuizNumRank"].AsInt + " 위";

                if (n["weeklyQuizNum"].AsInt <= 0 || n["weeklyQuizNumRank"].AsInt > 10000)
                {
                    weekQuizNumRankText.text = LocalizationTable.Get("rank.out_of_ranking");
                }

                weekScoreText.text = CurrencyFormatter.Format(n["weeklyScore"].AsLong) + " 점";
                weekRankText.text = n["weeklyScoreRank"].AsInt + " 위";


                if (n["weeklyScore"].AsInt <= 0 || n["weeklyScoreRank"].AsInt > 10000)
                {
                    weekRankText.text = LocalizationTable.Get("rank.out_of_ranking");
                }

                int MCL = n["MCL"].AsInt;

                if(MCL >= 30)
                    maxCLText.text = "Lv " + n["MCL"].AsInt + " (Max)";
                else
                    maxCLText.text = "Lv " + n["MCL"].AsInt;

                itemList = new List<Item>();

                bool gender = !System.Convert.ToBoolean(n["Gender"].AsInt);

                string genderPath = "Male";

                if (gender)
                    genderPath = "Male";
                else
                    genderPath = "Female";

                foreach (var nn in n["cloth"])
                {
                    for (int i =0; i < GlobalValue.productList.Count; i++)
                    {
                        if (GlobalValue.productList[i].no == nn.Value["useritem_itemid"].AsInt)
                        {
                            Item item = GlobalValue.productList[i];

                            for (int j = 0; j < effectList.Count; j++)
                            {
                                Addressables.ReleaseInstance(effectList[j]);
                                Destroy(effectList[j]);
                            }
                            effectList.Clear();

                            if (item.gender != gender && (item.itemType == ItemType.shirt || item.itemType == ItemType.tightShirt || item.itemType == ItemType.pants))
                                continue;

                            switch (GlobalValue.productList[i].itemType)
                            {
                                case ItemType.hair:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (hairSpr != null)
                                            Addressables.Release(hairSpr);
                                        hairSpr = spr.Result;
                                        hairImg.sprite = hairSpr;
                                        hairClothImg.sprite = hairSpr;
                                        hairNodeText.text = item.name;
                                    };
                                    break;
                                case ItemType.shirt:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (shirtSpr != null)
                                            Addressables.Release(shirtSpr);

                                        bodySkinImg.transform.SetSiblingIndex(3);
                                        bodySkinClothImg.transform.SetSiblingIndex(3);
                                        shirtNodeText.text = item.name;
                                        shirtSpr = spr.Result;
                                        shirtImg.sprite = shirtSpr;
                                        shirtClothImg.sprite = shirtSpr;
                                    };
                                    break;
                                case ItemType.tightShirt:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (shirtSpr != null)
                                            Addressables.Release(shirtSpr);

                                        bodySkinImg.transform.SetSiblingIndex(2);
                                        bodySkinClothImg.transform.SetSiblingIndex(2);
                                        shirtSpr = spr.Result;
                                        shirtImg.sprite = shirtSpr;
                                        shirtClothImg.sprite = shirtSpr;
                                        shirtNodeText.text = item.name;
                                    };
                                    break;
                                case ItemType.pants:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (pantsSpr != null)
                                            Addressables.Release(pantsSpr);

                                        pantsNodeText.text = item.name;
                                        pantsSpr = spr.Result;
                                        pantsImg.sprite = pantsSpr;
                                        pantsClothImg.sprite = pantsSpr;
                                    };
                                    break;
                                case ItemType.shoes:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (shoesSpr != null)
                                            Addressables.Release(shoesSpr);

                                        shoesNodeText.text = item.name;
                                        shoesSpr = spr.Result;
                                        shoesImg.sprite = shoesSpr;
                                        shoesClothImg.sprite = shoesSpr;
                                    };
                                    break;

                                case ItemType.eye:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + item.path + "/" + item.path + "_" + n["eyeColor"] + ".png").Completed += (spr) =>
                                    {
                                        if(eyeSpr != null)
                                            Addressables.Release(eyeSpr);

                                        eyeNodeText.text = item.name;
                                        eyeSpr = spr.Result;
                                        eyesImg.sprite = eyeSpr;
                                        eyesClothImg.sprite = eyeSpr;
                                    };
                                    break;
                                case ItemType.lip:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + item.path + "/" + item.path + "_" + n["lipColor"] + ".png").Completed += (spr) =>
                                    {
                                        if (lipSpr != null)
                                            Addressables.Release(lipSpr);

                                        lipNodeText.text = item.name;
                                        lipSpr = spr.Result;
                                        lipImg.sprite = lipSpr;
                                        lipClothImg.sprite = lipSpr;
                                    };
                                    break;
                                case ItemType.glasses:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (glassesSpr != null)
                                            Addressables.Release(glassesSpr);

                                        glassesNodeText.text = item.name;
                                        glassesSpr = spr.Result;
                                        glassesImg.sprite = glassesSpr;
                                        glassesClothImg.sprite = glassesSpr;

                                        glassesClothImg.gameObject.SetActive(true);
                                        glassesImg.gameObject.SetActive(true);
                                    };
                                    break;
                                case ItemType.earing:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (earingSpr != null)
                                            Addressables.Release(earingSpr);

                                        earingNodeText.text = item.name;
                                        earingSpr = spr.Result;
                                        earingImg.sprite = earingSpr;
                                        earingClothImg.sprite = earingSpr;

                                        earingImg.gameObject.SetActive(true);
                                        earingClothImg.gameObject.SetActive(true);
                                    };
                                    break;
                                case ItemType.painting:
                                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + item.path + ".png").Completed += (spr) =>
                                    {
                                        if (paintingSpr != null)
                                            Addressables.Release(paintingSpr);

                                        paintingNodeText.text = item.name;
                                        paintingSpr = spr.Result;
                                        paintingImg.sprite = paintingSpr;
                                        paintingClothImg.sprite = paintingSpr;

                                        paintingClothImg.gameObject.SetActive(true);
                                        paintingImg.gameObject.SetActive(true);
                                    };
                                    break;
                                case ItemType.effect:
                                    #region 이펙트
                                    effectNodeText.text = item.name;
                       
                                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                                    foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Front_Prefabs_Ref)
                                    {
                                        Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
                                        {
                                            for(int i =0; i < handle.Result.Count; i++)
                                            {
                                                string key = handle.Result[i].PrimaryKey;

                                                if(key.Contains(item.path + "_Front"))
                                                {
                                                    Addressables.InstantiateAsync(key, effectFrontDefaultTr).Completed += (obj) =>
                                                    {
                                                        GameObject effect = obj.Result;

                                                        Addressables.InstantiateAsync(key, effectFrontClothTr).Completed += (obj2) =>
                                                        {
                                                            GameObject effectClothInfo = obj2.Result;
                                                            EffectData effectData = effect.GetComponent<EffectData>();

                                                            // Default 크기 조절
                                                            Vector2 size = new Vector2(headSkinImg.rectTransform.rect.width, headSkinImg.rectTransform.rect.height);
                                                            float rate = size.x / 320.0f;
                                                            RectTransform rect = effect.GetComponent<RectTransform>();
                                                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                                                            // ClothInfo 크기 조절
                                                            Vector2 sizeClothInfo = new Vector2(headSkinClothImg.rectTransform.rect.width, headSkinClothImg.rectTransform.rect.height);
                                                            float rateClothInfo = sizeClothInfo.x / 320.0f;
                                                            RectTransform rectClothInfo = effectClothInfo.GetComponent<RectTransform>();
                                                            rectClothInfo.offsetMin = new Vector2(rectClothInfo.offsetMin.x * rateClothInfo, rectClothInfo.offsetMin.y * rateClothInfo);
                                                            rectClothInfo.offsetMax = new Vector2(rectClothInfo.offsetMax.x * rateClothInfo, rectClothInfo.offsetMax.y * rateClothInfo);

                                                            if (effectData.slotType == EffectData.SlotType.Head)
                                                            {
                                                                effect.transform.parent = headSkinImg.transform;
                                                                effectClothInfo.transform.parent = headSkinClothImg.transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Body)
                                                            {
                                                                effect.transform.parent = bodySkinImg.transform;
                                                                effectClothInfo.transform.parent = bodySkinClothImg.transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Leg)
                                                            {
                                                                effect.transform.parent = legSkinImg.transform;
                                                                effectClothInfo.transform.parent = legSkinClothImg.transform;
                                                            }
                                                            effect.GetComponent<RectTransform>().localScale = Vector2.one;
                                                            effectClothInfo.GetComponent<RectTransform>().localScale = Vector2.one;

                                                            effectList.Add(effect);
                                                            effectList.Add(effectClothInfo);
                                                        };
                                                    };

                                                    break;
                                                }
                                            }

                                            Addressables.Release(handle);
                                        };
                                    }

                                    foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Back_Prefabs_Ref)
                                    {
                                        Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
                                        {
                                            for(int i =0; i < handle.Result.Count; i++)
                                            {
                                                string key = handle.Result[i].PrimaryKey;

                                                if(key.Contains(item.path + "_Back"))
                                                {
                                                    Addressables.InstantiateAsync(key, effectBackDefaultTr).Completed += (obj) =>
                                                    {
                                                        GameObject effect = obj.Result;

                                                        Addressables.InstantiateAsync(key, effectBackClothTr).Completed += (obj2) =>
                                                        {
                                                            GameObject effectClothInfo = obj.Result;
                                                            EffectData effectData = effect.GetComponent<EffectData>();

                                                            // Default 크기 조절
                                                            Vector2 size = new Vector2(headSkinImg.rectTransform.rect.width, headSkinImg.rectTransform.rect.height);
                                                            float rate = size.x / 320.0f;
                                                            RectTransform rect = effect.GetComponent<RectTransform>();
                                                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                                                            // ClothInfo 크기 조절
                                                            Vector2 sizeClothInfo = new Vector2(headSkinClothImg.rectTransform.rect.width, headSkinClothImg.rectTransform.rect.height);
                                                            float rateClothInfo = sizeClothInfo.x / 320.0f;
                                                            RectTransform rectClothInfo = effectClothInfo.GetComponent<RectTransform>();
                                                            rectClothInfo.offsetMin = new Vector2(rectClothInfo.offsetMin.x * rateClothInfo, rectClothInfo.offsetMin.y * rateClothInfo);
                                                            rectClothInfo.offsetMax = new Vector2(rectClothInfo.offsetMax.x * rateClothInfo, rectClothInfo.offsetMax.y * rateClothInfo);


                                                            if (effectData.slotType == EffectData.SlotType.Head)
                                                            {
                                                                effect.transform.parent = headSkinImg.transform;
                                                                effectClothInfo.transform.parent = headSkinClothImg.transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Body)
                                                            {
                                                                effect.transform.parent = bodySkinImg.transform;
                                                                effectClothInfo.transform.parent = bodySkinClothImg.transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Leg)
                                                            {
                                                                effect.transform.parent = legSkinImg.transform;
                                                                effectClothInfo.transform.parent = legSkinClothImg.transform;
                                                            }
                                                            effect.GetComponent<RectTransform>().localScale = Vector2.one;
                                                            effectClothInfo.GetComponent<RectTransform>().localScale = Vector2.one;

                                                            effectList.Add(effect);
                                                            effectList.Add(effectClothInfo);
                                                        };
                                                    };

                                                    break;
                                                }
                                            }

                                            Addressables.Release(handle);
                                        };
                                    }
                                    #endregion
                                    break;
                            }
                        }
                    }
                }

                Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + n["skinColor"] + ".png").Completed += (spr) =>
                {
                    if (headSkinSpr != null)
                        Addressables.Release(headSkinSpr);
                    headSkinSpr = spr.Result;
                    headSkinImg.sprite = headSkinSpr;
                    headSkinClothImg.sprite = headSkinSpr;
                };
                Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + n["skinColor"] + ".png").Completed += (spr) =>
                {
                    if (bodySkinSpr != null)
                        Addressables.Release(bodySkinSpr);
                    bodySkinSpr = spr.Result;
                    bodySkinImg.sprite = bodySkinSpr;
                    bodySkinClothImg.sprite = bodySkinSpr;
                };
                Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + n["skinColor"] + ".png").Completed += (spr) =>
                {
                    if (legSkinSpr != null)
                        Addressables.Release(legSkinSpr);
                    legSkinSpr = spr.Result;
                    legSkinImg.sprite = legSkinSpr;
                    legSkinClothImg.sprite = legSkinSpr;
                };
            }
        }
    }

    void InitFriendInfoView()
    {
        int assignedChildCount = assignedContentTr.childCount;
        for (int i = 0; i < assignedChildCount; i++)
        {
            Destroy(assignedContentTr.GetChild(i).gameObject);
        }

        int hasChildCount = hasContentTr.childCount;
        for(int i =0; i < hasChildCount; i++)
        {
            Destroy(hasContentTr.GetChild(i).gameObject);
        }

        StartCoroutine(IGetRankUserFriend());
    }

    IEnumerator IGetRankUserFriend()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_NickName", nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetRankUserFriendUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                foreach(var n in N["data"])
                {
                    for(int i =0; i < GlobalValue.friendList.Count; i++)
                    {
                        if(GlobalValue.friendList[i].no == n.Value["userfriend_friendid"].AsInt)
                        {
                            int deskIndex = n.Value["userfriend_deskindex"].AsInt;
                            RankUserFriendCard node;

                            if (deskIndex > 1)
                            {
                                node = Instantiate(friendCardPrefab, assignedContentTr).GetComponent<RankUserFriendCard>();
                            }
                            else
                            {
                                node = Instantiate(friendCardPrefab, hasContentTr).GetComponent<RankUserFriendCard>();
                            }

                            Friend friend = GlobalValue.friendList[i];

                            Addressables.LoadAssetAsync<Sprite>("Friend_Stand/" + friend.path + ".png").Completed += (spr) =>
                            {
                                node.friendImage.sprite = spr.Result;
                                node.friendName.text = friend.name;
                                node.level = n.Value["userfriend_level"].AsInt;
                                node.friend = friend;
                            };
                        }
                    }
                }
            }
        }
    }
}
