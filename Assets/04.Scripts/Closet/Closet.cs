using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using Doozy.Engine.UI;
using TMPro;
using UnityEngine.Networking;

public class Closet : MonoBehaviour
{
    public UIButton backBtn;

    [Header("Gender Buttons")]
    public UIButton maleBtn;
    public UIButton femaleBtn;

    [Header("Category Buttons")]
    public UIButton skinBtn;
    public UIButton objectBtn;
    public UIButton friendBtn;
    public UIButton profileBtn;

    [Header("Cloth Category Buttons")]
    public UIButton eyeBtn;
    public UIButton lipBtn;
    public UIButton headBtn;
    public UIButton shirtBtn;
    public UIButton pantsBtn;
    public UIButton shoesBtn;
    public UIButton applyBtn; // 옷 바꾼거 적용하는 버튼
    public UIButton accessoryBtn;
    public UIButton effectBtn;

    [Header("Cloth Category Button Images")]
    public Image eyeBtnImg;
    public Image lipBtnImg;
    public Image hairBtnImg;
    public Image shirtBtnImg;
    public Image pantsBtnImg;
    public Image shoesBtnImg;
    public Image accBtnImg;
    public Image effBtnImg;

    [Header("Cloth Category Images")]
    public Image eyeImg;
    public Image lipImg;
    public Image hairImg;
    public Image shirtImg;
    public Image pantsImg;
    public Image shoesImg;
    public Image accImg;
    public Image effImg;

    [Header("Cloth Category On/Off Sprites")]
    public Sprite[] eyeSprs;
    public Sprite[] lipSprs;
    public Sprite[] hairSprs;
    public Sprite[] shirtSprs;
    public Sprite[] pantsSprs;
    public Sprite[] shoesSprs;
    public Sprite[] accSprs;
    public Sprite[] effSprs;

    [Header("Button State Images")]
    public Image skinOnOffImg;
    public Image objectOnOffImg;
    public Image friendOnOffImg;
    public Image profileOnOffImg;

    [Header("Button Sprites")]
    public Sprite[] skinOnOffSprites;
    public Sprite[] objectOnOffSprites;
    public Sprite[] friendOnOffSprites;
    public Sprite[] profileOnOffSprites;

    [Header("교체 버튼 스프라이트")]
    public Sprite[] changeButtonSprites;

    [Header("Dummy 옷 Image")]
    public Image eyeImage;
    public Image lipImage;
    public Image hairImage;
    public Image shirtImage;
    public Image pantsImage;
    public Image shoesImage;
    public Image glassesImage;
    public Image earingImage;
    public Image paintingImage;
    public Transform effectFront;
    public Transform effectBack;

    public RectTransform bodyRect;

    [Header("피부 Image")]
    public Image headImage;
    public Image bodyImage;
    public Image legImage;

    [Header("Body Colors")]
    public UIButton paletteBtn;
    public UIView   paletteView;
    public UIButton skinColorViewBtn;
    public UIButton eyeColorViewBtn;
    public UIButton lipColorViewBtn;
    public UIButton[] skinColorBtns;
    public UIButton[] eyeColorBtns;
    public UIButton[] lipColorBtn;
    public UIView skinColorView;
    public UIView eyeColorView;
    public UIView lipColorView;

    [Header("Body Colors Images")]
    public Image skinColorImg;
    public Image eyeColorImg;
    public Image lipColorImg;
    public Image skinColorBtnImg;
    public Image eyeColorBtnImg;
    public Image lipColorBtnImg;

    [Header("유저 정보")]
    public TextMeshProUGUI nickName;
    public Image expGague;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI heartText;
    public TextMeshProUGUI talentText;
    public TextMeshProUGUI commuText;

    [Header("프로필 이미지")]
    public Image headSkinImg;
    public Image bodySkinImg;

    public Image hairProfileImg;
    public Image shirtProfileImg;
    public Image glassesProfileImg;
    public Image earingProfileImg;
    public Image paintingProfileImg;

    public Image eyeProfileImg;
    public Image lipProfileImg;

    // 피부색
    int skinColor = 1;
    // 홍채색
    int eyeColor = 1;
    // 입술색
    int lipColor = 1;

    [Header("기타")]
    public GameObject characterCardPrefab;
    public RectTransform itemContent;

    // Dummy의 사이즈 조절을 위한 거리구하기
    public RectTransform clothViewBackRect; // 의류 리스트 배경의 Rect
    public RectTransform skinColorListRect; // 피부선택 스크롤의 Rect
    public RectTransform dummyTr;
    internal List<UserItem> selectedItemList = new List<UserItem>();
    internal List<int> releasedItemList = new List<int>();  // 다른 성별의 상의, 하의는 착용 그대로 유지하기.

    bool isFirstEnt = true; // Closet 최초진입

    ItemType selType = ItemType.hair;

    public Doozy.Engine.Nody.GraphController closetGraphCtrl;

    public GameAbilityText abt;

    bool selGender = GlobalValue.userData.gender; // 선택한 의상 성별 (true면 남자, false면 여자) 처음 시작시에는 착용한 의상설정

    List<GameObject> effectList = new List<GameObject>();

    private void OnEnable()
    {
        DummySizeInit();

        selGender = GlobalValue.userData.gender; // 선택한 의상 성별 (true면 남자, false면 여자) 처음 시작시에는 착용한 의상설정

        RefreshUserMoney();
        ProfileInit();

        skinOnOffImg.sprite = skinOnOffSprites[1];
        objectOnOffImg.sprite = objectOnOffSprites[0];
        friendOnOffImg.sprite = friendOnOffSprites[0];
        profileOnOffImg.sprite = profileOnOffSprites[0];

        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.Closet));

        isFirstEnt = true;
        selectedItemList = new List<UserItem>();
        RefreshItemList();

        // 진입시 젠더설정
        skinColor = GlobalValue.userData.skinColor;
        ChangeSkinColor(GlobalValue.userData.skinColor, selGender);

        eyeColor = GlobalValue.userData.eyeColor;
        ChangeEyeColor(eyeColor);

        lipColor = GlobalValue.userData.lipColor;
        ChangeLipColor(lipColor);

        closetGraphCtrl.GoToNodeByName("Item");

        if(!GlobalValue.userData.removeAd)
