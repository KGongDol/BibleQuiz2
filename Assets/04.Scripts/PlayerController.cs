using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using TMPro;
using KoreanTyper;

public struct ScriptDialogue
{
    public string scriptTitle; // ��� ����
    public int percentage;   // �� ��簡 ������ �� �ִ� ����ġ (���� ���� �켱)
    public string[] scripts;

    // Ư�� ���� ���������� ����
    public int levelMinLimit; 
    public int levelMaxLimit;

    // Ư�� å�� ���� ���Ͽ��� ����
    public int deskCount;

    // Ư�� �ǻ� ���� ���Ͽ��� ����
    public int clothCount;

    // Ư�� �׸��� �� ����
    public int themeId;
}

public class PlayerController : MonoBehaviour
{
    // ��� ��Ÿ��
    float coolTime = 0.0f;
    float minCoolTime = 30;
    float maxCoolTime = 60;
    Coroutine dialogueCo;
    // ��� ������
    List<ScriptDialogue> scriptList = new List<ScriptDialogue>();

    GameManager gameManager;

    string myCharPath = "";

    SpriteRenderer mySR;
    Sprite[] animSet = new Sprite[3];
    Sprite crySprite;

    [Header("Dialogue")]
    public GameObject dialogueBox;
    public GameObject standDialogueBox;
    public TextMeshProUGUI answerText;
    public TextMeshProUGUI standText;

    float animSpeed = 0.2f;
    float timer = 0.2f;
    int animIndex = 0;
    bool indexUp = true;

    [Header("Stand Body")]
    public SpriteRenderer headStand;
    public SpriteRenderer bodyStand;
    public SpriteRenderer legStand;

    [Header("Sit Body")]
    public SpriteRenderer headSit;
    public SpriteRenderer bodySit;

    [Header("Stand Cloth")]
    public SpriteRenderer hairStandCloth;
    public SpriteRenderer shirtStandCloth;
    public SpriteRenderer pantsStandCloth;
    public SpriteRenderer shoesStandCloth;
    public SpriteRenderer glassesStandCloth;
    public SpriteRenderer earingStandCloth;
    public SpriteRenderer paintingStandCloth;
    public Transform effectStandCloth;
    public SpriteRenderer eyeStand;
    public SpriteRenderer lipStand;

    [Header("Sit Cloth")]
    public SpriteRenderer hairSitCloth;
    public SpriteRenderer shirtSitCloth;
    public SpriteRenderer glassesSitCloth;
    public SpriteRenderer earingSitCloth;
    public SpriteRenderer paintingSitCloth;
    public Transform effectSitCloth;
    public SpriteRenderer eyeSit;
    public SpriteRenderer lipSit;

    [Header("Profile")]
    public Image headSkinImg;
    public Image bodySkinImg;
    public Image hairImg;
    public Image shirtImg;
    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;
    public Image eyeImg;
    public Image lipImg;

    public Closet closet;
    public Store  store;

    List<GameObject> effectList = new List<GameObject>();

    private void Awake()
    {
        mySR = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if(dialogueCo == null)
            dialogueCo = StartCoroutine(ScriptTypingText(new string[] { "�ȳ�! ���õ� �� ��Ź��!" }));
        SetPlayerScript();
        gameManager = GameManager.Instance;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if(!string.IsNullOrEmpty(myCharPath))
        {
            if (timer < 0)
            {
                if(indexUp)
                {
                    animIndex++;
                    if(animIndex > 1)
                        indexUp = false;
                }
                else
                {
                    animIndex--;
                    if (animIndex < 1)
                        indexUp = true;
                }

                mySR.sprite = animSet[animIndex];
                timer = animSpeed;
            }
        }

        if(string.IsNullOrEmpty(answerText.text))
        {
            dialogueBox.SetActive(false);
        }
        else
        {
            dialogueBox.SetActive(true);
        }

        if (string.IsNullOrEmpty(standText.text))
        {
            standDialogueBox.SetActive(false);
        }
        else
        {
            standDialogueBox.SetActive(true);
        }

        PlayerDialogue();
    }

