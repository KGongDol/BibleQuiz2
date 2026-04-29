using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Doozy.Engine.UI;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

public class MyInfo : MonoBehaviour
{
    [Header("기본정보")]
    public GameObject defaultPanelObj;
    public Image headImg;
    public Image bodyImg;
    public Image legImg;
    public Image hairImg;
    public Image shirtImg;
    public Image pantsImg;
    public Image shoesImg;
    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;
    public Image eyeImg;
    public Image lipImg;
    public Transform effectFrontTr;
    public Transform effectBackTr;

    public TextMeshProUGUI nickNameText;
    public TextMeshProUGUI churchText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI dailyQuizNumText;
    public TextMeshProUGUI dailyScoreText;
    public TextMeshProUGUI dailyTalent;
    public TextMeshProUGUI dailyHeart;
    public Image expGaugeImg;

    [Header("랭크")]
    public GameObject rankPanelObj;
    public TextMeshProUGUI rank_TotalQuizNum;
    public TextMeshProUGUI rank_TotalQuizNumRank;

    public TextMeshProUGUI rank_TotalScore;
    public TextMeshProUGUI rank_TotalScoreRank;

    public TextMeshProUGUI rank_WeeklyQuizNum;
    public TextMeshProUGUI rank_WeeklyQuizNumRank;

    public TextMeshProUGUI rank_WeeklyScore;
    public TextMeshProUGUI rank_WeeklyScoreRank;

    public TextMeshProUGUI rank_MaxCL;
    public TextMeshProUGUI rank_MaxCLRank;

    public TextMeshProUGUI rank_Level;
    public TextMeshProUGUI rank_LevelRank;
    
    [Header("통계")]
    public GameObject statisticsPanelObj;

    [Header("버튼")]
    public UIButton exitBtn;
    public UIButton defaultBtn;
    public UIButton rankBtn;
    public UIButton statisticsBtn;

    [Header("Select Indicators")]
    public GameObject defIndicator;
    public GameObject rankIndicator;
    public GameObject statsIndicator;

    List<GameObject> effectList = new List<GameObject>();

    private void Start()
    {
        defIndicator.SetActive(true);
        rankIndicator.SetActive(false);
        statsIndicator.SetActive(false);

        exitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            //gameObject.SetActive(false);
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayLobbyBGM();
        });

        defaultBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defIndicator.SetActive(true);
            rankIndicator.SetActive(false);
            statsIndicator.SetActive(false);
            //defaultPanelObj.SetActive(true);
            //rankPanelObj.SetActive(false);
            //statisticsPanelObj.SetActive(false);
        });

        rankBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defIndicator.SetActive(false);
            rankIndicator.SetActive(true);
            statsIndicator.SetActive(false);
            //defaultPanelObj.SetActive(false);
            //rankPanelObj.SetActive(true);
            //statisticsPanelObj.SetActive(false);
        });

        statisticsBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            defIndicator.SetActive(false);
            rankIndicator.SetActive(false);
            statsIndicator.SetActive(true);
            // 통계창 초기화
            //defaultPanelObj.SetActive(false);
            //rankPanelObj.SetActive(false);
            //statisticsPanelObj.SetActive(true);
        });
    }

    private void OnEnable()
    {
        //profileImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + GlobalValue.myCharName);
        nickNameText.text       = GlobalValue.userData.nickName;
        churchText.text         = GlobalValue.userData.church;
        levelText.text          = "Lv " + GlobalValue.userData.level + " (" + ((GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]) *100).ToString("F2") + "%)";
        dailyQuizNumText.text   = GlobalValue.userData.dailyQuizNum + "개";
        dailyScoreText.text     = GlobalValue.userData.dailyScore + "점";
        dailyTalent.text        = GlobalValue.userData.dailyGetTalent + "개";
        dailyHeart.text         = GlobalValue.userData.dailyGetHeart + "개";

        StartCoroutine(IUpdateDailyData());
        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.MyInfo));
        SetProfileImage();

        if(GlobalValue.needExpArray != null)
        {
            if(GlobalValue.needExpArray.Length > 0)
            {
                expGaugeImg.fillAmount = (float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1];
            }
        }

        if (!GlobalValue.userData.removeAd)
