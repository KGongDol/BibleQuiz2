using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Doozy.Engine.UI;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

public class Rank : MonoBehaviour
{
    public UIButton backBtn;

    public Sprite[] rankBottomButtonSprites;
    public UIButton totalRankBtn;
    public UIButton weeklyRankBtn;
    public UIButton churchRankBtn;
    public UIButton ourCommuRankBtn;

    public Image totalBtnImg;
    public Image weeklyBtnImg;
    public Image churchBtnImg;
    public Image ourCommuBtnImg;

    public GameObject rankNodePrefab;
    public GameObject commuRankPrefab;

    public Transform totalContent;
    public Transform weekContent;
    public Transform commuContent;
    public Transform ourCommuContent;

    RankMode mode = RankMode.total;

    public GameObject stagePrefab;

    UIView curView;

    [Header("스크롤뷰 RectTr")]
    public RectTransform totalSvTr;
    public RectTransform weekSvTr;
    public RectTransform commuSvTr;

    public RectTransform stageTr;
    void Start()
    {
        totalRankBtn.GetComponent<Image>().sprite = rankBottomButtonSprites[1];
        ResizeScrollView(totalSvTr);

        #region 버튼대기함수
        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayLobbyBGM();
        });

        totalRankBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (mode == RankMode.total)
                return;

            totalBtnImg.sprite       = rankBottomButtonSprites[1];
            weeklyBtnImg.sprite      = rankBottomButtonSprites[0];
            ourCommuBtnImg.sprite    = rankBottomButtonSprites[0];
            churchBtnImg.sprite      = rankBottomButtonSprites[0];

            mode = RankMode.total;
            ResizeScrollView(totalSvTr);
            StartCoroutine(IGetRankingData(mode));
        });

        weeklyRankBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (mode == RankMode.week)
                return;

            totalBtnImg.sprite       = rankBottomButtonSprites[0];
            weeklyBtnImg.sprite      = rankBottomButtonSprites[1];
            ourCommuBtnImg.sprite    = rankBottomButtonSprites[0];
            churchBtnImg.sprite      = rankBottomButtonSprites[0];

            mode = RankMode.week;
            ResizeScrollView(weekSvTr);
            StartCoroutine(IGetRankingData(mode));
        });

        churchRankBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (mode == RankMode.church)
                return;

            totalBtnImg.sprite = rankBottomButtonSprites[0];
            weeklyBtnImg.sprite = rankBottomButtonSprites[0];
            ourCommuBtnImg.sprite = rankBottomButtonSprites[0];
            churchBtnImg.sprite = rankBottomButtonSprites[1];

            mode = RankMode.church;
            //StartCoroutine(IGetRankingData(mode));
            ResizeScrollView(commuSvTr);
            StartCoroutine(IGetCommuRankingData());
        });

        ourCommuRankBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (mode == RankMode.ourCommu)
                return;

            totalBtnImg.sprite       = rankBottomButtonSprites[0];
            weeklyBtnImg.sprite      = rankBottomButtonSprites[0];
            ourCommuBtnImg.sprite    = rankBottomButtonSprites[1];
            churchBtnImg.sprite      = rankBottomButtonSprites[0];

            mode = RankMode.ourCommu;
            ResizeScrollView(weekSvTr);
            StartCoroutine(IGetRankingData(mode));
        });
        #endregion
    }

    private void OnEnable()
    {
        StartCoroutine(IUpdateWeeklyData());
        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.Rank));
        if (GlobalValue.userData.churchNo > 1)
        { 
            ourCommuRankBtn.gameObject.SetActive(true);
            ourCommuBtnImg.GetComponentInChildren<TextMeshProUGUI>().text = GlobalValue.userData.church;
        }
        else
        { 
            ourCommuRankBtn.gameObject.SetActive(false);
        }

        float baseHeight = 0;

        if (!GlobalValue.userData.removeAd)
        {
            RectTransform backgroundRect = transform.Find("Background").GetComponent<RectTransform>();
            backgroundRect.offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
            baseHeight = backgroundRect.rect.height;
            //baseHeight = Screen.height - GoogleAdmob.bannerHeight;
        }
        else
        {
            RectTransform backgroundRect = transform.Find("Background").GetComponent<RectTransform>();
            backgroundRect.offsetMin = new Vector2(0, 0);
            baseHeight = backgroundRect.rect.height;
            //baseHeight = Screen.height;
        }

        baseHeight = baseHeight * 0.54f - (baseHeight / 2.0f);

        stageTr.anchoredPosition = new Vector2(0, baseHeight);
    }

    private void OnDisable()
    {
        if (curView != null)
            Destroy(curView.gameObject);
    }
    void ResizeScrollView(RectTransform rect) // 랭킹 스크롤뷰의 사이즈를 조절
    {
        float canvasHeight = GameObject.Find("MasterCanvas").GetComponent<RectTransform>().sizeDelta.y;
        // 바닥부터 기준점까지가 전체 높이에서 몇 퍼센트를 차지하는지??
        // 240 ~ 1000
        // 1920 기준에서 960
        float height = canvasHeight * 0.3f;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
    }

    IEnumerator IUpdateWeeklyData()
    {
        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateRegularData, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetRankingData(mode));
            }
        }

    }
    IEnumerator IGetCommuRankingData()
    {
        if (!commuContent.gameObject.activeSelf)
            yield return null;

        if (commuContent == null)
            yield break;

        for (int i = 0; i < commuContent.childCount; i++)
        {
            Destroy(commuContent.GetChild(i).gameObject);
        }

        if (curView != null)
        {
            curView.Hide();
        }

        WWWForm form = new WWWForm();
        form.AddField("Input_mode", RankMode.church.ToString());

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetRankingDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);
            if (sz.Contains("Success"))
            {
                if (!gameObject.activeSelf)
                    yield break;

                var N = SimpleJSON.JSON.Parse(sz);
                int rank = 1;
                Stage stage = Instantiate(stagePrefab, stageTr).GetComponent<Stage>();
                curView = stage.GetComponent<UIView>();
                curView.Show();

                stage.rankerLength = N["data"].Count;

                foreach (var n in N["data"])
                {
                    RankNodePrefab node = Instantiate(commuRankPrefab, commuContent).GetComponent<RankNodePrefab>();
                    node.mode = RankMode.church;
                    node.rank = rank;
                    node.commuMarkIdx = n.Value["commu_mark"].AsInt;
                    node.commuName = n.Value["commu_name"];
                    node.commuMaxMember = n.Value["commu_maxmember"];
                    node.commuCurMember = n.Value["commu_curmember"];
                    node.commuScore = n.Value["commu_score"];
                    int rankTrIdx = rank - 1;

                    // 3등까지의 랭크 공동체는 리더의 아바타를 전시
                    if (rankTrIdx + 1 < 4)
                    {
                        int skinColor = n.Value["leaderBodyInfo"]["skinColor"];
                        int eyeColor = n.Value["leaderBodyInfo"]["eyeColor"];
                        int lipColor = n.Value["leaderBodyInfo"]["lipColor"];
                        bool gender = !System.Convert.ToBoolean(n.Value["leaderBodyInfo"]["Gender"].AsInt);

                        // 몸체설정
                        string genderPath;

                        if (gender)
                            genderPath = "Male";
                        else
                            genderPath = "Female";

                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + skinColor + ".png").Completed += (spr) =>
                        {
                            if (stage == null)
                                return;

                            Sprite headSpr = spr.Result;
                            stage.headSkinImg[rankTrIdx].sprite = headSpr;
                        };
                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
                        {
                            if (stage == null)
                                return;

                            Sprite bodySpr = spr.Result;
                            stage.bodySkinImg[rankTrIdx].sprite = bodySpr;
                        };
                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png").Completed += (spr) =>
                        {
                            if (stage == null)
                                return;

                            Sprite legSpr = spr.Result;
                            stage.legSkinImg[rankTrIdx].sprite = legSpr;
                        };


                        // 리더의 의상정보를 가져오기
                        for (int i = 0; i < n.Value["leaderItem"].Count; i++)
                        {
                            bool itemGender = !System.Convert.ToBoolean(n.Value["leaderItem"][i]["item_gender"].AsInt);
                            int assetIdx = i;
                            ItemType type = (ItemType)n.Value["leaderItem"][i]["item_type"].AsInt;

                            if (itemGender != gender && (type == ItemType.shirt || type == ItemType.tightShirt || type == ItemType.pants))
                            {
                                continue;
                            }

                            if (type == ItemType.hair)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite hairSpr = spr.Result;
                                    stage.hairClothImg[rankTrIdx].sprite = hairSpr;
                                };
                            }
                            else if (type == ItemType.shirt || type == ItemType.tightShirt)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) => 
                                {
                                    if (stage == null)
                                        return;

                                    Sprite shirtSpr = spr.Result;
                                    stage.shirtClothImg[rankTrIdx].sprite = shirtSpr;

                                    if (type == ItemType.shirt)
                                    {
                                        // 순서 바꾸기
                                        stage.bodySkinImg[rankTrIdx].rectTransform.SetSiblingIndex(3);
                                    }
                                    else if (type == ItemType.tightShirt)
                                    {
                                        stage.bodySkinImg[rankTrIdx].rectTransform.SetSiblingIndex(2);
                                    }
                                };
                            }
                            else if (type == ItemType.pants)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite pantsSpr = spr.Result;
                                    stage.pantsClothImg[rankTrIdx].sprite = pantsSpr;
                                };
                            }
                            else if (type == ItemType.shoes)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite shoesSpr = spr.Result;
                                    stage.shoesClothImg[rankTrIdx].sprite = shoesSpr;
                                };
                            }
                            else if (type == ItemType.glasses)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite glassesSpr = spr.Result;
                                    stage.glassesImg[rankTrIdx].sprite = glassesSpr;
                                    stage.glassesImg[rankTrIdx].gameObject.SetActive(true);
                                };
                            }
                            else if (type == ItemType.painting)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite paintingSpr = spr.Result;
                                    stage.paintingImg[rankTrIdx].sprite = paintingSpr;
                                    stage.paintingImg[rankTrIdx].gameObject.SetActive(true);
                                };
                            }
                            else if (type == ItemType.earing)
                            {
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + n.Value["leaderItem"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite earingSpr = spr.Result;
                                    stage.earingImg[rankTrIdx].sprite = earingSpr;
                                    stage.earingImg[rankTrIdx].gameObject.SetActive(true);
                                };
                            }
                            else if (type == ItemType.eye)
                            {
                                string itemPath = n.Value["leaderItem"][assetIdx]["item_path"];
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + eyeColor + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite eyeSpr = spr.Result;
                                    stage.eyeImg[rankTrIdx].sprite = eyeSpr;
                                };
                            }
                            else if (type == ItemType.lip)
                            {
                                string itemPath = n.Value["leaderItem"][assetIdx]["item_path"];
                                Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + lipColor + ".png").Completed += (spr) =>
                                {
                                    if (stage == null)
                                        return;

                                    Sprite lipSpr = spr.Result;
                                    stage.lipImg[rankTrIdx].sprite = lipSpr;
                                };
                            }
                            else if (type == ItemType.effect)
                            {
                                if (rankTrIdx + 1 < 4)
                                {
                                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                                    string itemPath = n.Value["leaderItem"][assetIdx]["item_path"];

                                    foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Front_Prefabs_Ref)
                                    {
                                        Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
                                        {
                                            if (stage == null)
                                                return;

                                            for (int j =0; j < handle.Result.Count; j++)
                                            {
                                                string key = handle.Result[j].PrimaryKey;

                                                if(key.Contains(itemPath + "_Front"))
                                                {
                                                    Addressables.InstantiateAsync(key, stage.effectFrontTr[rankTrIdx]).Completed += (obj) =>
                                                    {
                                                        GameObject effect = obj.Result;
                                                        EffectData effectData = effect.GetComponent<EffectData>();

                                                        if(stage != null)
                                                        {
                                                            Vector2 size = new Vector2(stage.headSkinImg[rankTrIdx].rectTransform.rect.width, stage.headSkinImg[rankTrIdx].rectTransform.rect.height);
                                                            float rate = size.x / 320.0f;
                                                            RectTransform rect = effect.GetComponent<RectTransform>();
                                                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                                                            if (effectData.slotType == EffectData.SlotType.Head)
                                                            {
                                                                effect.transform.parent = stage.headSkinImg[rankTrIdx].transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Body)
                                                            {
                                                                effect.transform.parent = stage.bodySkinImg[rankTrIdx].transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Leg)
                                                            {
                                                                effect.transform.parent = stage.legSkinImg[rankTrIdx].transform;
                                                            }

                                                            stage.effectList.Add(obj.Result);
                                                        }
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
                                            if (stage == null)
                                                return;

                                            for (int j = 0; j < handle.Result.Count; j++)
                                            {
                                                string key = handle.Result[j].PrimaryKey;

                                                if(key.Contains(itemPath + "_Back"))
                                                {
                                                    Addressables.InstantiateAsync(key, stage.effectBackTr[rankTrIdx]).Completed += (obj) =>
                                                    {
                                                        GameObject effect = obj.Result;
                                                        EffectData effectData = effect.GetComponent<EffectData>();
                                                        //effect.GetComponent<RectTransform>().sizeDelta = stage.headSkinImg[rank - 1].rectTransform.sizeDelta;

                                                        if(stage != null)
                                                        {
                                                            Vector2 size = new Vector2(stage.headSkinImg[rankTrIdx].rectTransform.rect.width, stage.headSkinImg[rankTrIdx].rectTransform.rect.height);
                                                            float rate = size.x / 320.0f;
                                                            RectTransform rect = effect.GetComponent<RectTransform>();
                                                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                                                            if (effectData.slotType == EffectData.SlotType.Head)
                                                            {
                                                                effect.transform.parent = stage.headSkinImg[rankTrIdx].transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Body)
                                                            {
                                                                effect.transform.parent = stage.bodySkinImg[rankTrIdx].transform;
                                                            }
                                                            else if (effectData.slotType == EffectData.SlotType.Leg)
                                                            {
                                                                effect.transform.parent = stage.legSkinImg[rankTrIdx].transform;
                                                            }

                                                            stage.effectList.Add(obj.Result);
                                                        }
                                                    };

                                                    break;
                                                }
                                            }

                                            Addressables.Release(handle);
                                        };
                                    }

                                }
                            }
                        }
                    }

                    rank++;
                }
            }
        }
    }

    IEnumerator IGetRankingData(RankMode mode)
    {
        Transform nodeTr = null;

        if (mode == RankMode.total)
            nodeTr = totalContent;
        else if (mode == RankMode.week)
            nodeTr = weekContent;
        else if (mode == RankMode.ourCommu)
            nodeTr = ourCommuContent;

        if (nodeTr == null)
            yield break;

        if (!nodeTr.gameObject.activeSelf)
            yield break;

        for(int i =0; i < nodeTr.childCount; i++)
        {
            Destroy(nodeTr.GetChild(i).gameObject);
        }

        if(curView != null)
        {
            curView.Hide();
        }

        WWWForm form = new WWWForm();
        form.AddField("Input_mode", mode.ToString());
        form.AddField("Input_ChurchNo", GlobalValue.userData.churchNo);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetRankingDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                if (!gameObject.activeSelf)
                    yield break;

                var N = SimpleJSON.JSON.Parse(sz);
                int rank = 1;
                Stage stage = Instantiate(stagePrefab, stageTr).GetComponent<Stage>();
                curView = stage.GetComponent<UIView>();
                curView.Show();
                stage.rankerLength = N["data"].Count;

                foreach (var n in N["data"])
                {
                    RankNodePrefab node = Instantiate(rankNodePrefab, nodeTr).GetComponent<RankNodePrefab>();

                    node.nickName = n.Value["nickname"];
                    node.rank = rank;
                    node.church = n.Value["church"];
                    node.score = n.Value["score"].AsInt;
                    int skinColor = n.Value["skinColor"].AsInt;
                    int eyeColor = n.Value["eyeColor"].AsInt;
                    int lipColor = n.Value["lipColor"].AsInt;
                    bool gender = !System.Convert.ToBoolean(n.Value["Gender"].AsInt);

                    string genderPath = "Male";

                    int rankTrIdx = rank - 1;

                    if (gender)
                        genderPath = "Male";
                    else
                        genderPath = "Female";

                    for (int i = 0; i < n.Value["item"].Count; i++)
                    {
                        bool itemGender = !System.Convert.ToBoolean(n.Value["item"][i]["item_gender"].AsInt);

                        ItemType type = (ItemType)n.Value["item"][i]["item_type"].AsInt;

                        if (itemGender != gender && (type == ItemType.shirt || type == ItemType.tightShirt || type == ItemType.pants))
                        {
                            continue;
                        }
                        int assetIdx = i;

                        if (type == ItemType.hair)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;

                                Sprite hairSpr = spr.Result;
                                node.hairClothImg.sprite = hairSpr;
                                if (rankTrIdx+1 < 4)
                                {
                                    stage.hairClothImg[rankTrIdx].sprite = hairSpr;
                                }
                            };
                        }
                        else if (type == ItemType.shirt || type == ItemType.tightShirt)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;

                                Sprite shirtSpr = spr.Result;
                                node.shirtClothImg.sprite = shirtSpr;
                                if (rankTrIdx + 1 < 4)
                                {
                                    stage.shirtClothImg[rankTrIdx].sprite = shirtSpr;
                                    if (type == ItemType.shirt)
                                    {
                                        // 순서 바꾸기
                                        stage.bodySkinImg[rankTrIdx].rectTransform.SetSiblingIndex(3);
                                    }
                                    else if (type == ItemType.tightShirt)
                                    {
                                        stage.bodySkinImg[rankTrIdx].rectTransform.SetSiblingIndex(2);
                                    }
                                }
                            };
                        }
                        else if(type == ItemType.pants)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite pantsSpr = spr.Result;
                                if (rankTrIdx + 1 < 4)
                                    stage.pantsClothImg[rankTrIdx].sprite = pantsSpr;
                            };
                        }
                        else if (type == ItemType.shoes)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite shoesSpr = spr.Result;
                                if (rankTrIdx + 1 < 4)
                                    stage.shoesClothImg[rankTrIdx].sprite = shoesSpr;
                            };
                        }
                        else if (type == ItemType.glasses)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite glassesSpr = spr.Result;
                                 node.glassesImg.sprite = glassesSpr;
                                 node.glassesImg.gameObject.SetActive(true);
                                 if (rankTrIdx + 1 < 4)
                                 {
                                     stage.glassesImg[rankTrIdx].sprite = glassesSpr;
                                     stage.glassesImg[rankTrIdx].gameObject.SetActive(true);
                                 }
                            };
                        }
                        else if (type == ItemType.painting)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite paintingSpr = spr.Result;
                                node.paintingImg.sprite = paintingSpr;
                                node.paintingImg.gameObject.SetActive(true);
                                if (rankTrIdx + 1 < 4)
                                {
                                    stage.paintingImg[rankTrIdx].sprite = paintingSpr;
                                    stage.paintingImg[rankTrIdx].gameObject.SetActive(true);
                                }
                            };
                        }
                        else if (type == ItemType.earing)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + n.Value["item"][assetIdx]["item_path"] + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite earingSpr = spr.Result;
                                node.earingImg.sprite = earingSpr;
                                node.earingImg.gameObject.SetActive(true);
                                if (rankTrIdx + 1 < 4)
                                {
                                    stage.earingImg[rankTrIdx].sprite = earingSpr;
                                    stage.earingImg[rankTrIdx].gameObject.SetActive(true);
                                }
                            };
                        }
                        else if(type == ItemType.eye)
                        {
                            string itemPath = n.Value["item"][assetIdx]["item_path"];
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + eyeColor + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite eyeSpr = spr.Result;
                                node.eyeImg.sprite = eyeSpr;

                                if (rankTrIdx + 1 < 4)
                                {
                                    stage.eyeImg[rankTrIdx].sprite = eyeSpr;
                                }
                            };
                        }
                        else if(type == ItemType.lip)
                        {
                            string itemPath = n.Value["item"][assetIdx]["item_path"];
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + lipColor + ".png").Completed += (spr) =>
                            {
                                if (stage == null)
                                    return;
                                Sprite lipSpr = spr.Result;
                                 node.lipImg.sprite = lipSpr;

                                 if (rankTrIdx + 1 < 4)
                                 {
                                     stage.lipImg[rankTrIdx].sprite = lipSpr;
                                 }
                            };
                        }
                        else if(type == ItemType.effect)
                        {
                            if(rankTrIdx + 1 < 4)
                            { 
                                GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                                string itemPath = n.Value["item"][assetIdx]["item_path"];

                                foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Front_Prefabs_Ref)
                                {
                                    Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
                                    {
                                        if (stage == null)
                                            return;

                                        for (int j =0; j < handle.Result.Count; j++)
                                        {
                                            string key = handle.Result[j].PrimaryKey;
                                            if(key.Contains(itemPath + "_Front"))
                                            {
                                                Addressables.InstantiateAsync(key, stage.effectFrontTr[rankTrIdx]).Completed += (obj) =>
                                                {
                                                    GameObject effect = obj.Result;
                                                    EffectData effectData = effect.GetComponent<EffectData>();

                                                    if(stage != null)
                                                    {
                                                        Vector2 size = new Vector2(stage.headSkinImg[rankTrIdx].rectTransform.rect.width, stage.headSkinImg[rankTrIdx].rectTransform.rect.height);
                                                        float rate = size.x / 320.0f;
                                                        RectTransform rect = effect.GetComponent<RectTransform>();
                                                        rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                        rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                                                        if (effectData.slotType == EffectData.SlotType.Head)
                                                        {
                                                            effect.transform.parent = stage.headSkinImg[rankTrIdx].transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Body)
                                                        {
                                                            effect.transform.parent = stage.bodySkinImg[rankTrIdx].transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Leg)
                                                        {
                                                            effect.transform.parent = stage.legSkinImg[rankTrIdx].transform;
                                                        }

                                                        stage.effectList.Add(obj.Result);
                                                    }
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
                                        if (stage == null)
                                            return;

                                        for (int j =0; j < handle.Result.Count; j++)
                                        {
                                            string key = handle.Result[j].PrimaryKey;

                                            if(key.Contains(itemPath + "_Back"))
                                            {
                                                Addressables.InstantiateAsync(key, stage.effectBackTr[rankTrIdx]).Completed += (obj) =>
                                                {
                                                    GameObject effect = obj.Result;
                                                    EffectData effectData = effect.GetComponent<EffectData>();
                                                    //effect.GetComponent<RectTransform>().sizeDelta = stage.headSkinImg[rank - 1].rectTransform.sizeDelta;

                                                    if (stage != null)
                                                    {
                                                        Vector2 size = new Vector2(stage.headSkinImg[rankTrIdx].rectTransform.rect.width, stage.headSkinImg[rankTrIdx].rectTransform.rect.height);
                                                        float rate = size.x / 320.0f;
                                                        RectTransform rect = effect.GetComponent<RectTransform>();
                                                        rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                        rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);


                                                        if (effectData.slotType == EffectData.SlotType.Head)
                                                        {
                                                            effect.transform.parent = stage.headSkinImg[rankTrIdx].transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Body)
                                                        {
                                                            effect.transform.parent = stage.bodySkinImg[rankTrIdx].transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Leg)
                                                        {
                                                            effect.transform.parent = stage.legSkinImg[rankTrIdx].transform;
                                                        }

                                                        stage.effectList.Add(obj.Result);
                                                    }
                                                };

                                                break;
                                            }
                                        }

                                        Addressables.Release(handle);
                                    };
                                }
                            }
                        }
                    }


                    Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + skinColor + ".png").Completed += (spr) =>
                    {
                        if (stage == null)
                            return;
                        Sprite headSpr = spr.Result;
                        node.headSkinImg.sprite = headSpr;
                        if (rankTrIdx + 1 < 4)
                        {
                            stage.headSkinImg[rankTrIdx].sprite = headSpr;
                        }
                    };

                    Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
                    {
                        if (stage == null)
                            return;
                        Sprite bodySpr = spr.Result;
                         node.bodySkinImg.sprite = bodySpr;
                         if (rankTrIdx + 1 < 4)
                         {
                             stage.bodySkinImg[rankTrIdx].sprite = bodySpr;

                         }
                    };

                    Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png").Completed += (spr) =>
                    {
                        if (stage == null)
                            return;
                        Sprite legSpr = spr.Result;
                        if (rankTrIdx + 1 < 4)
                        {
                            stage.legSkinImg[rankTrIdx].sprite = legSpr;
                        }
                    };

                    rank++;
                }
            }
        }
    }
}