    public void SetAvatar() // Skni & Cloth Avatar ( �α���â���� �����ؾ� ������ �� �Ǻλ� ����� )
    {
        int skinColor = GlobalValue.userData.skinColor;
        bool gender = GlobalValue.userData.gender;

        string genderPath;

        if (gender)
            genderPath = "Male";
        else
            genderPath = "Female";

        glassesStandCloth.gameObject.SetActive(false);
        earingStandCloth.gameObject.SetActive(false);
        paintingStandCloth.gameObject.SetActive(false);

        glassesSitCloth.gameObject.SetActive(false);
        earingSitCloth.gameObject.SetActive(false);
        paintingSitCloth.gameObject.SetActive(false);

        glassesImg.gameObject.SetActive(false);
        earingImg.gameObject.SetActive(false);
        paintingImg.gameObject.SetActive(false);

        closet.glassesProfileImg.gameObject.SetActive(false);
        closet.earingProfileImg.gameObject.SetActive(false);
        closet.paintingProfileImg.gameObject.SetActive(false);

        store.glassesImg.gameObject.SetActive(false);
        store.earingImg.gameObject.SetActive(false);
        store.paintingImg.gameObject.SetActive(false);

        for (int i =0; i < effectList.Count; i++)
        {
            Addressables.Release(effectList[i]);
            Destroy(effectList[i]);
        }

        effectList.Clear();

        for (int i = 0; i < GlobalValue.userItemList.Count; i++)
        {
            UserItem node = GlobalValue.userItemList[i];

            if (node.isEquip)
            {
                string typePath = "";
                string itemPath = "";
                bool genderSame = false;

                if (node.gender != gender && (node.itemType == ItemType.shirt || node.itemType == ItemType.tightShirt || node.itemType == ItemType.pants))
                    continue;

                foreach (Item nodeItem in GlobalValue.productList)
                {
                    if (nodeItem.no == node.itemId)
                    {
                        itemPath = nodeItem.path;

                        if(nodeItem.gender == GlobalValue.userData.gender)
                        {
                            genderSame = true;
                        }
                    }
                }

                if (node.itemType == ItemType.hair)
                {
                    typePath = "Hair";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_H_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (hairStandCloth.sprite != null)
                            Addressables.Release(hairStandCloth.sprite);

                        hairStandCloth.sprite = spr.Result;
                        hairSitCloth.sprite = spr.Result;
                        SetProfileImg(spr.Result, ItemType.hair);
                    };
                }
                else if (node.itemType == ItemType.shirt || node.itemType == ItemType.tightShirt)
                {
                    if (genderSame == false)
                        continue;

                    typePath = "Shirt";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_S_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (shirtStandCloth.sprite != null)
                            Addressables.Release(shirtStandCloth.sprite);

                        shirtStandCloth.sprite = spr.Result;

                        if(node.itemType == ItemType.shirt)
                        { 
                            shirtStandCloth.sortingOrder = 7;
                            pantsStandCloth.sortingOrder = 6;
                        }
                        else if(node.itemType == ItemType.tightShirt)
                        {
                            pantsStandCloth.sortingOrder = 7;
                            shirtStandCloth.sortingOrder = 6;
                        }
                        SetProfileImg(spr.Result, ItemType.shirt);
                    };

                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charSitPath + typePath + "/T_S_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (shirtSitCloth.sprite != null)
                            Addressables.Release(shirtSitCloth.sprite);

                        shirtSitCloth.sprite = spr.Result;
                    };
                }
                else if (node.itemType == ItemType.pants)
                {
                    if (genderSame == false)
                        continue;

                    typePath = "Pants";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_P_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (pantsStandCloth.sprite != null)
                            Addressables.Release(pantsStandCloth.sprite);

                        pantsStandCloth.sprite = spr.Result;
                    };
                }
                else if (node.itemType == ItemType.shoes)
                {
                    typePath = "Shoes";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_O_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (shoesStandCloth.sprite != null)
                            Addressables.Release(shoesStandCloth.sprite);

                        shoesStandCloth.sprite = spr.Result;
                    };
                }
                else if(node.itemType == ItemType.glasses)
                {
                    typePath = "Accessory";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_G_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (glassesStandCloth.sprite != null)
                            Addressables.Release(glassesStandCloth.sprite);

                        glassesStandCloth.sprite = spr.Result;
                        glassesSitCloth.sprite = spr.Result;
                        glassesStandCloth.gameObject.SetActive(true);
                        glassesSitCloth.gameObject.SetActive(true);
                        SetProfileImg(spr.Result, ItemType.glasses);
                    };
                }
                else if(node.itemType == ItemType.earing)
                {
                    typePath = "Accessory";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_E_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (earingStandCloth.sprite != null)
                            Addressables.Release(earingStandCloth.sprite);

                        earingStandCloth.sprite = spr.Result;
                        earingSitCloth.sprite = spr.Result;
                        earingStandCloth.gameObject.SetActive(true);
                        earingSitCloth.gameObject.SetActive(true);
                        SetProfileImg(spr.Result, ItemType.earing);
                    };
                }
                else if(node.itemType == ItemType.painting)
                {
                    typePath = "Accessory";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/S_A_" + itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (paintingStandCloth.sprite != null)
                            Addressables.Release(paintingStandCloth.sprite);

                        paintingStandCloth.sprite = spr.Result;
                        paintingSitCloth.sprite = spr.Result;
                        paintingStandCloth.gameObject.SetActive(true);
                        paintingSitCloth.gameObject.SetActive(true);
                        SetProfileImg(spr.Result, ItemType.painting);
                    };
                }
                else if(node.itemType == ItemType.effect)
                {
                    typePath = "Effect";
                    effectStandCloth.gameObject.SetActive(true);
                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();

                    foreach (AssetReferenceGameObject effectPrefab in globalValue.effectPrefabs_Ref)
                    {
                        Addressables.LoadResourceLocationsAsync(effectPrefab).Completed += (handle) =>
                        {
                            if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result.Count == 0) return;
                            string key = handle.Result[0].PrimaryKey;
                            if (key.Contains(itemPath))
                            {
                                Addressables.InstantiateAsync(key, effectStandCloth).Completed += (obj) =>
                                {
                                    if (obj.Status != AsyncOperationStatus.Succeeded) return;
                                    GameObject standEffect = obj.Result;
                                    standEffect.name = standEffect.name + "_Stand";

                                    Addressables.InstantiateAsync(key, effectSitCloth).Completed += (obj2) =>
                                    {
                                        if (obj2.Status != AsyncOperationStatus.Succeeded) return;
                                        GameObject sitEffect = obj2.Result;
                                        sitEffect.name = sitEffect.name + "_Sit";

                                        EffectData effectData = standEffect.GetComponent<EffectData>();
                                        if (effectData.slotType == EffectData.SlotType.Head)
                                        {
                                            standEffect.transform.parent = headStand.transform;
                                            sitEffect.transform.parent = headSit.transform;
                                        }
                                        else if (effectData.slotType == EffectData.SlotType.Body)
                                        {
                                            standEffect.transform.parent = bodyStand.transform;
                                            sitEffect.transform.parent = bodySit.transform;
                                        }
                                        else if (effectData.slotType == EffectData.SlotType.Leg)
                                        {
                                            standEffect.transform.parent = legStand.transform;
                                        }

                                        SpriteRenderer[] standSprs = standEffect.GetComponentsInChildren<SpriteRenderer>();
                                        SpriteRenderer[] sitSprs = sitEffect.GetComponentsInChildren<SpriteRenderer>();

                                        effectList.Add(standEffect);
                                        effectList.Add(sitEffect);

                                        for (int j = 0; j < standSprs.Length; j++)
                                        {
                                            if (standSprs[j].name.Contains("_Front"))
                                            {
                                                standSprs[j].sortingOrder = 7;
                                            }
                                            else if (standSprs[j].name.Contains("_Back"))
                                            {
                                                standSprs[j].sortingOrder = 4;
                                            }
                                        }

                                        for (int j = 0; j < sitSprs.Length; j++)
                                        {
                                            if (sitSprs[j].name.Contains("_Front"))
                                            {
                                                sitSprs[j].sortingOrder = 4;
                                            }
                                            else if (sitSprs[j].name.Contains("_Back"))
                                            {
                                                sitSprs[j].sortingOrder = 3;
                                            }

                                            sitSprs[j].color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
                                        }
                                    };
                                };
                            }

                            Addressables.Release(handle);
                        };
                    }
                }
                else if(node.itemType == ItemType.eye)
                {
                    typePath = "Eye";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.eyeColor + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (eyeStand.sprite != null)
                            Addressables.Release(eyeStand.sprite);

                        eyeStand.sprite = spr.Result;
                        eyeSit.sprite = spr.Result;
                        SetProfileImg(spr.Result, ItemType.eye);
                    };
                }
                else if(node.itemType == ItemType.lip)
                {
                    typePath = "Lip";
                    Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + typePath + "/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.lipColor + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (lipStand.sprite != null)
                            Addressables.Release(lipStand.sprite);

                        lipStand.sprite = spr.Result;
                        lipSit.sprite = spr.Result;
                        SetProfileImg(spr.Result, ItemType.lip);

                    };
                }
            }
        }

        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + skinColor + ".png").Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            // Stand
            if (headStand.sprite != null)
            {
                Addressables.Release(headStand.sprite);
            }

            headStand.sprite = spr.Result;
            SetProfileSkin(spr.Result, false);
        };

        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodyStand.sprite != null)
            {
                Addressables.Release(bodyStand.sprite);
            }

            bodyStand.sprite = spr.Result;
            SetProfileSkin(spr.Result, true);
        };

        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png").Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (legStand.sprite != null)
            {
                Addressables.Release(legStand.sprite);
            }

            legStand.sprite = spr.Result;
        };

        Addressables.LoadAssetAsync<Sprite>("Skin/Sit/Head/Head_" + skinColor + ".png").Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            // Sit
            if (headSit.sprite != null)
                Addressables.Release(headSit.sprite);

            headSit.sprite = spr.Result;
        };

        Addressables.LoadAssetAsync<Sprite>("Skin/Sit/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodySit.sprite != null)
                Addressables.Release(bodySit.sprite);

            bodySit.sprite = spr.Result;
        };
    }

    public void SetProfileImg(Sprite sprite, ItemType type)
    {
        if (type == ItemType.hair)
            hairImg.sprite = sprite;
        else if (type == ItemType.shirt)
            shirtImg.sprite = sprite;
        else if (type == ItemType.glasses)
        {
            glassesImg.gameObject.SetActive(true);
            glassesImg.sprite = sprite;
        }
        else if (type == ItemType.earing)
        {
            earingImg.gameObject.SetActive(true);
            earingImg.sprite = sprite;
        }
        else if (type == ItemType.painting)
        {
            paintingImg.gameObject.SetActive(true);
            paintingImg.sprite = sprite;
        }
        else if (type == ItemType.eye)
            eyeImg.sprite = sprite;
        else if (type == ItemType.lip)
            lipImg.sprite = sprite;

        // ������ �����ʵ� ���� �������ֱ�.
        
        if(closet != null)
        {
            if (type == ItemType.hair)
                closet.hairProfileImg.sprite = sprite;
            else if (type == ItemType.shirt)
                closet.shirtProfileImg.sprite = sprite;
            else if (type == ItemType.glasses)
            {
                closet.glassesProfileImg.gameObject.SetActive(true);
                closet.glassesProfileImg.sprite = sprite;
            }
            else if (type == ItemType.earing)
            {
                closet.earingProfileImg.gameObject.SetActive(true);
                closet.earingProfileImg.sprite = sprite;
            }
            else if (type == ItemType.painting)
            {
                closet.paintingProfileImg.gameObject.SetActive(true);
                closet.paintingProfileImg.sprite = sprite;
            }
            else if (type == ItemType.eye)
                closet.eyeProfileImg.sprite = sprite;
            else if (type == ItemType.lip)
                closet.lipProfileImg.sprite = sprite;
        }

        if(store != null)
        {
            if (type == ItemType.hair)
                store.hairImg.sprite = sprite;
            else if (type == ItemType.shirt)
                store.shirtImg.sprite = sprite;
            else if (type == ItemType.glasses)
            {
                store.glassesImg.gameObject.SetActive(true);
                store.glassesImg.sprite = sprite;
            }
            else if (type == ItemType.earing)
            {
                store.earingImg.gameObject.SetActive(true);
                store.earingImg.sprite = sprite;
            }
            else if (type == ItemType.painting)
            {
                store.paintingImg.gameObject.SetActive(true);
                store.paintingImg.sprite = sprite;
            }
            else if (type == ItemType.eye)
                store.eyeImg.sprite = sprite;
            else if (type == ItemType.lip)
                store.lipImg.sprite = sprite;
        }
    }

    // ������ ������ ����
    public void SetProfileSkin(Sprite sprite, bool isBody) // isBody : true = Body, false = Head 
    {
        if (!isBody)
        { 
            headSkinImg.sprite = sprite;
            closet.headSkinImg.sprite = sprite;
            store.headSkinImg.sprite = sprite;
        }
        else
        { 
            bodySkinImg.sprite = sprite;
            closet.bodySkinImg.sprite = sprite;
            store.bodySkinImg.sprite = sprite;
        }
    }

    // ���ִ� �ƹ�Ÿ or �ɾ��ִ� �ƹ�Ÿ ��ȯ
    public IEnumerator AvatarMode(bool isStand)
    {
        float standAlpha = 0;
        float sitAlpha = 0;
        float fadeSpeed = 0.1f;

        if(isStand)
        {
            // ���� -> ��
            standAlpha = 0;
            sitAlpha = 1.0f;
        }
        else
        {
            // �� -> ����
            standAlpha = 1.0f;
            sitAlpha = 0;
        }
        List<SpriteRenderer> effectStandSpr = new List<SpriteRenderer>();
        List<SpriteRenderer> effectSitSpr = new List<SpriteRenderer>();
        for (int i =0; i< effectList.Count; i++)
        {
            if(effectList[i].name.Contains("_Stand"))
            {
                int childCount = effectList[i].transform.childCount;

                if(childCount > 0)
                {
                    for(int j =0; j < childCount; j++)
                    {
                        effectStandSpr.Add(effectList[i].transform.GetChild(j).GetComponent<SpriteRenderer>());
                    }
                }
                else
                {
                    effectStandSpr.Add(effectList[i].GetComponent<SpriteRenderer>());
                }
            }
            else if(effectList[i].name.Contains("_Sit"))
            {
                int childCount = effectList[i].transform.childCount;

                if (childCount > 0)
                {
                    for (int j = 0; j < childCount; j++)
                    {
                        effectSitSpr.Add(effectList[i].transform.GetChild(j).GetComponent<SpriteRenderer>());
                    }
                }
                else
                {
                    effectSitSpr.Add(effectList[i].GetComponent<SpriteRenderer>());
                }
            }
        }

        while (true)
        {
            if(isStand)
            {
                Color fadeInColor       = new Color(1.0f, 1.0f, 1.0f, standAlpha);
                // ���ִ� �ڼ� FadeIn
                headStand.color         = fadeInColor;
                bodyStand.color         = fadeInColor;
                legStand.color          = fadeInColor;

                hairStandCloth.color    = fadeInColor;
                shirtStandCloth.color   = fadeInColor;
                pantsStandCloth.color   = fadeInColor;
                shoesStandCloth.color   = fadeInColor;

                eyeStand.color = fadeInColor;
                lipStand.color = fadeInColor;

                glassesStandCloth.color = fadeInColor;
                paintingStandCloth.color = fadeInColor;
                earingStandCloth.color = fadeInColor;
                for(int i =0; i< effectStandSpr.Count; i++)
                {
                    effectStandSpr[i].color = fadeInColor;
                }
                //effectStandCloth.color = fadeInColor;

                Color fadeOutColor      = new Color(1.0f, 1.0f, 1.0f, sitAlpha);
                
                headSit.color           = fadeOutColor;
                bodySit.color           = fadeOutColor;
                
                hairSitCloth.color      = fadeOutColor;
                shirtSitCloth.color     = fadeOutColor;
                
                eyeSit.color = fadeOutColor;
                lipSit.color = fadeOutColor;
                
                glassesSitCloth.color = fadeOutColor;
                earingSitCloth.color = fadeOutColor;
                paintingSitCloth.color = fadeOutColor;
                //effectSitCloth.color = fadeOutColor;
                for (int i = 0; i < effectSitSpr.Count; i++)
                {
                    effectSitSpr[i].color = fadeOutColor;
                }

                if (standAlpha > 1.0f && sitAlpha < 0)
                    yield break;

                standAlpha += fadeSpeed;
                sitAlpha   -= fadeSpeed;
            }
            else
            {
                Color fadeInColor       = new Color(1.0f, 1.0f, 1.0f, standAlpha);
                // ���ִ� �ڼ� FadeIn
                headStand.color         = fadeInColor;
                bodyStand.color         = fadeInColor;
                legStand.color          = fadeInColor;
                
                hairStandCloth.color    = fadeInColor;
                shirtStandCloth.color   = fadeInColor;
                pantsStandCloth.color   = fadeInColor;
                shoesStandCloth.color   = fadeInColor;

                eyeStand.color = fadeInColor;
                lipStand.color = fadeInColor;
                
                glassesStandCloth.color = fadeInColor;
                paintingStandCloth.color= fadeInColor;
                earingStandCloth.color  = fadeInColor;
                //effectStandCloth.color  = fadeInColor;
                for (int i = 0; i < effectStandSpr.Count; i++)
                {
                    effectStandSpr[i].color = fadeInColor;
                }
                Color fadeOutColor      = new Color(1.0f, 1.0f, 1.0f, sitAlpha);
                headSit.color           = fadeOutColor;
                bodySit.color           = fadeOutColor;
                
                hairSitCloth.color      = fadeOutColor;
                shirtSitCloth.color     = fadeOutColor;
                
                eyeSit.color = fadeOutColor;
                lipSit.color = fadeOutColor;
                
                glassesSitCloth.color   = fadeOutColor;
                earingSitCloth.color    = fadeOutColor;
                paintingSitCloth.color  = fadeOutColor;
                //effectSitCloth.color    = fadeOutColor;
                for (int i = 0; i < effectSitSpr.Count; i++)
                {
                    effectSitSpr[i].color = fadeOutColor;
                }

                if (standAlpha < 0f && sitAlpha > 1.0f)
                    yield break;

                standAlpha -= fadeSpeed;
                sitAlpha   += fadeSpeed;
            }

            yield return null;
        }
    }

    // �÷��̾� ��� ���� ����

    // ����߿� �÷��̾� ĳ���Ͱ� ����� ���.
    // ��Ÿ���� ���� ��. (�ּ� 30���̻� ~ �ִ� 1��) -> ģ���� ������ ���� ��Ÿ���� ������� �ִ��� ��� �Ȱ�ġ�� �ʹ� ���� �ؽ�Ʈ�� ���������� ��µ��� �ʵ��� �ؾ���.
    // ���� ������ �߿� ���� ��簡 ���� Ȯ���� ���� ���
    // Ư���� ���ǿ����� ����� ��簡 ����.
    public void PlayerDialogue()
    {
        if (gameManager.gameState != GameState.Ready)
            return;

        coolTime -= Time.deltaTime;

        if(coolTime < 0 && dialogueCo == null)
        {
            // ���ǿ� �´� �� �߿��� ���� ���� ����ġ�� �ؽ�Ʈ���� ��������
            // ���� ����ġ�� ����ġ�� ����(��ü �ؽ�Ʈ �� + 1 ��ŭ)�ϸ� ������ ���� �ٸ� ��� �ؽ�Ʈ���� ����ġ�� �����Ѵ�.
            int index = 0;
            int maxPercentage = -10;
            
            for(int i =0; i < scriptList.Count; i++)
            {
                if(maxPercentage < scriptList[i].percentage)
                {
                    maxPercentage = scriptList[i].percentage;
                }
            }

            for (int i =0; i<scriptList.Count; i++)
            {
                if(maxPercentage == scriptList[i].percentage)
                {
                    index = i;
                    ScriptDialogue node = scriptList[i];
                    node.percentage -= (scriptList.Count + 1);
                    scriptList[i] = node;
                }
                else
                {
                    ScriptDialogue node = scriptList[i];
                    node.percentage += Random.Range(0, 5);
                    scriptList[i] = node;
                }
            }

            dialogueCo = StartCoroutine(ScriptTypingText(scriptList[index].scripts));
        }
    }

    public IEnumerator ScriptTypingText(string[] str)
    {
        standText.text = "";

        for (int i = 0; i < str.Length; i++)
        {
            int strTypingLength = str[i].GetTypingLength();

            for(int j =0; j <= strTypingLength; j++)
            {
                standText.text = str[i].Typing(j);
                yield return new WaitForSeconds(0.03f);
            }
            yield return new WaitForSeconds(0.5f);
        }

        yield return new WaitForSeconds(1.00f);
        standText.text = "";
        dialogueCo = null;
        coolTime = Random.Range(minCoolTime, maxCoolTime);
    }

    void SetPlayerScript()
    {
        ScriptDialogue node = new ScriptDialogue();
        node.scripts = new string[] { "���忡�� ������ ������ �ø��� �پ��� ��ǰ�� �����!" };
        node.percentage = Random.Range(0, 30);
        node.levelMinLimit = 0;
        node.levelMaxLimit = 30;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.scripts = new string[] { "�� ģ������ ���������� ���ڴ�..." };
        node.percentage = Random.Range(0, 30);
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = 5;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.scripts = new string[] {"���ο� �ǻ��� �Ծ�� ������?"};
        node.percentage = Random.Range(0, 30);
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = 15;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.scripts = new string[] {"�� ������ ������ ���忡�� ģ������ ���� å���� ������ �� �־�!"};
        node.percentage = Random.Range(0, 30);
        node.levelMinLimit = 0;
        node.levelMaxLimit = 20;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.scripts = new string[] {"���ο� �������� �����ϴ� ������ ���?"};
        node.percentage = Random.Range(0, 30);
        node.levelMinLimit = 0;
        node.levelMaxLimit = 40;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = 0;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "���������� �����ϸ� ���� ������ ���� �� �������� ����" };
        node.levelMinLimit = 0;
        node.levelMaxLimit = 50;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        // �Ϲ� ���
        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "���õ� ������ ��� Ǯ���?" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "������ �ϴٺ��� ���� ������ ������ ���� �� �ְ���?" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "���Ҿ�!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "���õ� ���� �Ϸ�!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "������ ����!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "(���� ����...)" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "������!!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "������ � ���� ������? ����!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        node = new ScriptDialogue();
        node.percentage = Random.Range(0, 30);
        node.scripts = new string[] { "�츰 �� �� �־�!" };
        node.levelMinLimit = -1;
        node.levelMaxLimit = -1;
        node.deskCount = -1;
        node.clothCount = -1;
        node.themeId = -1;
        scriptList.Add(node);

        for(int i =0; i < scriptList.Count; i++)
        {
            // �����˻�
            if(scriptList[i].levelMinLimit >= 0 && scriptList[i].levelMaxLimit >= 0)
            { 
                if(scriptList[i].levelMinLimit > GlobalValue.userData.level || scriptList[i].levelMaxLimit > GlobalValue.userData.level)
                {
                    scriptList.RemoveAt(i);
                }
            }

            // å��� �˻�
            if (scriptList[i].deskCount >= 0)
            { 
                if(GlobalValue.userData.deskCount > scriptList[i].deskCount)
                {
                    scriptList.RemoveAt(i);
                }
            }

            // �ǻ�� �˻�
            if (scriptList[i].clothCount >= 0)
            { 
                if(GlobalValue.userItemList.Count > scriptList[i].clothCount)
                {
                    scriptList.RemoveAt(i);
                }
            }

            // �׸� �˻�
            if (scriptList[i].themeId >= 0)
            { 
                for(int j =0; j < GlobalValue.userThemeList.Count; j++)
                {
                    if(GlobalValue.userThemeList[j].isEquip)
                    {
                        if(scriptList[i].themeId != GlobalValue.userThemeList[j].themeId)
                        {
                            scriptList.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }
}