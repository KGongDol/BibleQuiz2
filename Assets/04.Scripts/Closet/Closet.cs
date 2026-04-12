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
    public UIButton applyBtn; // �� �ٲ۰� �����ϴ� ��ư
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

    [Header("��ü ��ư ��������Ʈ")]
    public Sprite[] changeButtonSprites;

    [Header("Dummy �� Image")]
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

    [Header("�Ǻ� Image")]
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

    [Header("���� ����")]
    public TextMeshProUGUI nickName;
    public Image expGague;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI heartText;
    public TextMeshProUGUI talentText;
    public TextMeshProUGUI commuText;

    [Header("������ �̹���")]
    public Image headSkinImg;
    public Image bodySkinImg;

    public Image hairProfileImg;
    public Image shirtProfileImg;
    public Image glassesProfileImg;
    public Image earingProfileImg;
    public Image paintingProfileImg;

    public Image eyeProfileImg;
    public Image lipProfileImg;

    // �Ǻλ�
    int skinColor = 1;
    // ȫä��
    int eyeColor = 1;
    // �Լ���
    int lipColor = 1;

    [Header("��Ÿ")]
    public GameObject characterCardPrefab;
    public RectTransform itemContent;

    // Dummy�� ������ ������ ���� �Ÿ����ϱ�
    public RectTransform clothViewBackRect; // �Ƿ� ����Ʈ ����� Rect
    public RectTransform skinColorListRect; // �Ǻμ��� ��ũ���� Rect
    public RectTransform dummyTr;
    internal List<UserItem> selectedItemList = new List<UserItem>();
    internal List<int> releasedItemList = new List<int>();  // �ٸ� ������ ����, ���Ǵ� ���� �״�� �����ϱ�.

    bool isFirstEnt = true; // Closet ��������

    ItemType selType = ItemType.hair;

    public Doozy.Engine.Nody.GraphController closetGraphCtrl;

    public GameAbilityText abt;

    bool selGender = GlobalValue.userData.gender; // ������ �ǻ� ���� (true�� ����, false�� ����) ó�� ���۽ÿ��� ������ �ǻ���

    List<GameObject> effectList = new List<GameObject>();

    private void OnEnable()
    {
        DummySizeInit();

        selGender = GlobalValue.userData.gender; // ������ �ǻ� ���� (true�� ����, false�� ����) ó�� ���۽ÿ��� ������ �ǻ���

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

        // ���Խ� ��������
        skinColor = GlobalValue.userData.skinColor;
        ChangeSkinColor(GlobalValue.userData.skinColor, selGender);

        eyeColor = GlobalValue.userData.eyeColor;
        ChangeEyeColor(eyeColor);

        lipColor = GlobalValue.userData.lipColor;
        ChangeLipColor(lipColor);

        closetGraphCtrl.GoToNodeByName("Item");

        if(!GlobalValue.userData.removeAd)
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    // ���Ǹ� �����ϰ� ���� ī�װ����� �Ѿ�µ� ���� �̸����Ⱑ ��ҵǴ� ���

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

        #region ��ư ����Լ�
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

            // selGender�� �ƹ�Ÿ �����ϱ�.
            // ���ǿ� ���Ǵ� ���� �������� �ƴ� ������ �������� �������� �ѱ��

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

    // ȭ�� ũ�⿡ ���߾� ���� ������ ����
    void DummySizeInit()
    {
        // �ϴ��� �Ƿ���� ����� ������κ��� �Ǻ� ���򸮽�Ʈ �ϴܱ����� �Ÿ�
        //float factor = Screen.height / 1920; // MasterCanvas�� CanvasScaler Ref Resolution ���ذ��� FHD �̹Ƿ� ���� �ػ󵵿� �°� ������� ����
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

    #region ī�װ��� ��ư �׷� ��������Ʈ ����ġ �Լ���
    // �Ǻ� ���� ��ư �׷��� ��������Ʈ ����ġ.
    void SkinColorBtnsSpriteSwitch(ItemType itemType)
    {
        // Skin Color Set
        if (itemType == ItemType.hair)
        {
            // ��ư ǥ�� On/Off
            skinColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // ���� ǥ�� On/Off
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
            // ��ư ǥ�� On/Off
            eyeColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // ���� ǥ�� On/Off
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
            // ��ư ǥ�� On/Off
            lipColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // ���� ǥ�� On/Off
            lipColorImg.sprite = lipSprs[1];
        }
        else
        {
            lipColorBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);
            lipColorImg.sprite = lipSprs[0];
        }
    }

    // �Ƿ� ī�װ��� ��ư �׷��� ��������Ʈ�� ����ġ�ϱ�.
    void BtnsSpriteSwitch(ItemType itemType)
    {
        if(itemType == ItemType.eye)
        {
            // ��ư ǥ�� On/Off
            eyeBtnImg.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);

            // ���� ǥ�� On/Off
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

    #region �Ǻ�/��/�Լ� ���� ���� �Լ�
    void ChangeSkinColor(int skinColor, bool gender)
    {
        string genderPath = "Male";
        string bodyPath;

        if (gender == true)
        {
            // �����ϰ��
            genderPath = "Male";
        }
        else
            genderPath = "Female";

        // �Ӹ� ����
        bodyPath = "Skin/Stand/Head/Head_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (headImage.sprite != null)
                Addressables.Release(headImage.sprite);
            headImage.sprite = spr.Result;
        };

        // ��ü ����
        bodyPath = "Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodyImage.sprite != null)
                Addressables.Release(bodyImage.sprite);
            bodyImage.sprite = spr.Result;
        };

        // ��ü ����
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
        // �κ��丮 �ʱ�ȭ
        for(int i =0; i < child; i++)
        {
            Destroy(itemContent.GetChild(i).gameObject);
        }

        for (int i =0; i < GlobalValue.userItemList.Count; i++)
        {
            UserItem userItem = GlobalValue.userItemList[i];

            ItemCardNode node = null;

            // ������ ī��� ������ ī�װ����� ��ġ�� ����...
            if (userItem.itemType == selType || (selType == ItemType.shirt && userItem.itemType == ItemType.tightShirt)) // ���⼭�� �Ǽ��縮 ����
            {
                // ���ǿ� ������ ��쿡��...
                if(selType == ItemType.shirt || selType == ItemType.pants)
                {
                    // ������ �����Ͽ� �ν��Ͻ�
                    if (GlobalValue.userItemList[i].gender == selGender)
                    {
                        // ������ ī�� �ν��Ͻ�
                        node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();
                        node.userItem = userItem;
                    }
                }
                else // �������� ��� ������ �������� �ʰ� �ν��Ͻ�
                {
                    // ������ ī�� �ν��Ͻ� (����Ʈ�� ���⿡ ����)
                    node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();

                    node.userItem = userItem;
                }

                // ���� ����
                if(node != null)
                {
                    if(node.userItem.isEquip)
                        node.equipmentText.gameObject.SetActive(true);
                    else if(!node.userItem.isEquip)
                        node.equipmentText.gameObject.SetActive(false);
                }
            }

            // �Ǽ����� ����
            if (selType == ItemType.accessory && ((int)userItem.itemType > 10 && (int)userItem.itemType < 20))
            {
                // ������ ī�� �ν��Ͻ�
                node = Instantiate(characterCardPrefab, itemContent).GetComponent<ItemCardNode>();
                node.userItem = userItem;

                // ���� ����
                if (node.userItem.isEquip)
                    node.equipmentText.gameObject.SetActive(true);
                else
                    node.equipmentText.gameObject.SetActive(false);
            }

            Item matchingItem = new Item();

            // ���������ۿ� �ش��ϴ� "������ ����" ã��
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

            // ���ҽ� ������ ��� ���ϱ�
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

            // ��������Ʈ ���ҽ� ��������
            string itemPath = GlobalValue.charStandPath + typePath + matchingItem.path;

            if(matchingItem.itemType == ItemType.eye)
            {
                itemPath += "_" + eyeColor;
            }
            else if ( matchingItem.itemType == ItemType.lip)
            {
                itemPath += "_" + lipColor;
            }

            // ������ ī��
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
                    // ����Ʈ�� ���
                    GlobalValue globalValue = FindObjectOfType<GlobalValue>();
                    node.itemImage.gameObject.SetActive(false); // ���� �̹��� ����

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

            // �԰��ִ� ������ �ƹ�Ÿ ����
            // But!! �̹� selectedItemList�� ���� ������ �������� �ִٸ� �߰����� �ʴ´�.
            if (userItem.isEquip)
            {
                bool isDo = true;    // ����Ƽ�忡 �̹� ���� ������ �׸��� �ִ���
                bool isExist = false; // ����Ƽ�忡 �̹� �ش� �׸��� �ִ���

                // �̹� ���� �����ε� �ٸ� �������� ���õǾ� �ִ��� �˻�
                for (int j =0; j<selectedItemList.Count; j++)
                {
                    if(selectedItemList[j].itemType == userItem.itemType || (selectedItemList[j].itemType == ItemType.shirt && userItem.itemType == ItemType.tightShirt)
                        || (selectedItemList[j].itemType == ItemType.tightShirt && userItem.itemType == ItemType.shirt))
                    {
                        if(userItem.no != selectedItemList[j].no)
                        {
                            isDo = false; // false��� �ƹ�Ÿ�� �� ���������� �ٲ��ְų� ���õƴٴ� �׵θ� ǥ�ø� ���ѵ� �ȴ�.
                        }

                        isExist = true;
                    }
                }

                if (tempImg != null || matchingItem.itemType == ItemType.effect)
                {
                    // ���ǿ� ������ ��� ���� �����ؼ� �Ա�.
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
                        // �ٸ� ������ ���� ���Ǵ� ������ �����ϱ� ����.
                        else if(selGender != userItem.gender)
                        {
                            releasedItemList.Add(userItem.no);
                        }

                        // Ÿ��Ʈ ������ �������� ���� �ö�;� ��.
                        if (userItem.itemType == ItemType.tightShirt && userItem.isEquip && selGender == userItem.gender && isDo)
                        {
                            bodyRect.SetSiblingIndex(2);
                        }

                        // �׳� ������ �������� �Ʒ��� �������� ��.
                        if (userItem.itemType == ItemType.shirt && userItem.isEquip && selGender == userItem.gender && isDo)
                        {
                            bodyRect.SetSiblingIndex(3);
                        }
                    }
                    else
                    { 
                        // ������ ��� ��忡 ��������Ʈ �ֱ�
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

                // ������ ��� ����Ƽ�忡 �ڵ����� �־��ִ� ���.
                // - ó�� ���忡 ������ ���.
                // - ������ �ٲ۰��.
                if(isExist == false)
                {
                    // �׼�����, ����Ʈ�� ������ �������� �ǻ��� ������� ���ø�Ͽ� �ֱ� ( 0=���, 1=����, 2=����, 3=�Ź� )
                    // But!! �̹� selectedItemList�� ���� ������ �������� �ִٸ� �߰����� �ʴ´�.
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
                                selectedItemList.Add(userItem); // �׼������� �׳� ���� ...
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

    // ������ ī�� ������ ��� �׵θ� ����� ����Ʈ ����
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
            // �̹� ������ �׼������� ȿ���� �ٽ� ������ ���� ���� �����ϱ�
            if(selectedItemList[i] == cardNode.userItem && (int)cardNode.userItem.itemType > 10)
            {
                // ������ �׵θ� ����
                cardNode.selectedBorder.SetActive(false);
                selectedItemList.RemoveAt(i);

                // �Ǽ����� �� ȿ�� ������Ʈ ����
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

            // ���� ������ ������ ã��
            if (selectedItemList[i].itemType == cardNode.userItem.itemType ||
                ((int)selectedItemList[i].itemType == 1 && (int)cardNode.userItem.itemType == 4) ||
                ((int)selectedItemList[i].itemType == 4 && (int)cardNode.userItem.itemType == 1))
            {
                // ã�Ҵٸ� ���� ���õ� ������ �׵θ� ����
                int cardCount = itemContent.childCount;

                for (int j = 0; j < cardCount; j++)
                {
                    ItemCardNode node = itemContent.GetChild(j).GetComponent<ItemCardNode>();
                    node.selectedBorder.SetActive(false);
                }

                // ������ ������ �׵θ� �ѱ�
                cardNode.selectedBorder.SetActive(true);
                isFind = true;

                // ����Ʈ ����
                selectedItemList[i] = cardNode.userItem;
            }
        }
        // ��ü ����
        bodyPath = "Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (bodyImage.sprite != null)
                Addressables.Release(bodyImage.sprite);
            bodyImage.sprite = spr.Result;
        };
        // ��ü ����
        bodyPath = "Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png";
        Addressables.LoadAssetAsync<Sprite>(bodyPath).Completed += (spr) =>
        {
            if (spr.Status != AsyncOperationStatus.Succeeded) return;
            if (legImage.sprite != null)
                Addressables.Release(legImage.sprite);
            legImage.sprite = spr.Result;
        };

        // ���� �������� �������� ��� ����Ʈ���� ī�װ����� ã�� ���ߴٸ� ���� �߰��ϱ�
        if (!isFind)
        {
            selectedItemList.Add(cardNode.userItem);

            // �׵θ� �ѱ�
            cardNode.selectedBorder.SetActive(true);
        }

        CheckChanges();

        return false;
    }

    // ������ �� �� ������� ���� ��� ���� ��ư Ȱ��ȭ
    public void CheckChanges()
    {
        bool existChanges = false;

        // ĳ������ ������ �����ߴٸ�...
        if (GlobalValue.userData.gender != selGender)
            existChanges = true;

        // ���� ������ ������ ����� ���������� ���� �������� �ִٸ� ���� ��ư Ȱ��ȭ
        foreach (UserItem node in selectedItemList)
        {
            if(!node.isEquip)
            {
                applyBtn.gameObject.SetActive(true);
                existChanges = true;
            }
        }

        // Ȥ�� �������� �������� ���ø�Ͽ� ���ٸ� ���� ��ư Ȱ��ȭ
        foreach(UserItem node in GlobalValue.userItemList)
        {
            // ���� ���� ��������
            if (node.isEquip)
            {
                bool isExist = false;

                // ���ø�� ��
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

                // ���ٸ�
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

    // ���� ���� �ǻ� ������Ʈ �ϱ� ( ���� ������ ������ ���̵� ��� �������� )
    public IEnumerator IUpdateEquipCloth(int[] itemId, List<int> released) // released�� ���� ������ ���� �ݴ����� ����, ���Ǵ�. ��ü ���� �����ϰ� �ٽ� �����ϴ� ����.
    {

        WWWForm form = new WWWForm();
        // ���� Identity
        form.AddField("Input_userNo", GlobalValue.userData.no);
        form.AddField("Input_count", itemId.Length);
        form.AddField("Input_eyeColor", eyeColor);
        form.AddField("Input_lipColor", lipColor);
        form.AddField("Input_skinColor", skinColor);

        // false�� ���� -> 1
        if (selGender == false)
            form.AddField("Input_SelGender", 1);
        else // true�� ���� -> 0
            form.AddField("Input_SelGender", 0);

        for (int i =0; i<itemId.Length; i++)
        {
            string tempFieldStr = "Input_item_" + i;
            //Debug.Log(tempFieldStr + " = " + itemId[i]);
            form.AddField(tempFieldStr, itemId[i]);
        }

        form.AddField("Input_releaseCount", released.Count);
        // ������ ������
        for(int i =0; i < released.Count; i++)
        {
            string tempFieldStr = "Input_released_" + i;
            form.AddField(tempFieldStr, released[i]);
        }

        // ���� ������ �� ĳ���� �������� isEquip�� ��� ���� (0)

        // �ش� �������� isEquip�� 1�� ����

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
                // ��������Ʈ ��ü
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