#if !UNITY_IOS
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
#else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
#endif
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }
    public void SetProfileImage()
    {
        
        int skinColor = GlobalValue.userData.skinColor;
        bool gender = GlobalValue.userData.gender;
        string genderPath;

        if (gender)
            genderPath = "Male";
        else
            genderPath = "Female";

        glassesImg.sprite = null;
        earingImg.sprite = null;
        paintingImg.sprite = null;

        for (int j = 0; j < effectList.Count; j++)
        {
            Addressables.ReleaseInstance(effectList[j]);
            Destroy(effectList[j]);
        }
        effectList.Clear();

        for (int i =0; i<GlobalValue.userItemList.Count; i++)
        {
            UserItem userItem = GlobalValue.userItemList[i];

            if (!userItem.isEquip)
                continue;
            if (userItem.gender != gender && (userItem.itemType == ItemType.shirt || userItem.itemType == ItemType.tightShirt || userItem.itemType == ItemType.pants))
                continue;

            

            string itemPath = "";

            foreach(Item item in GlobalValue.productList)
            {
                if(item.no == userItem.itemId)
                {
                    itemPath = item.path;
                }
            }

            if(userItem.itemType == ItemType.hair)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (hairImg.sprite != null)
                        Addressables.Release(hairImg.sprite);
                    hairImg.sprite = spr.Result;
                };
            }
            else if(userItem.itemType == ItemType.shirt)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                        Addressables.Release(shirtImg.sprite);

                    shirtImg.sprite = spr.Result;
                    bodyImg.rectTransform.SetSiblingIndex(3);
                };
            }
            else if(userItem.itemType == ItemType.tightShirt)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                        Addressables.Release(shirtImg.sprite);
                    shirtImg.sprite = spr.Result;
                    bodyImg.rectTransform.SetSiblingIndex(2);
                };
            }
            else if(userItem.itemType == ItemType.pants)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (pantsImg.sprite != null)
                        Addressables.Release(pantsImg.sprite);
                    pantsImg.sprite = spr.Result;
                };
            }
            else if(userItem.itemType == ItemType.shoes)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (shoesImg.sprite != null)
                        Addressables.Release(shoesImg.sprite);
                    shoesImg.sprite = spr.Result;
                };
            }
            else if(userItem.itemType == ItemType.glasses)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (glassesImg.sprite != null)
                        Addressables.Release(glassesImg.sprite);
                    glassesImg.sprite = spr.Result;
                    glassesImg.gameObject.SetActive(true);
                };
            }
            else if(userItem.itemType == ItemType.earing)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + itemPath + ".png").Completed += (spr) =>
                {
                    if (earingImg.sprite != null)
                        Addressables.Release(earingImg.sprite);
                    earingImg.sprite =spr.Result;
                    earingImg.gameObject.SetActive(true);
                };
            }
            else if(userItem.itemType == ItemType.painting)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + itemPath + ".png").Completed += (spr) => 
                {
                    if (paintingImg.sprite != null)
                        Addressables.Release(paintingImg.sprite);
                    paintingImg.sprite = spr.Result;
                    paintingImg.gameObject.SetActive(true);
                };
            }
            else if(userItem.itemType == ItemType.eye)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.eyeColor + ".png").Completed += (spr) =>
                {
                    if (eyeImg.sprite != null)
                        Addressables.Release(eyeImg.sprite);
                    eyeImg.sprite = spr.Result;
                };
            }
            else if(userItem.itemType == ItemType.lip)
            {
                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.lipColor + ".png").Completed += (spr) =>
                {
                    if (lipImg.sprite != null)
                        Addressables.Release(lipImg.sprite);
                    lipImg.sprite = spr.Result;
                };
            }
            else if(userItem.itemType == ItemType.effect)
            {
                GlobalValue globalValue = FindObjectOfType<GlobalValue>();

                foreach (AssetReferenceGameObject effect in globalValue.effectUI_Front_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for(int j =0; j < handle.Result.Count; j++)
                        {
                            string key = handle.Result[j].PrimaryKey;

                            if(key.Contains(itemPath + "_Front"))
                            {
                                Addressables.InstantiateAsync(key, effectFrontTr).Completed += (obj) =>
                                {
                                    GameObject prefab = obj.Result;
                                    EffectData effectData = prefab.GetComponent<EffectData>();

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;
                                    RectTransform rect = prefab.GetComponent<RectTransform>();
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                    rect.localScale = Vector2.one;

                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        prefab.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        prefab.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        prefab.transform.parent = legImg.transform;
                                    }

                                    effectList.Add(prefab);
                                };
                                break;
                            }
                        }

                        Addressables.Release(handle);
                    };
                }

                foreach (AssetReferenceGameObject effect in globalValue.effectUI_Back_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for(int j =0; j < handle.Result.Count; j++)
                        {
                            string key = handle.Result[j].PrimaryKey;

                            if(key.Contains(itemPath + "_Back"))
                            {
                                Addressables.InstantiateAsync(key, effectBackTr).Completed += (obj) =>
                                {
                                    GameObject prefab = obj.Result;
                                    EffectData effectData = prefab.GetComponent<EffectData>();

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;
                                    RectTransform rect = prefab.GetComponent<RectTransform>();
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                    rect.localScale = Vector2.one;
                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        prefab.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        prefab.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        prefab.transform.parent = legImg.transform;
                                    }

                                    effectList.Add(prefab);
                                };

                                break;
                            }
                        }

                        Addressables.Release(handle);
                    };
                }
            }
        }

        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + skinColor + ".png").Completed += (spr) =>
        {
            if (headImg.sprite != null)
                Addressables.Release(headImg.sprite);
            headImg.sprite = spr.Result;
        };
        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
        {
            if (bodyImg.sprite != null)
                Addressables.Release(bodyImg.sprite);
            bodyImg.sprite = spr.Result;
        };
        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png").Completed += (spr) =>
        {
            if (legImg.sprite != null)
                Addressables.Release(legImg.sprite);
            legImg.sprite = spr.Result;
        };
        //if (glassesImg.sprite == null)
        //    glassesImg.gameObject.SetActive(false);
        //if (earingImg.sprite == null)
        //    earingImg.gameObject.SetActive(false);
        //if (paintingImg.sprite == null)
        //    paintingImg.gameObject.SetActive(false);
    }

    IEnumerator IUpdateDailyData()
    {
        // DB의 Setting에서 현재시간과 업데이트 시간을 비교해 날짜가 변경됐으면 초기화하기
        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateRegularData, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetMyDefaultData());
            }
        }
    }

    IEnumerator IGetMyDefaultData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetMyInfoDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = SimpleJSON.JSON.Parse(sz);

                dailyQuizNumText.text = N["data"]["dailyQuizNum"] + " 개";
                dailyScoreText.text   = CurrencyFormatter.Format(N["data"]["dailyScore"].AsLong) + " 점";
                dailyTalent.text      = N["data"]["dailyGetTalent"] + " 개";
                dailyHeart.text       = N["data"]["dailyGetHeart"] + " 개";

                // Rank
                rank_TotalQuizNum.text = N["data"]["totalQuizNum"] + " 점";
                rank_TotalQuizNumRank.text = N["data"]["totalQuizNumRank"] + " 위";

                rank_TotalScore.text = CurrencyFormatter.Format(N["data"]["totalScore"].AsLong) + " 점";
                rank_TotalScoreRank.text = N["data"]["totalScoreRank"] + " 위";

                rank_WeeklyQuizNum.text = N["data"]["weeklyQuizNum"] + " 개";
                rank_WeeklyQuizNumRank.text = N["data"]["weeklyQuizNumRank"] + " 위";

                rank_WeeklyScore.text = CurrencyFormatter.Format(N["data"]["weeklyScore"].AsLong) + " 점";
                rank_WeeklyScoreRank.text = N["data"]["weeklyScoreRank"] + " 위";

                rank_MaxCL.text = "Lv " + N["data"]["MCL"];
                rank_MaxCLRank.text = N["data"]["MCLRank"] + " 위";

                string percentage = (((float)N["data"]["exp"] / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]) * 100).ToString("F2");
                rank_Level.text = "Lv " + N["data"]["level"] +"(" + percentage + "%)";
                rank_LevelRank.text = N["data"]["levelRank"] + " 위";
            }
            else
            {

            }
        }
    }
}