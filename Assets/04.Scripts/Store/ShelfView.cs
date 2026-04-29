using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.AddressableAssets;

public class ShelfView : MonoBehaviour
{
    public enum ItemCategory
    {
        Cloth,
        Theme,
        Friend,
        Profile,
    }

    public ItemCategory itemCategory;

   
    [Header("Next / Previous")]
    public UIButton nextBtn;
    public UIButton previousBtn;

    [Header("Page Indicator")]
    public RectTransform indicatorGroup;
    public GameObject indicator;
    public Sprite[] indicatorSprites;

    [Header("Masking Obj")]
    public RectTransform maskingObj;

    [Header("Shelf Prefabs")]
    public GameObject clothShelfPrefab;
    public GameObject friendShelfPrefab;

    [Header("Payment Sprites")]
    public Sprite[] paymentSprites;

    [Header("Gender Buttons")]
    public UIButton maleBtn;
    public UIButton femaleBtn;

    [Header("Cloth Category Btns")]
    public UIButton eyeBtn;
    public UIButton lipBtn;
    public UIButton hairBtn;
    public UIButton shirtBtn;
    public UIButton pantsBtn;
    public UIButton shoesBtn;
    public UIButton accessoryBtn;
    public UIButton effectBtn;

    [Header("Cloth Preview")]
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
    public Transform effect_Front;
    public Transform effect_Back;

    [Header("Cloth Part Node")]
    //public GameObject hairNodeObj;
    //public GameObject shirtNodeObj;
    //public GameObject pantsNodeObj;
    //public GameObject shoesNodeObj;
    //public GameObject glassesNodeObj;
    //public GameObject earingNodeObj;
    //public GameObject paintingNodeObj;
    //public GameObject effectNodeObj;
    //public GameObject eyeNodeObj;
    //public GameObject lipNodeObj;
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

    [Header("Theme Preview")]
    public Transform themePreviewTr;
    public GameObject themePreviewPrefab;

    [Header("Cart")]
    public Transform contentTr;
    public GameObject selectNodeObj;
    public UIButton purchaseBtn;
    public TextMeshProUGUI talentTotalText;
    public TextMeshProUGUI heartTotalText;
    //public PayGroup payGroup;
    int cartTalentTotal =0;
    int cartHeartTotal = 0;

    List<Item> products = new List<Item>();
    List<Theme> themeProducts = new List<Theme>();

    List<UIView> clothShelfViewList = new List<UIView>();
    List<UIView> themeShelfViewList = new List<UIView>();
    List<UIView> friendShelfViewList = new List<UIView>();

    int currentPage = 1;
    int totalPage = -1;
    int categoryIdx = -1;
    bool selGender;
    List<Image> indicatorList;

    public int pagePerProduct = 6; // 페이지별 상품수

    public List<Item> clothCart = new List<Item>();
    ItemType curClothCategory = ItemType.hair;

    internal UIPopup friendInfoPopup = null;

    public List<GameObject> effectObjList = new List<GameObject>();

    private void OnEnable()
    {
        selGender = GlobalValue.userData.gender;

        if (clothShelfViewList.Count > 0)
            clothShelfViewList[0].Show();

        if(itemCategory == ItemCategory.Cloth)
        {
            for(int i =0; i <clothCart.Count; i++)
            {
                DeleteCartList(clothCart[i]);
            }
            clothCart.Clear();
            //payGroup.gameObject.SetActive(false);
            RefreshClothPreviewImage();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        // 성별 버튼을 누르면
        //  - 프리뷰 캐릭터의 성별이 바뀜
        //  - 입고 있던 상하의가 초기화. (해당 성별에 맞게)
        //  - 카트에서 상하의가 초기화.
        //  - 상하의 의류는 성별에 맞는 의류만 표출

        // - 카트를 비울 때...
        //      - List에서 해당 정보 지우기. (DeleteCartList(Item))
        //      - 카트에서 해당 오브젝트 파괴하기.
        //      - 카트에 담긴 상품 총액 재계산하기.
        if(maleBtn != null)
        { 
            maleBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                if(selGender == false)
                {
                    for (int i = 0; i < clothCart.Count;)
                    {
                        if (clothCart[i].itemType == ItemType.shirt || clothCart[i].itemType == ItemType.pants || clothCart[i].itemType == ItemType.tightShirt)
                        {
                            DeleteCartList(clothCart[i]);
                            clothCart.Remove(clothCart[i]);
                        }
                        else
                            i++;
                    }

                    CalculationCartTotal();

                    selGender = true;
                    currentPage = 1;
                    InitClothProduct(categoryIdx);
                    RefreshClothPreviewImage();
                }
            });
        }