#if !UNITY_IOS
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
#else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
#endif
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    // 상의를 선택하고 하의 카테고리로 넘어갔는데 상의 미리보기가 취소되는 경우

    private void Start()
    {
        backBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GameObject.Find("GameManager").GetComponent<GameManager>().PlayLobbyBGM();
            isFirstEnt = false; 
            applyBtn.gameObject.SetActive(false);

            if(FriendManager.assignedList.Count > 0 )
            {
                abt.DelegateShowPanelCo();
            }
        });

        maleBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(selGender != true)
            {
                selGender = true;
                isFirstEnt = true;

                selectedItemList.Clear();
                ChangeSkinColor(skinColor, selGender);
                RefreshItemList();
                CheckChanges();
            }
        });

        femaleBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(selGender != false)
            { 
                selGender = false;
                isFirstEnt = true;

                selectedItemList.Clear();
                ChangeSkinColor(skinColor, selGender);
                RefreshItemList();
                CheckChanges();
            }
        });

        #region 버튼 대기함수
        skinBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinOnOffImg.sprite = skinOnOffSprites[1];
            objectOnOffImg.sprite = objectOnOffSprites[0];
            friendOnOffImg.sprite = friendOnOffSprites[0];
            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        objectBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinOnOffImg.sprite = skinOnOffSprites[0];
            objectOnOffImg.sprite = objectOnOffSprites[1];
            friendOnOffImg.sprite = friendOnOffSprites[0];
            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        friendBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinOnOffImg.sprite = skinOnOffSprites[0];
            objectOnOffImg.sprite = objectOnOffSprites[0];
            friendOnOffImg.sprite = friendOnOffSprites[1];
            profileOnOffImg.sprite = profileOnOffSprites[0];
        });

        profileBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinOnOffImg.sprite = skinOnOffSprites[0];
            objectOnOffImg.sprite = objectOnOffSprites[0];
            friendOnOffImg.sprite = friendOnOffSprites[0];
            profileOnOffImg.sprite = profileOnOffSprites[1];
        });

        eyeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.eye;
            BtnsSpriteSwitch(ItemType.eye);
            RefreshItemList();
        });

        lipBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.lip;
            BtnsSpriteSwitch(ItemType.lip);
            RefreshItemList();
        });

        headBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.hair;
            BtnsSpriteSwitch(ItemType.hair);
            RefreshItemList();

        });

        shirtBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.shirt;
            BtnsSpriteSwitch(ItemType.shirt);
            RefreshItemList();
        });

        pantsBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.pants;
            BtnsSpriteSwitch(ItemType.pants);
            RefreshItemList();
        });

        shoesBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.shoes;
            BtnsSpriteSwitch(ItemType.shoes);
            RefreshItemList();
        });

        accessoryBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.accessory;
            BtnsSpriteSwitch(ItemType.accessory);
            RefreshItemList();
        });

        effectBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            selType = ItemType.effect;
            BtnsSpriteSwitch(ItemType.effect);
            RefreshItemList();
        });

        applyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            int[] itemList = new int[selectedItemList.Count];

            for (int i = 0; i < itemList.Length; i++)
            {
                itemList[i] = selectedItemList[i].no;
            }

            // selGender로 아바타 설정하기.
            // 상의와 하의는 현재 선택중이 아닌 성별의 착용중인 아이템을 넘기기

            applyBtn.gameObject.SetActive(false);
            StartCoroutine(IUpdateEquipCloth(itemList, releasedItemList));
            //StartCoroutine(IUpdateSkinColor());
        });

        paletteBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(!paletteView.IsHiding || !paletteView.IsShowing)
            {
                paletteView.Toggle();

                if(paletteView.IsShowing)
                {
                    skinColorView.Show();
                    eyeColorView.Hide();
                    lipColorView.Hide();
                }

                if(paletteView.IsHiding)
                {
                    skinColorView.Hide();
                    eyeColorView.Hide();
                    lipColorView.Hide();
                }
            }
        });

        skinColorViewBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinColorView.Show();
            eyeColorView.Hide();
            lipColorView.Hide();

            SkinColorBtnsSpriteSwitch(ItemType.hair);
        });

        eyeColorViewBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinColorView.Hide();
            eyeColorView.Show();
            lipColorView.Hide();
            SkinColorBtnsSpriteSwitch(ItemType.eye);
        });

        lipColorViewBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            skinColorView.Hide();
            eyeColorView.Hide();
            lipColorView.Show();
            SkinColorBtnsSpriteSwitch(ItemType.lip);
        });

        for (int i = 0; i < skinColorBtns.Length; i++)
        {
            int tempIdx = i + 1;

            skinColorBtns[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                skinColor = tempIdx;
                ChangeSkinColor(skinColor, selGender);
            });
        }

        for(int i =0; i < eyeColorBtns.Length; i++)
        {
            int tempIdx = i + 1;
            eyeColorBtns[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                eyeColor = tempIdx;
                ChangeEyeColor(eyeColor);
            });
        }

        for(int  i= 0; i < lipColorBtn.Length; i++)
        {
            int tempIdx = i + 1;
            lipColorBtn[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                lipColor = tempIdx;
                ChangeLipColor(lipColor);
            });
        }
        #endregion

        BtnsSpriteSwitch(ItemType.hair);
        SkinColorBtnsSpriteSwitch(ItemType.hair);

    }

    //float timer = 2.0f;
    //private void Update()
    //{
    //    timer -= Time.deltaTime;

    //    if(timer <= 0.0)
    //    {
    //        timer = 2.0f;
    //        Debug.LogWarning("-------------------");

    //        for (int i =0; i< selectedItemList.Count; i++)
    //        {
    //            for(int j =0; j < GlobalValue.productList.Count; j++)
    //            {
    //                if(GlobalValue.productList[j].no == selectedItemList[i].itemId)
    //                {
    //                    Debug.LogWarning(GlobalValue.productList[j].name);
    //                }
    //            }
    //        }
    //    }
    //}

    // 화면 크기에 맞추어 더미 사이즈 조절
    void DummySizeInit()
    {
        // 하단의 의류목록 배경의 상단으로부터 피부 색깔리스트 하단까지의 거리
        //float factor = Screen.height / 1920; // MasterCanvas의 CanvasScaler Ref Resolution 기준값이 FHD 이므로 현재 해상도에 맞게 계수값을 구함
        float canvasHeight = GameObject.Find("MasterCanvas").GetComponent<RectTransform>().sizeDelta.y;
        float dist = (canvasHeight + skinColorListRect.anchoredPosition.y - clothViewBackRect.rect.yMax);
        float size = dist * 0.7f;
        dummyTr.sizeDelta = new Vector2(size, size);
    }

    void ProfileInit()
    {
        nickName.text = GlobalValue.userData.nickName;
        levelText.text = GlobalValue.userData.level.ToString();
        expGague.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]);
        commuText.text = GlobalValue.userData.church;
    }

    #region 카테고리 버튼 그룹 스프라이트 스위치 함수들
    // 피부 색상값 버튼 그룹의 스프라이트 스위치.
    void SkinColorBtnsSpriteSwitch(ItemType itemType)
    {
        // Skin Color Set
        if (itemType == ItemType.hair)
        {
            // 버튼 표시 On/Off
            skinColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // 부위 표시 On/Off
            skinColorImg.sprite = hairSprs[1];
        }
        else
        {
            skinColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            skinColorImg.sprite = hairSprs[0];
        }

        // Eye Color Set
        if (itemType == ItemType.eye)
        {
            // 버튼 표시 On/Off
            eyeColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // 부위 표시 On/Off
            eyeColorImg.sprite = eyeSprs[1];
        }
        else
        {
            eyeColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            eyeColorImg.sprite = eyeSprs[0];
        }

        // Lip Color Set
        if (itemType == ItemType.lip)
        {
            // 버튼 표시 On/Off
            lipColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // 부위 표시 On/Off
            lipColorImg.sprite = lipSprs[1];
        }
        else
        {
            lipColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            lipColorImg.sprite = lipSprs[0];
        }
    }

    // 의류 카테고리 버튼 그룹의 스프라이트를 스위치하기.
    void BtnsSpriteSwitch(ItemType itemType)
    {
        if(itemType == ItemType.eye)
        {
            // 버튼 표시 On/Off
            eyeBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // 부위 표시 On/Off
            eyeImg.sprite = eyeSprs[1];
        }
        else
        {
            eyeBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            eyeImg.sprite = eyeSprs[0];
        }

        if(itemType == ItemType.lip)
        {
            lipBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            lipImg.sprite = lipSprs[1];
        }
        else
        {
            lipBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            lipImg.sprite = lipSprs[0];
        }

        if (itemType == ItemType.hair)
        {
            hairBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            hairImg.sprite = hairSprs[1];
        }
        else
        {
            hairBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            hairImg.sprite = hairSprs[0];
        }

        if (itemType == ItemType.shirt)
        {
            shirtBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            shirtImg.sprite = shirtSprs[1];
        }
        else
        {
            shirtBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            shirtImg.sprite = shirtSprs[0];
        }

        if (itemType == ItemType.pants)
        {
            pantsBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            pantsImg.sprite = pantsSprs[1];
        }
        else
        {
            pantsBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            pantsImg.sprite = pantsSprs[0];
        }

        if (itemType == ItemType.shoes)
        {
            shoesBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            shoesImg.sprite = shoesSprs[1];
        }
        else
        {
            shoesBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            shoesImg.sprite = shoesSprs[0];
        }

        if (itemType == ItemType.accessory)
        {
            accBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            accImg.sprite = accSprs[1];
        }
        else
        {
            accBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            accImg.sprite = accSprs[0];
        }

        if (itemType == ItemType.effect)
        {
            effBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);
            effImg.sprite = effSprs[1];
        }
        else
        {
            effBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            effImg.sprite = effSprs[0];
        }
    }
    #endregion

    #region 피부/눈/입술 색깔 변경 함수
    void ChangeSkinColor(int skinColor, bool gender)
    {
        string genderPath = "Male";
        string bodyPath;

        if (gender == true)
        {
            // 남자일경우
            genderPath = "Male";
        }
        else
            genderPath = "Female";

        // 머리 설정
        bodyPath = "Skin/Stand/Head/Head_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (headImage.sprite != null)
                Addressables.Release(headImage.sprite);
            headImage.sprite = spr.Result;
        };

        // 상체 설정
        bodyPath = "Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodyImage.sprite != null)
                Addressables.Release(bodyImage.sprite);
            bodyImage.sprite = spr.Result;
        };

        // 하체 설정
        bodyPath = "Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (legImage.sprite != null)
                Addressables.Release(legImage.sprite);
            legImage.sprite = spr.Result;
        };

        CheckChanges();
    }

    void ChangeEyeColor(int eyeColor)
    {
        string eyePath = "";
        string itemPath = "";

        for(int i =0; i< selectedItemList.Count; i++)
        {
            if(selectedItemList[i].itemType == ItemType.eye)
            {
                for(int j =0; j<GlobalValue.productList.Count; j++)
                {
                    if(selectedItemList[i].itemId == GlobalValue.productList[j].no)
                    {
                        itemPath = GlobalValue.productList[j].path;
                    }
                }
            }
        }

        if(!string.IsNullOrEmpty(itemPath))
        {
            eyePath = GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + eyeColor + ".png";
            Addressables.LoadAssetAsync<Sprite>(eyePath).Completed += (spr) =>
            {
                if (spr.Status != AsyncOperationStatus.Succeeded) return;
                if (eyeImage.sprite != null)
                    Addressables.Release(eyeImage.sprite);
                eyeImage.sprite = spr.Result;
            };
        }

        CheckChanges();
    }

    void ChangeLipColor(int lipColor)
    {
        string lipPath = "";
        string itemPath = "";

        for (int i = 0; i < selectedItemList.Count; i++)
        {
            if (selectedItemList[i].itemType == ItemType.lip)
            {
                for (int j = 0; j < GlobalValue.productList.Count; j++)
                {
                    if (selectedItemList[i].itemId == GlobalValue.productList[j].no)
                    {
                        itemPath = GlobalValue.productList[j].path;
                    }
                }
            }
        }

        if(!string.IsNullOrEmpty(itemPath))
        { 
            lipPath = GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + lipColor + ".png";
            Addressables.LoadAssetAsync<Sprite>(lipPath).Completed += (spr) =>
            {
                if (spr.Status != AsyncOperationStatus.Succeeded) return;
                if (lipImage.sprite != null)
                    Addressables.Release(lipImage.sprite);

                lipImage.sprite = spr.Result;
            };
        }
        CheckChanges();
    }
    #endregion

    public void RefreshUserMoney()
    {
        talentText.text = GlobalValue.userData.talent.ToString("#,##0");
        heartText.text = GlobalValue.userData.heart.ToString("#,##0");
    }

    public void RefreshItemList()
    {
        for (int i = 0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
            Destroy(effectList[i]);
        }
        effectList.Clear();

        int child = itemContent.childCount;
        releasedItemList.Clear();
        // 인벤토리 초기화
        for(int i =0; i < child; i++)
        {
            Destroy(itemContent.GetChild(i).gameObject);
        }

        for (int i =0; i < GlobalValue.userItemList.Count; i++)
        {
            UserItem userItem = GlobalValue.userItemList[i];

            ItemCardNode node = null;

            // 아이템 카드는 선택한 카테고리와 일치할 때만...
            if (userItem.itemType == selType || (selType == ItemType.shirt && userItem.itemType == ItemType.tightShirt)) // 여기서는 악세사리 제외
            {
                // 상의와 하의의 경우에는...
                if(selType == ItemType.shirt || selType == ItemType.pants)
                {
                    // 성별을 구분하여 인스턴싱
                    if (GlobalValue.userItemList[i].gender == selGender)
                    {
                        // 아이템 카드 인스턴스
                        node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();
                        node.userItem = userItem;
                    }
                }
                else // 나머지의 경우 성별을 구분하지 않고 인스턴스
                {
                    // 아이템 카드 인스턴스 (이펙트도 여기에 포함)
                    node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();

                    node.userItem = userItem;
                }

                // 장착 여부
                if(node != null)
                {
                    if(node.userItem.isEquip)
                        node.equipmentText.gameObject.SetActive(true);
                    else if(!node.userItem.isEquip)
                        node.equipmentText.gameObject.SetActive(false);
                }
            }

            // 악세서리 범위
            if (selType == ItemType.accessory && ((int)userItem.itemType > 10 && (int)userItem.itemType < 20))
            {
                // 아이템 카드 인스턴스
                node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();
                node.userItem = userItem;

                // 장착 여부
                if (node.userItem.isEquip)
                    node.equipmentText.gameObject.SetActive(true);
                else
                    node.equipmentText.gameObject.SetActive(false);
            }

            Item matchingItem = new Item();

            // 유저아이템에 해당하는 "아이템 정보" 찾기
            for (int j =0; j < GlobalValue.productList.Count; j++)
            {
                if(userItem.itemId == GlobalValue.productList[j].no)
                {
                    matchingItem = GlobalValue.productList[j];
                    break;
                }
            }

            if(node != null)
            {
                if (userItem.itemType == ItemType.effect)
                {
                    node.effectPath = matchingItem.path;
                }
            }

            // 리소스 가져올 경로 정하기
            string typePath = "";
            Image tempImg = null;

            if((int)matchingItem.itemType == 0)
            {
                typePath = "Hair/S_H_";
                tempImg = hairImage;
            }
            else if((int)matchingItem.itemType == 1)
            {
                typePath = "Shirt/S_S_";
                tempImg = shirtImage;
            }
            else if((int)matchingItem.itemType == 4)
            {
                typePath = "Shirt/S_S_";
                tempImg = shirtImage;
            }
            else if ((int)matchingItem.itemType == 2)
            {
                typePath = "Pants/S_P_";
                tempImg = pantsImage;
            }
            else if ((int)matchingItem.itemType == 3)
            {
                typePath = "Shoes/S_O_";
                tempImg = shoesImage;
            }
            else if(matchingItem.itemType == ItemType.glasses)
            {
                typePath = "Accessory/S_G_";
                tempImg = glassesImage;
            }
            else if(matchingItem.itemType == ItemType.earing)
            {
                typePath = "Accessory/S_E_";
                tempImg = earingImage;
            }
            else if (matchingItem.itemType == ItemType.painting)
            {
                typePath = "Accessory/S_A_";
                tempImg = paintingImage;
            }
            else if(matchingItem.itemType == ItemType.eye)
            {
                typePath = "Eye/" + matchingItem.path + "/";
                tempImg = eyeImage;
            }
            else if(matchingItem.itemType == ItemType.lip)
            {
                typePath = "Lip/" + matchingItem.path + "/";
                tempImg = lipImage;
            }

            // 스프라이트 리소스 가져오기
            string itemPath = GlobalValue.charStandPath + typePath + matchingItem.path;

            if(matchingItem.itemType == ItemType.eye)
            {
                itemPath += "_" + eyeColor;
            }
            else if ( matchingItem.itemType == ItemType.lip)
            {
                itemPath += "_" + lipColor;
            }

            // 아이템 카드
            if (node != null)
            {
                if(matchingItem.itemType != ItemType.effect)
                {
                    Addressables.LoadAssetAsync<Sprite>(itemPath + ".png").Completed += (spr) =>
                    {
                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                        if (node.itemImage.sprite != null)
                            Addressables.Release(node.itemImage.sprite);
                        node.itemImage.sprite = spr.Result;
                    };
                }
                else if (matchingItem.itemType == ItemType.effect)
                {
                    node.headImg.SetActive(false);
                    node.bodyImg.SetActive(false);
                    node.legImg.SetActive(false);
                    // 이펙트일 경우
                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                    node.itemImage.gameObject.SetActive(false); // 기존 이미지 끄기

                    foreach (AssetReferenceGameObject effect in globalValue.effectUI_Front_Prefabs_Ref)
                    {
                        Addressables.LoadResourceLocationsAsync(effect).Completed += (handle) =>
                        {
                            if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                            for (int i = 0; i < handle.Result.Count; i++)
                            {
                                string key = handle.Result[i].PrimaryKey;

                                if (key.Contains(matchingItem.path + "_Front"))
                                {
                                    Addressables.InstantiateAsync(key, node.productTr).Completed += (obj) =>
                                    {
                                        if (obj.Status != AsyncOperationStatus.Succeeded) return;
                                        GameObject effectImg = obj.Result;
                                        effectImg.transform.localPosition = new Vector2(3, -1);
                                        RectTransform imgRect = effectImg.GetComponent<RectTransform>();
                                        imgRect.localScale = Vector2.one;

                                        imgRect.anchorMin = new Vector2(0.5f, 0.5f);
                                        imgRect.anchorMax = new Vector2(0.5f, 0.5f);
                                        imgRect.sizeDelta = new Vector2(256.0f, 256.0f);

                                        node.effectList.Add(effectImg);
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
                            if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                            for (int i = 0; i < handle.Result.Count; i++)
                            {
                                string key = handle.Result[i].PrimaryKey;

                                if (key.Contains(matchingItem.path + "_Back"))
                                {
                                    Addressables.InstantiateAsync(key, node.productTr).Completed += (obj) =>
                                    {
                                        if (obj.Status != AsyncOperationStatus.Succeeded) return;
                                        GameObject effectImg = obj.Result;
                                        effectImg.transform.localPosition = new Vector2(3, -1);
                                        RectTransform imgRect = effectImg.GetComponent<RectTransform>();
                                        imgRect.localScale = Vector2.one;
                                        imgRect.SetAsFirstSibling();

                                        imgRect.anchorMin = new Vector2(0.5f, 0.5f);
                                        imgRect.anchorMax = new Vector2(0.5f, 0.5f);
                                        imgRect.sizeDelta = new Vector2(256.0f, 256.0f);
                                        node.effectList.Add(effectImg);
                                    };
                                    break;
                                }
                            }
                            Addressables.Release(handle);
                        };
                    }
                }

                node.itemName.text = matchingItem.name;
                node.type = matchingItem.itemType;
            }

            // 입고있던 옷으로 아바타 설정
            // But!! 이미 selectedItemList에 같은 유형의 아이템이 있다면 추가하지 않는다.
            if (userItem.isEquip)
            {
                bool isDo = true;    // 셀렉티드에 이미 같은 유형의 항목이 있는지
                bool isExist = false; // 셀렉티드에 이미 해당 항목이 있는지

                // 이미 같은 유형인데 다른 아이템이 선택되어 있는지 검사
                for (int j =0; j<selectedItemList.Count; j++)
                {
                    if(selectedItemList[j].itemType == userItem.itemType || (selectedItemList[j].itemType == ItemType.shirt && userItem.itemType == ItemType.tightShirt)
                        || (selectedItemList[j].itemType == ItemType.tightShirt && userItem.itemType == ItemType.shirt))
                    {
                        if(userItem.no != selectedItemList[j].no)
                        {
                            isDo = false; // false라면 아바타를 이 아이템으로 바꿔주거나 선택됐다는 테두리 표시를 안켜도 된다.
                        }

                        isExist = true;
                    }
                }

                if (tempImg != null || matchingItem.itemType == ItemType.effect)
                {
                    // 상의와 하의인 경우 성별 구분해서 입기.
                    if (userItem.itemType == ItemType.shirt || userItem.itemType == ItemType.tightShirt || userItem.itemType == ItemType.pants)
                    {
                        if(selGender == userItem.gender && isDo)
                        {
                            Addressables.LoadAssetAsync<Sprite>(itemPath + ".png").Completed += (spr) =>
                            {
                                if (spr.Status != AsyncOperationStatus.Succeeded) return;
                                if (tempImg.sprite != null)
                                    Addressables.Release(tempImg.sprite);
                                tempImg.sprite = spr.Result;
                            };
                        }
                        // 다른 성별의 상의 하의는 장착을 유지하기 위함.
                        else if(selGender != userItem.gender)
                        {
                            releasedItemList.Add(userItem.no);
                        }

                        // 타이트 셔츠가 바지보다 위로 올라와야 함.
                        if (userItem.itemType == ItemType.tightShirt && userItem.isEquip && selGender == userItem.gender && isDo)
                        {
                            bodyRect.SetSiblingIndex(2);
                        }

                        // 그냥 셔츠가 바지보다 아래로 내려가야 함.
                        if (userItem.itemType == ItemType.shirt && userItem.isEquip && selGender == userItem.gender && isDo)
                        {
                            bodyRect.SetSiblingIndex(3);
                        }
                    }
                    else
                    { 
                        // 아이템 목록 노드에 스프라이트 넣기
                        if (isDo)
                        {
                            if ((int)userItem.itemType >= 10 && (int)userItem.itemType < 20)
                            {
                                if (isFirstEnt)
                                {
                                    Addressables.LoadAssetAsync<Sprite>(itemPath + ".png").Completed += (spr) =>
                                    {
                                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                                        if (tempImg.sprite != null)
                                            Addressables.Release(tempImg.sprite);
                                        tempImg.sprite = spr.Result;

                                        if (glassesImage.sprite != null)
                                            glassesImage.gameObject.SetActive(true);
                                        else if (earingImage.sprite != null)
                                            earingImage.gameObject.SetActive(true);
                                        else if (paintingImage.sprite != null)
                                            paintingImage.gameObject.SetActive(true);
                                    };
                                }
                            }
                            else
                            {
                                if(userItem.itemType != ItemType.effect)
                                {
                                    Addressables.LoadAssetAsync<Sprite>(itemPath + ".png").Completed += (spr) =>
                                    {
                                        if (spr.Status != AsyncOperationStatus.Succeeded) return;
                                        if (tempImg.sprite != null)
                                            Addressables.Release(tempImg.sprite);
                                        tempImg.sprite = spr.Result;
                                    };
                                }
                                else if(userItem.itemType == ItemType.effect)
                                {
                                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                                    foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Front_Prefabs_Ref)
                                    {
                                        Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
                                        {
                                            if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                                            for(int i=0; i<handle.Result.Count; i++)
                                            {
                                                string key = handle.Result[i].PrimaryKey;

                                                if(key.Contains(matchingItem.path + "_Front"))
                                                { 
                                                    Addressables.InstantiateAsync(key, effectFront).Completed += (obj) =>
                                                    {
                                                        if (obj.Status != AsyncOperationStatus.Succeeded) return;
                                                        GameObject effect = obj.Result;
                                                        EffectData effectData = effect.GetComponent<EffectData>();

                                                        if (effectData.slotType == EffectData.SlotType.Head)
                                                        {
                                                            effect.transform.parent = headImage.transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Body)
                                                        {
                                                            effect.transform.parent = bodyImage.transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Leg)
                                                        {
                                                            effect.transform.parent = legImage.transform;
                                                        }

                                                        Vector2 size = new Vector2(headImage.rectTransform.rect.width, headImage.rectTransform.rect.height);
                                                        float rate = size.x / 320.0f;
                                                        RectTransform rect = effect.GetComponent<RectTransform>();
                                                        rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                        rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                                        rect.localScale = Vector2.one;
                                                        effectList.Add(effect);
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
                                            if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                                            for(int i =0; i<handle.Result.Count; i++)
                                            {
                                                string key = handle.Result[i].PrimaryKey;

                                                if(key.Contains(matchingItem.path + "_Back"))
                                                {
                                                    Addressables.InstantiateAsync(key, effectBack).Completed += (obj) =>
                                                    {
                                                        if (obj.Status != AsyncOperationStatus.Succeeded) return;
                                                        GameObject effect = obj.Result;
                                                        EffectData effectData = effect.GetComponent<EffectData>();

                                                        if (effectData.slotType == EffectData.SlotType.Head)
                                                        {
                                                            effect.transform.parent = headImage.transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Body)
                                                        {
                                                            effect.transform.parent = bodyImage.transform;
                                                        }
                                                        else if (effectData.slotType == EffectData.SlotType.Leg)
                                                        {
                                                            effect.transform.parent = legImage.transform;
                                                        }

                                                        Vector2 size = new Vector2(headImage.rectTransform.rect.width, headImage.rectTransform.rect.height);
                                                        float rate = size.x / 320.0f;
                                                        RectTransform rect = effect.GetComponent<RectTransform>();
                                                        rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                                                        rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);
                                                        rect.localScale = Vector2.one;
                                                        effectList.Add(effect);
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
                }

                // 장착된 장비를 셀렉티드에 자동으로 넣어주는 경우.
                // - 처음 옷장에 진입한 경우.
                // - 성별을 바꾼경우.
                if(isExist == false)
                {
                    // 액세서리, 이펙트를 제외한 장착중인 의상은 순서대로 선택목록에 넣기 ( 0=헤어, 1=상의, 2=하의, 3=신발 )
                    // But!! 이미 selectedItemList에 같은 유형의 아이템이 있다면 추가하지 않는다.
                    if ((selectedItemList.Count > (int)userItem.itemType || (userItem.itemType == ItemType.tightShirt && selectedItemList.Count > 1)) && userItem.itemType != ItemType.accessory 
                        && userItem.itemType != ItemType.glasses && userItem.itemType != ItemType.earing && userItem.itemType != ItemType.painting &&
                        userItem.itemType != ItemType.lip && userItem.itemType != ItemType.eye
                        && userItem.itemType != ItemType.effect)
                    {

                        if(userItem.gender != selGender && (userItem.itemType == ItemType.tightShirt || userItem.itemType == ItemType.shirt || userItem.itemType == ItemType.pants))
                        {

                        }
                        else
                        { 
                            if (userItem.itemType == ItemType.tightShirt)
                            {
                                selectedItemList.Insert(1, userItem);
                            }
                            else if(userItem.itemType == ItemType.shirt)
                            {
                                selectedItemList.Insert((int)userItem.itemType, userItem);
                            }
                            else
                            {
                                selectedItemList.Insert((int)userItem.itemType, userItem);
                            }
                        }
                    }
                    else
                    {
                        if (userItem.gender != selGender && (userItem.itemType == ItemType.tightShirt || userItem.itemType == ItemType.shirt || userItem.itemType == ItemType.pants))
                        {

                        }
                        else
                        {
                            if(isFirstEnt)
                                selectedItemList.Add(userItem); // 액세서리는 그냥 넣자 ...
                        }
                    }

                    //if (glassesImage.sprite != null)
                    //    glassesImage.gameObject.SetActive(true);
                    //else if (earingImage.sprite != null)
                    //    earingImage.gameObject.SetActive(true);
                    //else if (paintingImage.sprite != null)
                    //    paintingImage.gameObject.SetActive(true);
                }
            }

            foreach (UserItem tempNode in selectedItemList)
            {
                if (tempNode == userItem)
                {
                    if (node != null)
                        node.selectedBorder.SetActive(true);
                }
            }
        }
        isFirstEnt = false;
    }

    // 아이템 카드 선택할 경우 테두리 변경과 리스트 변경
    public bool ModifySelectedItemList(ItemCardNode cardNode)
    {
        bool isFind = false;

        string genderPath = "Male";
        if (selGender)
            genderPath = "Male";
        else
            genderPath = "Female";

        string bodyPath;

        for (int i = 0; i < selectedItemList.Count; i++)
        {
            // 이미 선택한 액세서리나 효과를 다시 눌렀을 때는 착용 해제하기
            if(selectedItemList[i] == cardNode.userItem && (int)cardNode.userItem.itemType > 10)
            {
                // 아이템 테두리 끄기
                cardNode.selectedBorder.SetActive(false);
                selectedItemList.RemoveAt(i);

                // 악세서리 및 효과 오브젝트 끄기
                if (cardNode.userItem.itemType == ItemType.glasses)
                {
                    glassesImage.sprite = null;
                    glassesImage.gameObject.SetActive(false);
                }
                else if (cardNode.userItem.itemType == ItemType.earing)
                {
                    earingImage.sprite = null;
                    earingImage.gameObject.SetActive(false);
                }
                else if (cardNode.userItem.itemType == ItemType.painting)
                {
                    paintingImage.sprite = null;
                    paintingImage.gameObject.SetActive(false);
                }
                else if (cardNode.userItem.itemType == ItemType.effect)
                {
                    for(int j = 0; j < effectList.Count; j++)
                    {
                        Addressables.ReleaseInstance(effectList[j]);
                        Destroy(effectList[j]);
                    }
                    effectList.Clear();
                }
                CheckChanges();
                return true;
            }
            else if (selectedItemList[i] == cardNode.userItem)
            {
                return true;
            }

            // 같은 종류의 아이템 찾기
            if (selectedItemList[i].itemType == cardNode.userItem.itemType ||
                ((int)selectedItemList[i].itemType == 1 && (int)cardNode.userItem.itemType == 4) ||
                ((int)selectedItemList[i].itemType == 4 && (int)cardNode.userItem.itemType == 1))
            {
                // 찾았다면 기존 선택된 아이템 테두리 끄기
                int cardCount = itemContent.childCount;

                for (int j = 0; j < cardCount; j++)
                {
                    ItemCardNode node = itemContent.GetChild(j).GetComponent<ItemCardNode>();
                    node.selectedBorder.SetActive(false);
                }

                // 선택한 아이템 테두리 켜기
                cardNode.selectedBorder.SetActive(true);
                isFind = true;

                // 리스트 변경
                selectedItemList[i] = cardNode.userItem;
            }
        }
        // 상체 설정
        bodyPath = "Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodyImage.sprite != null)
                Addressables.Release(bodyImage.sprite);
            bodyImage.sprite = spr.Result;
        };
        // 하체 설정
        bodyPath = "Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (legImage.sprite != null)
                Addressables.Release(legImage.sprite);
            legImage.sprite = spr.Result;
        };

        // 만약 착용중인 아이템이 없어서 리스트에서 카테고리를 찾지 못했다면 새로 추가하기
        if (!isFind)
        {
            selectedItemList.Add(cardNode.userItem);

            // 테두리 켜기
            cardNode.selectedBorder.SetActive(true);
        }

        CheckChanges();

        return false;
    }

    // 선택한 옷 중 변경사항 있을 경우 적용 버튼 활성화
    public void CheckChanges()
    {
        bool existChanges = false;

        // 캐릭터의 성별을 변경했다면...
        if (GlobalValue.userData.gender != selGender)
            existChanges = true;

        // 만약 선택한 아이템 목록중 장착중이지 않은 아이템이 있다면 적용 버튼 활성화
        foreach (UserItem node in selectedItemList)
        {
            if(!node.isEquip)
            {
                applyBtn.gameObject.SetActive(true);
                existChanges = true;
            }
        }

        // 혹은 장착중인 아이템이 선택목록에 없다면 적용 버튼 활성화
        foreach(UserItem node in GlobalValue.userItemList)
        {
            // 장착 중인 아이템이
            if (node.isEquip)
            {
                bool isExist = false;

                // 선택목록 중
                for (int i =0; i< selectedItemList.Count; i++)
                {
                    if(node.no == selectedItemList[i].no)
                    {
                        isExist = true;
                    }
                }

                for(int i =0; i < releasedItemList.Count; i++)
                {
                    if(node.no == releasedItemList[i])
                    {
                        isExist = true;
                    }
                }

                // 없다면
                if(isExist == false)
                {
                    existChanges = true;
                    applyBtn.gameObject.SetActive(true);
                }
            }
        }

        if (GlobalValue.userData.skinColor != skinColor || GlobalValue.userData.eyeColor != eyeColor || GlobalValue.userData.lipColor != lipColor)
        {
            applyBtn.gameObject.SetActive(true);
            existChanges = true;
        }

        if (existChanges == false)
            applyBtn.gameObject.SetActive(false);
    }

    public void PutOnCloth(Sprite sprite, ItemType type)
    {
        if (type == ItemType.hair)
        {
            hairImage.sprite = sprite;
        }
        else if (type == ItemType.shirt)
        {
            shirtImage.sprite = sprite;
            bodyRect.SetSiblingIndex(3);
        }
        else if (type == ItemType.pants)
        {
            pantsImage.sprite = sprite;
        }
        else if (type == ItemType.shoes)
        {
            shoesImage.sprite = sprite;
        }
        else if (type == ItemType.tightShirt)
        {
            shirtImage.sprite = sprite;
            bodyRect.SetSiblingIndex(2);
        }
        else if (type == ItemType.glasses)
        {
            glassesImage.sprite = sprite;
        }
        else if (type == ItemType.earing)
        {
            earingImage.sprite = sprite;
        }
        else if (type == ItemType.painting)
        {
            paintingImage.sprite = sprite;
        }
        else if(type == ItemType.eye)
        {
            eyeImage.sprite = sprite;
        }
        else if(type == ItemType.lip)
        {
            lipImage.sprite = sprite;
        }
    }

    public void PutOnEffect(string path)
    {
        for(int i =0; i < effectList.Count; i++)
        {
            Addressables.ReleaseInstance(effectList[i]);
            Destroy(effectList[i]);
        }
        effectList.Clear();

        GlobalValue globalValue = FindObjectOfType<GlobalValue>();
        foreach (AssetReferenceGameObject prefab in globalValue.effectUI_Front_Prefabs_Ref)
        {
            Addressables.LoadResourceLocationsAsync(prefab).Completed += (handle) =>
            {
                if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                for(int i =0; i< handle.Result.Count; i++)
                {
                    string key = handle.Result[i].PrimaryKey;

                    if(key.Contains(path + "_Front"))
                    {
                        Addressables.InstantiateAsync(key, effectFront).Completed += (obj) =>
                        {
                            if (obj.Status != AsyncOperationStatus.Succeeded) return;
                            GameObject effect = obj.Result;
                            EffectData effectData = effect.GetComponent<EffectData>();

                            if (effectData.slotType == EffectData.SlotType.Head)
                            {
                                effect.transform.parent = headImage.transform;
                            }
                            else if (effectData.slotType == EffectData.SlotType.Body)
                            {
                                effect.transform.parent = bodyImage.transform;
                            }
                            else if (effectData.slotType == EffectData.SlotType.Leg)
                            {
                                effect.transform.parent = legImage.transform;
                            }

                            Vector2 size = new Vector2(headImage.rectTransform.rect.width, headImage.rectTransform.rect.height);
                            float rate = size.x / 320.0f;
                            RectTransform rect = effect.GetComponent<RectTransform>();
                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                            effectList.Add(effect);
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
                if (handle.Status != AsyncOperationStatus.Succeeded) { Addressables.Release(handle); return; }
                for(int i =0; i< handle.Result.Count; i++)
                {
                    string key = handle.Result[i].PrimaryKey;

                    if (key.Contains(path + "_Back"))
                    {
                        Addressables.InstantiateAsync(key, effectBack).Completed += (obj) =>
                        {
                            if (obj.Status != AsyncOperationStatus.Succeeded) return;
                            GameObject effect = obj.Result;
                            EffectData effectData = effect.GetComponent<EffectData>();
                            effect.GetComponent<RectTransform>().sizeDelta = hairImage.rectTransform.sizeDelta;

                            if (effectData.slotType == EffectData.SlotType.Head)
                            {
                                effect.transform.parent = headImage.transform;
                            }
                            else if (effectData.slotType == EffectData.SlotType.Body)
                            {
                                effect.transform.parent = bodyImage.transform;
                            }
                            else if (effectData.slotType == EffectData.SlotType.Leg)
                            {
                                effect.transform.parent = legImage.transform;
                            }

                            Vector2 size = new Vector2(headImage.rectTransform.rect.width, headImage.rectTransform.rect.height);
                            float rate = size.x / 320.0f;
                            RectTransform rect = effect.GetComponent<RectTransform>();
                            rect.offsetMin = new Vector2(rect.offsetMin.x * rate, rect.offsetMin.y * rate);
                            rect.offsetMax = new Vector2(rect.offsetMax.x * rate, rect.offsetMax.y * rate);

                            effectList.Add(effect);
                        };
                        break;
                    }
                }
                Addressables.Release(handle);
            };
        }
    }

    // 유저 착용 의상 업데이트 하기 ( 현재 적용할 아이템 아이디 모두 가져오기 )
    public IEnumerator IUpdateEquipCloth(int[] itemId, List<int> released) // released는 현재 선택한 성별 반대쪽의 상의, 하의다. 전체 착용 해제하고 다시 착용하는 원리.
    {

        WWWForm form = new WWWForm();
        // 유저 Identity
        form.AddField("Input_userNo", GlobalValue.userData.no);
        form.AddField("Input_count", itemId.Length);
        form.AddField("Input_eyeColor", eyeColor);
        form.AddField("Input_lipColor", lipColor);
        form.AddField("Input_skinColor", skinColor);

        // false면 여자 -> 1
        if (selGender == false)
            form.AddField("Input_SelGender", 1);
        else // true면 남자 -> 0
            form.AddField("Input_SelGender", 0);

        for (int i =0; i<itemId.Length; i++)
        {
            string tempFieldStr = "Input_item_" + i;
            //Debug.Log(tempFieldStr + " = " + itemId[i]);
            form.AddField(tempFieldStr, itemId[i]);
        }

        form.AddField("Input_releaseCount", released.Count);
        // 해제할 아이템
        for(int i =0; i < released.Count; i++)
        {
            string tempFieldStr = "Input_released_" + i;
            form.AddField(tempFieldStr, released[i]);
        }

        // 유저 아이템 중 캐릭터 아이템의 isEquip을 모두 해제 (0)

        // 해당 아이템의 isEquip을 1로 설정

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateEquipClothUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                foreach (UserItem item in GlobalValue.userItemList)
                {
                    item.isEquip = false;
                }

                foreach (UserItem item in GlobalValue.userItemList)
                {
                    for(int i =0; i<itemId.Length; i++)
                    {
                        if (itemId[i] == item.no)
                            item.isEquip = true;
                    }

                    for(int i =0; i<releasedItemList.Count; i++)
                    {
                        if (releasedItemList[i] == item.no)
                            item.isEquip = true;
                    }
                }

                RefreshItemList();
                // 스프라이트 교체
                //GlobalValue.myCharName = spriteName;
                //GameObject.Find("GameManager").GetComponent<GameManager>().SetCharacterSprite();
                GlobalValue.userData.eyeColor = eyeColor;
                GlobalValue.userData.lipColor = lipColor;
                GlobalValue.userData.skinColor = skinColor;
                GlobalValue.userData.gender = selGender;
                FindObjectOfType<PlayerController>().SetAvatar();
            }
        }
    }
}
