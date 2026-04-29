using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using UnityEngine.Networking;
using SimpleJSON;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ClosetFriend : MonoBehaviour
{
    [Header("Card Node ScrollView")]
    public Transform cardContentTr;
    public GameObject cardNodePrefab;

    [Header("Select Node ScrollView")]
    public Transform selectContentTr;
    public GameObject selectNodePrefab;

    [Header("Friend Info View")]
    public GameObject infoViewPrefab;
    internal UIView infoView;

    [Header("ThemeScene")]
    public Transform themesContentTr;

    [Header("Page Move Buttons")]
    public UIButton prevBtn;
    public UIButton nextBtn;

    [Header("Page Indicator")]
    public GameObject pageIndicatorPrefab;
    public Sprite[] indicatorSprites;
    public Transform indicatorGroupTr;

    [Header("Friend Page Obj Prefab")]
    public GameObject friendPageObjPrefab;

    [Header("배치된 친구들 숫자 텍스트")]
    public TextMeshProUGUI assignedFriendNum;

    List<GameObject> friendPageObjList;
    List<Image> indicatorList;

    public int pagePerFriend = 8; // 페이지별 친구 카드 수

    [Header("책상 구매 관련 변수")]
    public TextMeshProUGUI deskPriceText;
    public GameObject[] deskCountGauge;
    public UIButton buyDeskBtn;
    public Sprite[] paymentSprs;
    public Image paymentImg;
    //public Transform contentTr;
    bool isNetworking = false;

    private void OnEnable()
    {
        // 상단 셀렉트노드 셋팅
        InitSelectNode();

        // 친구들 카드 셋팅
        InitFriendCardNode();

        // 책상 구매 가능한지 설정
        DeskInit();
    }

    private void Start()
    {
        InitializeThemeList();

        prevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShowPrevPage();
            GlobalValue.HapticVibration();
        });

        nextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShowNextPage();
            GlobalValue.HapticVibration();
        });

        buyDeskBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();
            StartCoroutine(IRequestBuyDesk());
        });
    }

    private void Update()
    {
        // 배치된 친구들 숫자 텍스트
        if (selectContentTr.childCount < GlobalValue.userData.deskCount-1)
        {
            assignedFriendNum.text = "<color=yellow>" + selectContentTr.childCount + "</color> / " + (GlobalValue.userData.deskCount-1).ToString("#,##0");
        }
        else if(selectContentTr.childCount == GlobalValue.userData.deskCount-1)
        {
            assignedFriendNum.text = "<color=green>" + selectContentTr.childCount + "</color> / " + (GlobalValue.userData.deskCount-1).ToString("#,##0");
        }
        else
            assignedFriendNum.text = "<color=red>" + selectContentTr.childCount + "</color> / " + (GlobalValue.userData.deskCount - 1).ToString("#,##0");


        if (isNetworking)
            buyDeskBtn.enabled = false;
        else
            buyDeskBtn.enabled = true;
    }

    void InitializeThemeList()
    {
        for(int i =0; i < GlobalValue.themeList.Count; i++)
        {
            int themeIdx = i;
            Addressables.InstantiateAsync("ThemeUI/UIView-" + GlobalValue.themeList[themeIdx].name + ".prefab", themesContentTr).Completed += (obj) =>
            {
                obj.Result.GetComponentInChildren<ThemeUI>().isCloset = false;
                ThemeRefresh();
                // 배치된 친구들 테마에 넣기
                if (themeIdx == GlobalValue.themeList.Count-1)
                    InitFriendAtClass();
            };
        }
    }

    public void DeskInit()
    {
        // ClosetFriend가 Enable 될 때마다 호출
        // 책상 구매시마다 호출

        // ---------------------------------------------------------------------            책상이 현재 몇 개이고 몇 개까지 구매 가능한지 알려주는 게이지
        for (int i = 0; i < deskCountGauge.Length; i++)
        {
            deskCountGauge[i].SetActive(false);
        }

        for (int i = 0; i < GlobalValue.userData.deskCount; i++)
        {
            deskCountGauge[i].SetActive(true);
        }

        // ---------------------------------------------------------------------            책상 가격 설정
        if (GlobalValue.userData.deskCount < 11)
        {
            int price = (1000 * GlobalValue.userData.deskCount );
            deskPriceText.text = price.ToString("#,##0");
            paymentImg.sprite = paymentSprs[0];

            if (GlobalValue.userData.talent < price)
            {
                buyDeskBtn.Interactable = false;
                deskPriceText.color = Color.red;
            }
            else
            {
                buyDeskBtn.Interactable = true;
                deskPriceText.color = Color.black;
            }
        }
        else
        {
            int price = (400 + ((GlobalValue.userData.deskCount - 11) * 100));
            deskPriceText.text = price.ToString("#,##0");
            paymentImg.sprite = paymentSprs[1];

            if (GlobalValue.userData.heart < price)
            {
                buyDeskBtn.Interactable = false;
                deskPriceText.color = Color.red;
            }
            else
            {
                buyDeskBtn.Interactable = true;
                deskPriceText.color = Color.black;
            }
        }

        //---------------------------------------------------------------------            책상구매 레벨 제한 걸기
        if (GlobalValue.userData.level >= GlobalValue.userData.deskCount * 10)
        {
            deskPriceText.color = Color.black;
            buyDeskBtn.Interactable = true;
        }
        else
        {
            deskPriceText.text = LocalizationTable.Get("friend.buy_condition_fmt", GlobalValue.userData.deskCount * 10);
            deskPriceText.color = Color.red;
            buyDeskBtn.Interactable = false;
        }

        //---------------------------------------------------------------------            Max 표기
        if (GlobalValue.userData.deskCount == 14)
        {
            deskPriceText.text = "Max";
            deskPriceText.color = Color.red;
            buyDeskBtn.Interactable = false;
        }

        //---------------------------------------------------------------------            
    }

    public void InitFriendCardNode()
    {
        // 기존에 있던 View 삭제
        int child = cardContentTr.childCount;
        for (int i = 0; i < child; i++)
        {
            Destroy(cardContentTr.GetChild(i).gameObject);
        }

        int childIndicator = indicatorGroupTr.childCount;
        for(int i =0; i< childIndicator; i++)
        {
            Destroy(indicatorGroupTr.GetChild(i).gameObject);
        }

        int spacing = 50;

        indicatorList = new List<Image>();

        friendPageObjList = new List<GameObject>();

        int userFriendCount = GlobalValue.userFriendList.Count;
        totalPage = userFriendCount / pagePerFriend;
        if ((userFriendCount % pagePerFriend) != 0)
            totalPage++;
        for (int i = 0; i < totalPage; i++)
        {
            GameObject nodeObj = Instantiate(friendPageObjPrefab, cardContentTr);
            friendPageObjList.Add(nodeObj);
            nodeObj.gameObject.SetActive(false);

            int index = 0; // 페이지 상품 수 (마지막 페이지는 상품수가 다를 수 있기 때문에)

            for (int j = 0; j < pagePerFriend; j++)
            {
                if (userFriendCount <= ((i * pagePerFriend) + j))
                    break;
                index++;
            }

            // 한 페이지에 할당된 수만큼 친구카드 정보 설정
            for(int j =0; j < index; j++)
            {
                FriendCardNode cardNode = Instantiate(cardNodePrefab, nodeObj.transform).GetComponent<FriendCardNode>();
                cardNode.userFriend = GlobalValue.userFriendList[(i * pagePerFriend) + j];

                string assetAddress = "Friend_Stand/" + GlobalValue.userFriendList[(i * pagePerFriend) + j].friend.path + ".png";

                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    cardNode.characterImg.sprite = spr.Result;
                };

                cardNode.nameText.text = GlobalValue.userFriendList[(i * pagePerFriend) + j].friend.name;
                cardNode.userFriend = GlobalValue.userFriendList[(i * pagePerFriend) + j];
                if (GlobalValue.userFriendList[(i * pagePerFriend) + j].deskIndex > 1)
                {
                    cardNode.selectBorder.SetActive(true);
                }
            }

            // 짝수의 경우
            if (totalPage % 2 == 0)
            {
                int pos = (spacing / 2) - ((totalPage / 2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(pageIndicatorPrefab,indicatorGroupTr).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
            // 홀수의 경우
            else
            {
                int pos = ((totalPage - 1) / (-2) * spacing) + (spacing * i);

                RectTransform rect = Instantiate(pageIndicatorPrefab, indicatorGroupTr).GetComponent<RectTransform>();
                rect.localPosition = new Vector2(pos, 0);
                indicatorList.Add(rect.GetComponent<Image>());
                if (i == 0)
                    rect.GetComponent<Image>().sprite = indicatorSprites[1];
            }
        }

        if (friendPageObjList.Count > 0)
            friendPageObjList[currentPage].gameObject.SetActive(true);

        if (currentPage == 0)
            prevBtn.gameObject.SetActive(false);
        else
            prevBtn.gameObject.SetActive(true);

        if (currentPage >= totalPage - 1)
            nextBtn.gameObject.SetActive(false);
        else
            nextBtn.gameObject.SetActive(true);
    }

    internal List<AsyncOperationHandle<Sprite>> sitFriendSpr = new List<AsyncOperationHandle<Sprite>>();
    void InitFriendAtClass()
    {
        int childCount = themesContentTr.childCount;
        Debug.LogWarning(childCount);

        for (int i = 0; i < childCount; i++)
        {
            // themeUI 얻어오기
            ThemeUI themeUI = themesContentTr.GetChild(i).GetComponentInChildren<ThemeUI>();
            themeUI.InitTheme();
            if (themesContentTr.GetChild(i).gameObject.activeSelf == true) // 현재 적용중인 테마라면...
            {
                if (themeUI != null)
                {

                    // 기존 학생 제거
                    int deskIndex = themeUI.deskGroup.childCount;
                    
                    for (int j = 0; j < sitFriendSpr.Count; j++)
                    {
                        Addressables.Release(sitFriendSpr[j]);
                    }
                    sitFriendSpr.Clear();
                    for (int j = 0; j < deskIndex; j++)
                    {
                        Transform prevFriend = themeUI.deskGroup.GetChild(j).Find("friend");
                        if (prevFriend != null)
                            Destroy(prevFriend.gameObject);
                    }

                    // DeskIndex가 1보다 큰 학생들 배치하기
                    for(int j = 0; j < GlobalValue.userFriendList.Count; j++)
                    {
                        if(GlobalValue.userFriendList[j].deskIndex > 1)
                        {
                            int targetIndex = GlobalValue.userFriendList[j].deskIndex;
                            Transform targetDesk = themeUI.deskGroup.GetChild(targetIndex - 1);
                            if (targetDesk != null)
                            {
                                GameObject friendObj = new GameObject("friend");
                                RectTransform rect = friendObj.AddComponent<RectTransform>();
                                Image img = friendObj.AddComponent<Image>();
                                friendObj.transform.parent = targetDesk;
                                rect.anchoredPosition = new Vector2(themeUI.friendPosX, themeUI.friendPosY);
                                rect.localScale = new Vector2(themeUI.friendScaleX, themeUI.friendScaleY);

                                string assetAddress = "Friend_Sit/" + GlobalValue.userFriendList[j].friend.path + "_S1.png";
                                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                                {
                                    img.sprite = spr.Result;
                                    sitFriendSpr.Add(spr);
                                };

                                img.SetNativeSize();
                            }
                        }
                    }
                }
            }
        }
    }


    internal List<AsyncOperationHandle<Sprite>> opSelectNode = new List<AsyncOperationHandle<Sprite>>();

    public void InitSelectNode()
    {
        // 기존 셀렉 노드 지우기
        int childCount = selectContentTr.childCount;

        for (int i = 0; i < opSelectNode.Count; i++)
        {
            Addressables.Release(opSelectNode[i]);
        }
        opSelectNode.Clear();
        for (int i =0; i<childCount; i++)
        {
            Destroy(selectContentTr.GetChild(i).gameObject);
        }

        for(int i =0; i< GlobalValue.userFriendList.Count; i++)
        {
            if (GlobalValue.userFriendList[i].deskIndex > 1)
            {
                FriendSelectNode selectNode = Instantiate(selectNodePrefab, selectContentTr).GetComponent<FriendSelectNode>();
                selectNode.userFriend = GlobalValue.userFriendList[i];

                string assetAddress = "Friend_Sit/" + GlobalValue.userFriendList[i].friend.path + "_S1.png";
                Addressables.LoadAssetAsync<Sprite>(assetAddress).Completed += (spr) =>
                {
                    selectNode.friendSelectImg.sprite = spr.Result;
                    opSelectNode.Add(spr);
                };
            }
        }
    }

    int currentPage = 0;
    int totalPage = -1;

    void ShowPrevPage()
    {
        if (currentPage > 0)
            currentPage--;
        else
            return;

        friendPageObjList[currentPage + 1].SetActive(false);
        friendPageObjList[currentPage].SetActive(true);

        indicatorList[currentPage + 1].sprite = indicatorSprites[0];
        indicatorList[currentPage].sprite = indicatorSprites[1];

        if (currentPage == 0)
            prevBtn.gameObject.SetActive(false);

        nextBtn.gameObject.SetActive(true);
    }

    void ShowNextPage()
    {
        if (currentPage < totalPage-1)
            currentPage++;
        else
            return;

        friendPageObjList[currentPage - 1].SetActive(false);
        friendPageObjList[currentPage].SetActive(true);

        indicatorList[currentPage - 1].sprite = indicatorSprites[0];
        indicatorList[currentPage].sprite = indicatorSprites[1];

        if (currentPage == totalPage - 1)
            nextBtn.gameObject.SetActive(false);

        prevBtn.gameObject.SetActive(true);
    }

    IEnumerator IRequestBuyDesk()
    {
        if (isNetworking == true)
            yield break;

        int deskCount = GlobalValue.userData.deskCount;
        int price = 0;
        int payment = -1;

        if (deskCount < 11)
        {
            price = (1000 * deskCount);
            payment = 0;
        }
        else
        {
            price = (400 + ((deskCount - 11) * 100));
            payment = 1;
        }

        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Price", price);
        form.AddField("Input_Payment", payment);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.RequestBuyDeskUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                StartCoroutine(IGetUserData());
                
            }
            else
                isNetworking = true;
        }
        else
            isNetworking = true;
    }

    IEnumerator IGetUserData()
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
                var N = JSON.Parse(sz);

                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.deskCount = N["data"]["deskCount"];
                isNetworking = false;
            }
            else
                isNetworking = false;

            // 재화, 레벨, 경험치 새로고침
            Closet closet = FindObjectOfType<Closet>();
            closet.talentText.text = GlobalValue.userData.talent.ToString("#,##0");
            closet.heartText.text = GlobalValue.userData.heart.ToString("#,##0");
            GlobalValue.NotifyCurrencyUpdated();
            //ThemeUpgradeInit();
            //DeskInit();
            ThemeRefresh();
            FindObjectOfType<ThemeDirector>().InitDesk();
            DeskInit();
        }
        else
        {
            isNetworking = false;
        }
    }

    void ThemeRefresh()
    {
        int childCount = themesContentTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            ThemeUI themeUI = themesContentTr.GetChild(i).GetComponentInChildren<ThemeUI>();
            themeUI.InitTheme();
        }
    }
}