        if(femaleBtn != null)
        {
            femaleBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                if(selGender == true)
                {
                    for(int i =0; i < clothCart.Count;)
                    {
                        if (clothCart[i].itemType == ItemType.shirt || clothCart[i].itemType == ItemType.pants || clothCart[i].itemType == ItemType.tightShirt)
                        {
                            DeleteCartList(clothCart[i]);
                            clothCart.Remove(clothCart[i]);
                        }
                        else
                            i++;
                    }

                    CalculationCartTotal();

                    selGender = false;
                    currentPage = 1;
                    InitClothProduct(categoryIdx);
                    RefreshClothPreviewImage();
                }
            });
        }

        #region 버튼 대기함수
        previousBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShowPrevPage();
        });

        nextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShowNextPage();
        });

        if(hairBtn != null)
        { 
            hairBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 0;
                InitClothProduct(0);
                curClothCategory = ItemType.hair;
            });
        }

        if(shirtBtn != null)
        {
            shirtBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 1;
                InitClothProduct(1);
                curClothCategory = ItemType.shirt;
            });
        }

        if(pantsBtn != null)
        {
            pantsBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 2;
                InitClothProduct(2);
                curClothCategory = ItemType.pants;
            });
        }

        if(shoesBtn != null)
        {
            shoesBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 3;
                InitClothProduct(3);
                curClothCategory = ItemType.shoes;
            });
        }

        if(accessoryBtn != null)
        {
            accessoryBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 10;
                InitClothProduct(10);
                curClothCategory = ItemType.accessory;
            });
        }

        if(effectBtn != null)
        {
            effectBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 20;
                InitClothProduct(20);
                curClothCategory = ItemType.effect;
            });
        }

        if(eyeBtn != null)
        {
            eyeBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 5;
                InitClothProduct(5);
                curClothCategory = ItemType.eye;
            });
        }

        if(lipBtn != null)
        {
            lipBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                currentPage = 1;
                categoryIdx = 6;
                InitClothProduct(6);
                curClothCategory = ItemType.lip;
            });
        }

        if(purchaseBtn != null)
            purchaseBtn.OnClick.OnTrigger.Event.AddListener(() =>
            {
                StartCoroutine(IRequestBuyClothItem());
            });

        #endregion

        if (itemCategory == ItemCategory.Cloth)
        { 
            categoryIdx = 0;
            InitClothProduct(0);
        }
        else if (itemCategory == ItemCategory.Theme)
            InitThemeProduct();
        else if (itemCategory == ItemCategory.Friend)
            InitFriendProduct();
    }

    public void RefreshClothPreviewImage() 
    {
        // 1. 처음 ShelfView에 진입했을 때 호출 (상점에 들어간 직후 또는 상점에서 의류 카테고리를 클릭했을 때)
        // 2. 의류 상품을 클릭해 미리보기를 했을 때 호출
        // 3. 카트에 담긴 상품을 클릭해 카트에서 뺐을 때 호출
        // 4. 성별버튼을 클릭해 미리보기의 신체를 변경했을 때 호출

        if (headImg == null || bodyImg == null || legImg == null || hairImg == null || shirtImg == null || pantsImg == null || shoesImg == null || eyeImg == null || lipImg == null)
            return;

        for(int i =0; i < effectObjList.Count; i++)
        {
            Addressables.ReleaseInstance(effectObjList[i]);
            Destroy(effectObjList[i]);
        }
        effectObjList.Clear();

        int skinColor = GlobalValue.userData.skinColor;
        string genderPath;

        if (selGender)
            genderPath = "Male";
        else
            genderPath = "Female";

        if(glassesImg.sprite != null)
        {
            Addressables.Release(glassesImg.sprite);
            glassesImg.sprite = null;
        }

        if(earingImg.sprite != null)
        {
            Addressables.Release(earingImg.sprite);
            earingImg.sprite = null;
        }

        if(paintingImg.sprite != null)
        {
            Addressables.Release(paintingImg.sprite);
            paintingImg.sprite = null;
        }

        #region 기존 입고 있던 의상 보여주기
        for (int i =0; i < GlobalValue.userItemList.Count; i++)
        {
            UserItem userItem = GlobalValue.userItemList[i];

            if (!userItem.isEquip)
                continue;

            string itemPath = "";
            string itemName = "";
            bool itemGender = false;

            foreach(Item item in GlobalValue.productList)
            {
                if(item.no == userItem.itemId)
                {
                    itemPath = item.path;
                    itemName = item.name;
                    itemGender = item.gender;
                }
            }

            if (selGender != itemGender && (userItem.itemType == ItemType.shirt || userItem.itemType == ItemType.tightShirt || userItem.itemType == ItemType.pants))
                continue;

            bool isExist = false;
            for(int j =0; j < clothCart.Count; j++)
            {
                if(clothCart[j].itemType == userItem.itemType)
                    isExist = true;

                if (clothCart[j].itemType == ItemType.shirt && userItem.itemType == ItemType.tightShirt)
                    isExist = true;

                if (clothCart[j].itemType == ItemType.tightShirt && userItem.itemType == ItemType.shirt)
                    isExist = true;
            }

            // 이미 카트에 있는 타입의 의류라면 굳이 기존꺼 안보여주기.
            if (isExist)
                continue;

            if (userItem.itemType == ItemType.hair)
            {
                string assetAddress = GlobalValue.charStandPath + "Hair/S_H_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (hairImg.sprite != null)
                    {
                        Addressables.Release(hairImg.sprite);
                    }

                    hairImg.sprite = spr.Result;
                };

                //hairImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + itemPath);
                //hairNodeObj.gameObject.SetActive(true);
                hairNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.shirt)
            {
                string assetAddress = GlobalValue.charStandPath + "Shirt/S_S_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                    {
                        Addressables.Release(shirtImg.sprite);
                    }

                    shirtImg.sprite = spr.Result;
                };

                //shirtImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + itemPath);
                bodyImg.rectTransform.SetSiblingIndex(3);

                //shirtNodeObj.gameObject.SetActive(true);
                shirtNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.tightShirt)
            {
                string assetAddress = GlobalValue.charStandPath + "Shirt/S_S_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                    {
                        Addressables.Release(shirtImg.sprite);
                    }

                    shirtImg.sprite = spr.Result;
                };

                bodyImg.rectTransform.SetSiblingIndex(2);
                //shirtNodeObj.gameObject.SetActive(true);
                shirtNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.pants)
            {
                string assetAddress = GlobalValue.charStandPath + "Pants/S_P_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (pantsImg.sprite != null)
                    {
                        Addressables.Release(pantsImg.sprite);
                    }

                    pantsImg.sprite = spr.Result;
                };

                //pantsImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + itemPath);
                //pantsNodeObj.gameObject.SetActive(true);
                pantsNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.shoes)
            {
                string assetAddress = GlobalValue.charStandPath + "Shoes/S_O_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shoesImg.sprite != null)
                    {
                        Addressables.Release(shoesImg.sprite);
                    }

                    shoesImg.sprite = spr.Result;
                };

                shoesNodeText.text = itemName;
            }
            else if(userItem.itemType == ItemType.glasses)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_G_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (glassesImg.sprite != null)
                    {
                        Addressables.Release(glassesImg.sprite);
                    }

                    glassesImg.sprite = spr.Result;
                    glassesImg.gameObject.SetActive(true);
                };

                glassesNodeText.text = itemName;
            }
            else if(userItem.itemType == ItemType.earing)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_E_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (earingImg.sprite != null)
                    {
                        Addressables.Release(earingImg.sprite);
                    }

                    earingImg.sprite = spr.Result;
                    earingImg.gameObject.SetActive(true);
                };

                earingNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.painting)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_A_" + itemPath + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (paintingImg.sprite != null)
                    {
                        Addressables.Release(paintingImg.sprite);
                    }

                    paintingImg.sprite = spr.Result;
                    paintingImg.gameObject.SetActive(true);
                };

                paintingNodeText.text = itemName;
            }
            else if (userItem.itemType == ItemType.effect)
            {
                GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                foreach(AssetReferenceGameObject effect in globalValue.effectUI_Front_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for(int i =0; i < handle.Result.Count; i++)
                        {
                            string key = handle.Result[i].PrimaryKey;

                            if (key.Contains(itemPath + "_Front"))
                            {
                                Addressables.InstantiateAsync(key, effect_Front).Completed += (obj) =>
                                {
                                    GameObject frontEffect = obj.Result;
                                    effectObjList.Add(frontEffect);
                                    //frontEffect.GetComponent<RectTransform>().sizeDelta = headImg.rectTransform.sizeDelta;

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;

                                    EffectData effectData = frontEffect.GetComponent<EffectData>();
                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        frontEffect.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        frontEffect.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        frontEffect.transform.parent = legImg.transform;
                                    }

                                    RectTransform rect = frontEffect.GetComponent<RectTransform>();
                                    rect.localScale = Vector2.one;
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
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
                        for(int i =0; i< handle.Result.Count; i++)
                        {
                            string key = handle.Result[i].PrimaryKey;

                            if(key.Contains(itemPath + "_Back"))
                            {
                                Addressables.InstantiateAsync(key, effect_Back).Completed += (obj) =>
                                {
                                    GameObject backEffect = obj.Result;
                                    effectObjList.Add(backEffect);

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;

                                    EffectData effectData = backEffect.GetComponent<EffectData>();
                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        backEffect.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        backEffect.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        backEffect.transform.parent = legImg.transform;
                                    }

                                    RectTransform rect = backEffect.GetComponent<RectTransform>();
                                    rect.localScale = Vector2.one;
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                };

                                break;
                            }
                        }

                        Addressables.Release(handle);
                    };
                }
                effectNodeText.text = itemName;
            }
            else if(userItem.itemType == ItemType.eye)
            {
                string assetAddress = GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.eyeColor + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (eyeImg.sprite != null)
                    {
                        Addressables.Release(eyeImg.sprite);
                    }

                    eyeImg.sprite = spr.Result;
                };

                eyeNodeText.text = itemName;
            }
            else if(userItem.itemType == ItemType.lip)
            {
                string assetAddress = GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + GlobalValue.userData.lipColor + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (lipImg.sprite != null)
                    {
                        Addressables.Release(lipImg.sprite);
                    }

                    lipImg.sprite = spr.Result;
                };

                lipNodeText.text = itemName;
            }
        }
        #endregion

        #region 카트에 담아놓은 의상 보여주기
        foreach (Item item in clothCart)
        {
            if (!item.gender)
                genderPath = "Female";

            if (item.itemType == ItemType.hair)
            {
                string assetAddress = GlobalValue.charStandPath + "Hair/S_H_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (hairImg.sprite != null)
                    {
                        Addressables.Release(hairImg.sprite);
                    }

                    hairImg.sprite = spr.Result;
                };

                hairNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.shirt)
            {
                string assetAddress = GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                    {
                        Addressables.Release(shirtImg.sprite);
                    }

                    shirtImg.sprite = spr.Result;
                    bodyImg.rectTransform.SetSiblingIndex(3);
                    Debug.LogWarning(shirtImg.sprite.name);
                };

                shirtNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.tightShirt)
            {
                string assetAddress = GlobalValue.charStandPath + "Shirt/S_S_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shirtImg.sprite != null)
                    {
                        Addressables.Release(shirtImg.sprite);
                    }

                    shirtImg.sprite = spr.Result;
                    bodyImg.rectTransform.SetSiblingIndex(2);
                    Debug.LogWarning(shirtImg.sprite.name);
                };

                shirtNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.pants)
            {
                string assetAddress = GlobalValue.charStandPath + "Pants/S_P_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (pantsImg.sprite != null)
                    {
                        Addressables.Release(pantsImg.sprite);
                    }

                    pantsImg.sprite = spr.Result;
                    Debug.LogWarning(pantsImg.sprite.name);
                };

                pantsNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.shoes)
            {
                string assetAddress = GlobalValue.charStandPath + "Shoes/S_O_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (shoesImg.sprite != null)
                    {
                        Addressables.Release(shoesImg.sprite);
                    }

                    shoesImg.sprite = spr.Result;
                };

                shoesNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.glasses)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_G_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (glassesImg.sprite != null)
                    {
                        Addressables.Release(glassesImg.sprite);
                    }

                    glassesImg.sprite = spr.Result;
                    glassesImg.gameObject.SetActive(true);
                };

                glassesNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.earing)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_E_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (earingImg.sprite != null)
                    {
                        Addressables.Release(earingImg.sprite);
                    }

                    earingImg.sprite = spr.Result;
                    earingImg.gameObject.SetActive(true);
                };

                earingNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.painting)
            {
                string assetAddress = GlobalValue.charStandPath + "Accessory/S_A_" + item.path + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (paintingImg.sprite != null)
                    {
                        Addressables.Release(paintingImg.sprite);
                    }

                    paintingImg.sprite = spr.Result;
                    paintingImg.gameObject.SetActive(true);
                };
                
                paintingNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.effect)
            {
                for (int i = 0; i < effectObjList.Count; i++)
                {
                    Addressables.ReleaseInstance(effectObjList[i]);
                    Destroy(effectObjList[i]);
                }
                effectObjList.Clear();
                GlobalValue globalValue = FindObjectOfType<GlobalValue>();

                foreach (AssetReferenceGameObject effect in globalValue.effectUI_Front_Prefabs_Ref)
                {
                    Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                    {
                        for(int i =0; i < handle.Result.Count; i++)
                        {
                            string key = handle.Result[i].PrimaryKey;

                            if(key.Contains(item.path + "_Front"))
                            {
                                Addressables.InstantiateAsync(key, effect_Front).Completed += (obj) =>
                                {
                                    GameObject frontEffect = obj.Result;
                                    effectObjList.Add(frontEffect);
                                    //frontEffect.GetComponent<RectTransform>().sizeDelta = headImg.rectTransform.sizeDelta;

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;

                                    EffectData effectData = frontEffect.GetComponent<EffectData>();
                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        frontEffect.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        frontEffect.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        frontEffect.transform.parent = legImg.transform;
                                    }

                                    RectTransform rect = frontEffect.GetComponent<RectTransform>();
                                    rect.localScale = Vector2.one;
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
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
                        for(int i =0; i < handle.Result.Count; i++)
                        {
                            string key = handle.Result[i].PrimaryKey;

                            if(key.Contains(item.path + "_Back"))
                            {
                                Addressables.InstantiateAsync(key, effect_Back).Completed += (obj) =>
                                {
                                    GameObject backEffect = obj.Result;
                                    effectObjList.Add(backEffect);

                                    Vector2 size = new Vector2(headImg.rectTransform.rect.width, headImg.rectTransform.rect.height);
                                    float rate = size.x / 320.0f;

                                    //backEffect.GetComponent<RectTransform>().sizeDelta = headImg.rectTransform.sizeDelta;
                                    EffectData effectData = backEffect.GetComponent<EffectData>();
                                    if (effectData.slotType == EffectData.SlotType.Head)
                                    {
                                        backEffect.transform.parent = headImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Body)
                                    {
                                        backEffect.transform.parent = bodyImg.transform;
                                    }
                                    else if (effectData.slotType == EffectData.SlotType.Leg)
                                    {
                                        backEffect.transform.parent = legImg.transform;
                                    }

                                    RectTransform rect = backEffect.GetComponent<RectTransform>();
                                    rect.localScale = Vector2.one;
                                    rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                    rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                };

                                break;
                            }
                        }

                        Addressables.Release(handle);
                    };
                }

                effectNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.eye)
            {
                string assetAddress = GlobalValue.charStandPath + "Eye/" + item.path + "/" + item.path + "_" + GlobalValue.userData.eyeColor + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (eyeImg.sprite != null)
                    {
                        Addressables.Release(eyeImg.sprite);
                    }

                    eyeImg.sprite = spr.Result;
                };

                eyeNodeText.text = item.name;
            }
            else if (item.itemType == ItemType.lip)
            {
                string assetAddress = GlobalValue.charStandPath + "Lip/" + item.path + "/" + item.path + "_" + GlobalValue.userData.lipColor + ".png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    if (lipImg.sprite != null)
                    {
                        Addressables.Release(lipImg.sprite);
                    }

                    lipImg.sprite = spr.Result;
                };

                lipNodeText.text = item.name;
            }
        }
        #endregion

        if (glassesImg.sprite == null)
        {
            glassesImg.gameObject.SetActive(false);
        }
        if (earingImg.sprite == null)
        {
            earingImg.gameObject.SetActive(false);
        }
        if (paintingImg.sprite == null)
        {
            paintingImg.gameObject.SetActive(false);
        }

        string headAssetAddress = "Skin/Stand/Head/Head_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(headAssetAddress).Completed += (spr) =>
        {
            if (headImg.sprite != null)
            {
                Addressables.Release(headImg.sprite);
            }

            headImg.sprite = spr.Result;
        };


        string bodyAssetAddress = "Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyAssetAddress).Completed += (spr) =>
        {
            if (bodyImg.sprite != null)
            {
                Addressables.Release(bodyImg.sprite);
            }

            bodyImg.sprite = spr.Result;
        };

        string legAssetAddress = "Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(legAssetAddress).Completed += (spr) =>
        {
            if (legImg.sprite != null)
            {
                Addressables.Release(legImg.sprite);
            }

            legImg.sprite = spr.Result;
        };
    }

    void ShowPrevPage()
    {
        if (currentPage > 1)
            currentPage--;
        else
            return;

        if (itemCategory == ItemCategory.Cloth)
        {
            clothShelfViewList[currentPage].Hide();
            clothShelfViewList[currentPage - 1].Show();
        }
        else if (itemCategory == ItemCategory.Theme)
        {
            themeShelfViewList[currentPage].Hide();
            themeShelfViewList[currentPage - 1].Show();
        }
        else if (itemCategory == ItemCategory.Friend)
        {
            friendShelfViewList[currentPage].Hide();
            friendShelfViewList[currentPage - 1].Show();
        }

        indicatorList[currentPage].sprite = indicatorSprites[0];
        indicatorList[currentPage - 1].sprite = indicatorSprites[1];
    }

    void ShowNextPage()
    {
        if (currentPage < totalPage)
            currentPage++;
        else
            return;

        if (itemCategory == ItemCategory.Cloth)
        {
            clothShelfViewList[currentPage - 2].Hide();
            clothShelfViewList[currentPage - 1].Show();
        }
        else if(itemCategory == ItemCategory.Theme)
        {
            themeShelfViewList[currentPage - 2].Hide();
            themeShelfViewList[currentPage - 1].Show();
        }
        else if(itemCategory == ItemCategory.Friend)
        {
            friendShelfViewList[currentPage - 2].Hide();
            friendShelfViewList[currentPage - 1].Show();
        }

        indicatorList[currentPage - 2].sprite = indicatorSprites[0];
        indicatorList[currentPage - 1].sprite = indicatorSprites[1];
    }

    public void RefreshThemePreview(GameObject duplicateObj, Theme theme)
    {
        int childCount = themePreviewTr.childCount;

        for(int i = 0; i<childCount; i++)
        {
            Destroy(themePreviewTr.GetChild(i).gameObject);
        }

        ThemePreview preview = Instantiate(themePreviewPrefab, themePreviewTr).GetComponent<ThemePreview>();
        preview.themeNameText.text = LocalizationTable.Get("store.theme_label_fmt", theme.korName);
        preview.paymentImg.sprite = paymentSprites[(int)theme.payment];
        preview.priceText.text = theme.price.ToString("#,##0");
        preview.theme = theme;
        RectTransform rect = Instantiate(duplicateObj, preview.previewTr).GetComponent<RectTransform>();
        rect.localPosition = Vector2.zero;
        rect.localScale = new Vector3(0.75f, 0.75f, 0.75f);

        Vector2 pivot = new Vector2(0.5f, 0.5f);
        rect.pivot = pivot;
        rect.anchorMin = pivot;
        rect.anchorMax = pivot;

        rect.sizeDelta = new Vector2(650, 600);
    }

    // 테마 상품 초기화
    public void InitThemeProduct()
    {
        // 테마는 미리 세팅되어 있는 관계로
        // 페이지 별로 버튼 위치 세팅 (이건 ThemeShelfPageNode에서 하기로...)
        // 여기서는 인디케이터 세팅 및 페이지 왔다리 갔다리 구현 ( 페이지 수는 마스킹 하위에 ShelfNode가 몇 개 있는지 알아내면 됨 )
        // 버튼을 눌렀을 때 정보 팝업과 미리보기 띄우기( 한개만 )
        // 다른 버튼을 눌렀을 때 이미 팝업과 미리보기가 띄워져 있다면 삭제하기

        int spacing = 50; // 페이지 인디케이터 간격
        indicatorList = new List<Image>();
        //products = new List<Item>();
        
        // 총 페이지 설정
        totalPage = maskingObj.childCount;

        for(int i =0; i < totalPage; i++)
        {
            UIView view = maskingObj.GetChild(i).GetComponent<UIView>();
            themeShelfViewList.Add(view);

            // 총 페이지 수가 짝수의 경우
            if (totalPage % 2 == 0)
            {
                int pos = (spacing / 2) - ((totalPage / 2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
            // 총 페이지 수가 홀수의 경우
            else
            {
                int pos = ((totalPage - 1) / (-2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
        }

        if(themeShelfViewList.Count > 0)
            themeShelfViewList[0].Show();
    }

    List<Friend> friendProductList;
    // 친구 상품 초기화
    public void InitFriendProduct()
    {
        int spacing = 50;
        indicatorList = new List<Image>();
        friendProductList = new List<Friend>();

        int child = maskingObj.childCount;
        for(int i =0; i <child; i++)
        {
            Destroy(maskingObj.GetChild(i).gameObject);
        }

        friendShelfViewList.Clear();
        foreach(Friend node in GlobalValue.friendList)
        {
            if (node.isStore == true)
            {
                friendProductList.Add(node);
            }
        }

        totalPage = friendProductList.Count / pagePerProduct;
        if ((friendProductList.Count % pagePerProduct) != 0)
            totalPage++;

        for(int i =0; i< totalPage; i++)
        {
            UIView nodeView = Instantiate(friendShelfPrefab, maskingObj).GetComponent<UIView>();
            friendShelfViewList.Add(nodeView);

            // 페이지별 선반 노드 설정
            FriendShelfPageNode shelfNode = nodeView.GetComponent<FriendShelfPageNode>();
            int index = 0; // 페이지 상품 수 (마지막 페이지는 상품수가 다를 수 있기 때문에)


            for (int j = 0; j < pagePerProduct; j++)
            {
                if (friendProductList.Count <= ((i * pagePerProduct) + j))
                    break;
                index++;
            }

            // 상품 정보 설정
            shelfNode.products = new Friend[index];
            for (int j = 0; j < index; j++)
            {
                shelfNode.products[j] = new Friend();
                shelfNode.products[j] = friendProductList[(i * pagePerProduct) + j];
            }

            shelfNode.InitProduct();
            nodeView.Hide();

            // 짝수의 경우
            if (totalPage % 2 == 0)
            {
                int pos = (spacing / 2) - ((totalPage / 2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
            // 홀수의 경우
            else
            {
                int pos = ((totalPage - 1) / (-2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
        }

        if (friendShelfViewList.Count > 0)
            friendShelfViewList[0].Show();
    }

    // 의상 상품 초기화
    public void InitClothProduct(int smallCategory)
    {
        int spacing = 50; // 페이지 인디케이터 간격
        indicatorList = new List<Image>();
        products = new List<Item>();

        int childCount = indicatorGroup.childCount;
        for (int j = 0; j < childCount; j++)
        {
            Destroy(indicatorGroup.GetChild(j).gameObject);
        }

        int child = maskingObj.childCount;
        for(int i = 0; i<child; i++)
        {
            Destroy(maskingObj.GetChild(i).gameObject);
        }

        clothShelfViewList.Clear();

        // 상품 리스트 설정
        foreach (Item node in GlobalValue.productList)
        {
            if (node.store == true)
            {
                if((int)node.itemType == smallCategory || (node.itemType == ItemType.tightShirt && smallCategory == 1))
                {
                    if(node.itemType == ItemType.shirt || node.itemType == ItemType.tightShirt || node.itemType == ItemType.pants)
                    {
                        if(node.gender == selGender)
                            products.Add(node);
                    }
                    else
                        products.Add(node);
                }
                else if(smallCategory == 10 && (int)node.itemType > 10 && (int)node.itemType < 20)
                {
                    products.Add(node);
                }
            }
        }

        // 총 페이지 설정
        totalPage = products.Count / pagePerProduct;
        if ((products.Count % pagePerProduct) != 0)
        {
            totalPage++;
        }

        // 페이지별 상품 설정
        for (int i = 0; i < totalPage; i++)
        {
            UIView nodeView = Instantiate(clothShelfPrefab, maskingObj).GetComponent<UIView>();
            clothShelfViewList.Add(nodeView);

            // 페이지별 선반 노드 설정
            ClothShelfPageNode shelfNode = nodeView.GetComponent<ClothShelfPageNode>();

            int index = 0; // 페이지 상품 수 (마지막 페이지는 상품수가 다를 수 있기 때문에)

            for (int j = 0; j < pagePerProduct; j++)
            {
                if (products.Count <= ((i * pagePerProduct) + j))
                    break;

                // 상품 이미지 설정
                //shelfNode.characterImages[j].sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + products[(i * pagePerProduct) + j].path);

                // 상품 재화 이미지 설정
                //shelfNode.paymentImages[j].sprite = paymentSprites[(int)products[(i * pagePerProduct) + j].payment];

                // 상품 가격 텍스트 설정
                //shelfNode.priceTexts[j].text = products[(i * pagePerProduct) + j].price.ToString("#,##0");

                index++;
            }

            // 상품 정보 설정
            shelfNode.products = new Item[index];
            for (int j = 0; j < index; j++)
            {
                shelfNode.products[j] = new Item();
                shelfNode.products[j] = products[(i * pagePerProduct) + j];
            }

            shelfNode.InitProduct();

            nodeView.Hide();

            // 짝수의 경우
            if (totalPage % 2 == 0)
            {
                int pos = (spacing / 2) - ((totalPage / 2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
            // 홀수의 경우
            else
            {
                int pos = ((totalPage - 1) / (-2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(indicator, indicatorGroup).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
        }

        if (clothShelfViewList.Count > 0)
            clothShelfViewList[0].Show();
    }

    public void AddCartList(Item item)
    {
        ClothSelectNode node = Instantiate(selectNodeObj, contentTr).GetComponent<ClothSelectNode>();
        node.item = item;
        node.productNameText.text = item.name;
        node.priceText.text = "- " + item.price;
        node.paymentImg.sprite = paymentSprites[(int)item.payment];

        //if (!payGroup.gameObject.activeSelf)
        //    payGroup.gameObject.SetActive(true);
    }


    public void DeleteCartList(Item item)
    {
        int childCount = contentTr.childCount;

        for(int i =0; i < childCount; i++)
        {
            ClothSelectNode node = contentTr.GetChild(i).GetComponent<ClothSelectNode>();
            if(node.productNameText.text == item.name)
            {
                StartCoroutine(node.IPlayAnimOff());
            }
        }
    }
    public void CalculationCartTotal()
    {
        cartTalentTotal = 0;
        cartHeartTotal = 0;

        for (int i = 0; i < clothCart.Count; i++)
        {
            if (clothCart[i].payment == Payment.talent)
                cartTalentTotal += clothCart[i].price;
            else if (clothCart[i].payment == Payment.heart)
                cartHeartTotal += clothCart[i].price;
        }

        talentTotalText.text = cartTalentTotal.ToString("#,##0");
        heartTotalText.text = cartHeartTotal.ToString("#,##0");
    }

    // 서버에 의류 아이템 구매 요청
    IEnumerator IRequestBuyClothItem()
    {
        int talent = GlobalValue.userData.talent;
        int heart = GlobalValue.userData.heart;

        // 유저에게 충분한 재화가 있는지...
        if (talent < cartTalentTotal)
            yield break;
        if (heart < cartHeartTotal)
            yield break;

        WWWForm form = new WWWForm();

        form.AddField("Input_userId", GlobalValue.userData.id);
        form.AddField("Input_count", clothCart.Count);
        for(int i =0; i<clothCart.Count; i++)
        {
            string tempFieldStr = "Input_item_" + i;
            form.AddField(tempFieldStr, clothCart[i].no);
        }

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyItemUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 구매 그룹 & 카트 비우기
                for(int i =0; i<clothCart.Count; i++)
                {
                    DeleteCartList(clothCart[i]);
                }
                clothCart.Clear();

                //StartCoroutine(payGroup.IPlayAnimOff());
                // 구매완료 & 구매연출
                StartCoroutine(IGetUserItem());
            }
        }

        yield break;
    }

    // 아이템 구매후 유저재화 정산하고 soldout표기하기 위해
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
        
        InitClothProduct((int)curClothCategory);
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
            GlobalValue.NotifyCurrencyUpdated();
        }
    }
}