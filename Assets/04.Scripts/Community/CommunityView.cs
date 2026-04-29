using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;

public class CommunityView : MonoBehaviour
{
    [Header("Mark Sprite Params")]
    public Sprite[] markSprite;

    [Header("View Params")]
    public UIView searchView;
    public UIView myCommunityView;

    [Header("View Buttons")]
    public UIButton findBtn;
    public UIButton myCommuBtn;

    [Header("SearchView Params")]
    public UIButton createBtn;
    public GameObject commuPrefab;
    public Transform commuContentTr;
    public UIButton prevBtn;
    public UIButton nextBtn;
    public UIButton myApplyListBtn;
    public UIButton resetBtn;
    public RectTransform commuFindSV; // 공동체 찾기 스크롤뷰

    //SearchCommunity
    public UIButton searchBtn;

    [Header("SearchView Filter Params")]
    public UIButton memberFilterBtn;
    public TextMeshProUGUI memberFilterText;

    public UIButton conditionFilterBtn;
    public TextMeshProUGUI conditionFilterText;

    public UIButton typeFilterBtn;
    public TextMeshProUGUI typeFilterText;

    public UIButton levelSortBtn;
    public UIButton scoreSortBtn;

    [Header("FilterSprites")]
    public Sprite[] filterSprs;

    [Header("FooterButtonSprites")]
    public Sprite[] footerBtnSprs;

    // Filter
    // (조건 교차 가능)
    // 1. 인원수 ( None Full <-> All )
    // 2. 조건   ( 바로가입가능 <-> 전체 )
    // 3. 타입   ( 전체 <-> 각 타입별 )
    bool isMaxFilter = true; // true면 가능인원 공동체만 false면 꽉찬 공동체도 보여줌
    bool isConditionFilter = true; // true면 전체, false면 바로가입가능만
    CommuType commuTypeFilter = CommuType.Total;

    // Sort
    // 4. 레벨
    // 5. 점수 (순위)
    bool isLevelASC = true;
    bool isScoreASC = true;

    internal string searchRecord = "";

    int totalPage = 0;
    int curPage = 0;

    int pagePerCount = 15;

    private void OnEnable()
    {
        if (GlobalValue.userData.churchNo > 1)
            myCommuBtn.Interactable = true;
        else
            myCommuBtn.Interactable = false;

        if (!GlobalValue.userData.removeAd)
#if !UNITY_IOS
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, GoogleAdmob.bannerHeight);
#else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
#endif
        else
            transform.Find("Background").GetComponent<RectTransform>().offsetMin = new Vector2(0, 0);
    }

    void Start()
    {
        ResizeScrollView(commuFindSV);

        if (GlobalValue.userData.churchNo > 1)
        {
            myCommuBtn.GetComponent<Image>().sprite = footerBtnSprs[1];
            myCommuBtn.TextMeshProLabel.color = Color.white;

            findBtn.GetComponent<Image>().sprite = footerBtnSprs[0];
            findBtn.TextMeshProLabel.color = new Color(40 / 255f, 44 / 255f, 60 / 255f);

            myCommunityView.Show();
            searchView.Hide();
        }
        else
        {
            myCommuBtn.GetComponent<Image>().sprite = footerBtnSprs[0];
            myCommuBtn.TextMeshProLabel.color = new Color(40 / 255f, 44 / 255f, 60 / 255f);

            findBtn.GetComponent<Image>().sprite = footerBtnSprs[1];
            findBtn.TextMeshProLabel.color = Color.white;

            myCommunityView.Hide();
            searchView.Show();
        }

        myApplyListBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(IGetApplyList());
        });

        createBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CreateCommunityPopup");
            if(popup !=null)
            {
                popup.Show();
            }
        });

        searchBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("SearchCommunity");
            if(popup != null)
            {
                popup.Show();

                popup.GetComponent<SearchCommunity>().realText.text = searchRecord;
            }
        });

        memberFilterBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // true면 꽉찬 공동체는 스킵, 아니면 다 보여줌
            isMaxFilter = !isMaxFilter;

            if(isMaxFilter)
            {
                memberFilterText.text = LocalizationTable.Get("community.filter.joinable");
                memberFilterBtn.GetComponent<Image>().sprite = filterSprs[1];
            }
            else
            {
                memberFilterText.text = LocalizationTable.Get("community.filter.all");
                memberFilterBtn.GetComponent<Image>().sprite = filterSprs[0];
            }

            PageSet();
        });

        conditionFilterBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            isConditionFilter = !isConditionFilter;

            if (isConditionFilter)
            {
                conditionFilterText.text = LocalizationTable.Get("community.filter.all");
                conditionFilterBtn.GetComponent<Image>().sprite = filterSprs[0];
            }
            else
            {
                conditionFilterText.text = LocalizationTable.Get("community.join.immediate");
                conditionFilterBtn.GetComponent<Image>().sprite = filterSprs[1];
            }
            PageSet();
        });

        typeFilterBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            commuTypeFilter++;
            if (commuTypeFilter > CommuType.Total)
                commuTypeFilter = 0;

            typeFilterText.text = ((CommuTypeKor)commuTypeFilter).ToString();

            if(commuTypeFilter == CommuType.Total)
                typeFilterBtn.GetComponent<Image>().sprite = filterSprs[0];
            else
            {
                int randIdx = Random.Range(1, filterSprs.Length);
                typeFilterBtn.GetComponent<Image>().sprite = filterSprs[randIdx];
            }

            PageSet();
        });

        levelSortBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            isLevelASC = !isLevelASC;

            if (isLevelASC)
            {
                GlobalValue.communityList.Sort(CompLevelDESC);
                levelSortBtn.GetComponent<Image>().sprite = filterSprs[0];
                levelSortBtn.TextMeshProLabel.text = LocalizationTable.Get("game.rank.sort_level");
            }
            else
            {
                GlobalValue.communityList.Sort(CompLevelASC);
                levelSortBtn.GetComponent<Image>().sprite = filterSprs[1];
                levelSortBtn.TextMeshProLabel.text = LocalizationTable.Get("game.rank.sort_level_asc");
            }

            PageSet();
        });

        scoreSortBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            isScoreASC = !isScoreASC;

            if (isScoreASC)
            {
                GlobalValue.communityList.Sort(CompScoreDESC);
                scoreSortBtn.GetComponent<Image>().sprite = filterSprs[0];
                scoreSortBtn.TextMeshProLabel.text = LocalizationTable.Get("game.rank.sort_score");
            }
            else
            {
                GlobalValue.communityList.Sort(CompScoreASC);
                scoreSortBtn.GetComponent<Image>().sprite = filterSprs[1];
                scoreSortBtn.TextMeshProLabel.text = LocalizationTable.Get("game.rank.sort_score_asc");
            } 

            PageSet();
        });

        prevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            PrevPage();
        });

        nextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            NextPage();
        });

        findBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            searchView.Show();
            myCommunityView.Hide();

            myCommuBtn.GetComponent<Image>().sprite = footerBtnSprs[0];
            myCommuBtn.TextMeshProLabel.color = new Color(40 / 255f, 44 / 255f, 60 / 255f);

            findBtn.GetComponent<Image>().sprite = footerBtnSprs[1];
            findBtn.TextMeshProLabel.color = Color.white;
        });

        myCommuBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            searchView.Hide();
            myCommunityView.Show();

            myCommuBtn.GetComponent<Image>().sprite = footerBtnSprs[1];
            myCommuBtn.TextMeshProLabel.color = Color.white;

            findBtn.GetComponent<Image>().sprite = footerBtnSprs[0];
            findBtn.TextMeshProLabel.color = new Color(40 / 255f, 44 / 255f, 60 / 255f);
        });

        resetBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            isMaxFilter = true;

            isConditionFilter = true;
            conditionFilterText.text = LocalizationTable.Get("community.filter.all");

            searchRecord = "";
            searchBtn.TextMeshProLabel.text = LocalizationTable.Get("community.name_label");
            searchBtn.TextMeshProLabel.color = Color.gray;

            commuTypeFilter = CommuType.Total;
            PageSet();
        });

        PageSet();
    }

    void ResizeScrollView(RectTransform rect) // 랭킹 스크롤뷰의 사이즈를 조절
    {
        float canvasHeight = GameObject.Find("MasterCanvas").GetComponent<RectTransform>().sizeDelta.y;
        // 바닥부터 기준점까지가 전체 높이에서 몇 퍼센트를 차지하는지??
        // 240 ~ 1000
        // 1920 기준에서 960
        float height = canvasHeight * 0.55f;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
    }

    IEnumerator IGetApplyList()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetApplyListUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                UIPopup popup = UIPopup.GetPopup("ApplyListPopup");
                if(popup != null)
                {
                    ApplyList list = popup.GetComponent<ApplyList>();

                    foreach (var n in N["data"])
                    {
                        Apply apply = new Apply();
                        apply.no = n.Value["apply_communityid"];
                        apply.applicant = n.Value["apply_applicant"];
                        apply.nickname = n.Value["apply_nickname"];
                        apply.introduce = n.Value["apply_introduce"];

                        list.myApplyList.Add(apply);
                    }

                    popup.Show();
                }
            }
        }
    }

    public void SearchCommunity(string commuName)
    {
        searchRecord = commuName;

        int childCount = commuContentTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(commuContentTr.GetChild(i).gameObject);
        }

        if (string.IsNullOrWhiteSpace(commuName))
        {
            InitCommunityList(0);
            return;
        }

        int index = 1;
        for (int i = 0; i < GlobalValue.communityList.Count; i++)
        {
            if (GlobalValue.communityList[i].name.Contains(commuName))
            {
                Community community = GlobalValue.communityList[i];

                CommunityNode node = Instantiate(commuPrefab, commuContentTr).GetComponent<CommunityNode>();
                node.noTxt.text = index.ToString();
                node.nameTxt.text = community.name;
                node.typeTxt.text = community.commuTypeKor.ToString();
                if (community.condition)
                    node.conditionTxt.text = LocalizationTable.Get("community.join.immediate");
                else
                    node.conditionTxt.text = LocalizationTable.Get("community.join.approval");

                if (community.curMember == community.maxMember)
                    node.memberTxt.color = Color.red;

                node.memberTxt.text = community.curMember + " / " + community.maxMember;
                node.totalScoreTxt.text = community.totalScore.ToString("#,##0") + " 점";
                node.levelTxt.text = "Lv " + community.level;
                node.community = community;
                node.logoImg.sprite = markSprite[community.mark];
                index++;
            }
        }
    }

    List<Community> filterList = new List<Community>();

    public void PageSet(string commuName = null)
    {
        int totalCount = 0;
        filterList.Clear();
        for (int i = 0; i < GlobalValue.communityList.Count; i++)
        {
            bool isSkip = false;
            Community community = GlobalValue.communityList[i];

            if (community.no == 1)
                isSkip = true;

            if (!string.IsNullOrWhiteSpace(commuName))
            {
                searchRecord = commuName;
                searchBtn.TextMeshProLabel.text = searchRecord;
                searchBtn.TextMeshProLabel.color = Color.black;
                if (!community.name.Contains(commuName))
                {
                    continue;
                }
            }
            else
            {
                searchBtn.TextMeshProLabel.color = Color.gray;
                // 인원 필터
                if (isMaxFilter)
                {
                    if (community.curMember == community.maxMember)
                        isSkip = true;
                }

                // 가입조건 필터
                if (!isConditionFilter)
                {
                    if (!community.condition)
                        isSkip = true;
                }

                // 타입필터
                if (commuTypeFilter != CommuType.Total)
                {
                    if (community.commuType != commuTypeFilter)
                        isSkip = true;
                }
            }


            if (isSkip)
            {
                continue;
            }

            filterList.Add(community);
            totalCount++;
        }

        totalPage = totalCount / pagePerCount;
        if((totalCount % pagePerCount) > 0)
        {
            totalPage++;
        }
        curPage = 0;
        InitCommunityList(0);
    }

    void PrevPage()
    {
        if (curPage < 1)
            return;

        curPage--;

        int startIndex = curPage * pagePerCount;

        InitCommunityList(startIndex);
    }

    void NextPage()
    {
        if (curPage >= totalPage-1)
            return;

        curPage++;

        int startIndex = curPage * pagePerCount;

        InitCommunityList(startIndex);
    }

    void InitCommunityList(int a_StartIndex)
    {
        // 기존 노드 삭제
        int childCount = commuContentTr.childCount;
        for(int i =0; i < childCount; i++)
        {
            Destroy(commuContentTr.GetChild(i).gameObject);
        }
        
        // 노드의 시작 번호
        int index = 1;
        int lastIndex = a_StartIndex + pagePerCount;
        if (lastIndex > filterList.Count)
            lastIndex = filterList.Count;

        for (int i = a_StartIndex; i < lastIndex; i++)
        {
            Community community = filterList[i];

            CommunityNode node = Instantiate(commuPrefab, commuContentTr).GetComponent<CommunityNode>();
            node.noTxt.text = index.ToString();
            node.nameTxt.text = community.name;
            node.typeTxt.text = community.commuTypeKor.ToString();
            if (community.condition)
                node.conditionTxt.text = LocalizationTable.Get("community.join.immediate");
            else
                node.conditionTxt.text = LocalizationTable.Get("community.join.approval");

            if (community.curMember == community.maxMember)
                node.memberTxt.color = Color.red;

            node.memberTxt.text = community.curMember + " / " + community.maxMember;
            node.totalScoreTxt.text = community.totalScore.ToString("#,##0") + " 점";
            node.levelTxt.text = "Lv " + community.level;
            node.logoImg.sprite = markSprite[community.mark];
            node.community = community;
            index++;
        }
    }

    int CompLevelASC(Community a, Community b)
    {
        return a.level.CompareTo(b.level);
    }
    int CompLevelDESC(Community a, Community b)
    {
        return -a.level.CompareTo(b.level);
    }

    int CompScoreASC(Community a, Community b)
    {
        return a.totalScore.CompareTo(b.totalScore);
    }

    int CompScoreDESC(Community a, Community b)
    {
        return -a.totalScore.CompareTo(b.totalScore);
    }

    public void DelegateGetCommuDataCo()
    {
        StartCoroutine(IGetCommunityData());
    }

    IEnumerator IGetCommunityData()
    {
        WWWForm form = new WWWForm();
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityDataUrl, form);
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                GlobalValue.communityList.Clear();
                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    Community community = new Community();

                    community.no = n.Value["commu_no"].AsInt;
                    community.name = n.Value["commu_name"];
                    community.commuType = (CommuType)System.Enum.Parse(typeof(CommuType), n.Value["commu_type"]);
                    community.commuTypeKor = (CommuTypeKor)community.commuType;
                    community.introduce = n.Value["commu_introduce"];
                    community.maxMember = n.Value["commu_maxmember"].AsInt;
                    community.curMember = n.Value["commu_curmember"].AsInt;
                    community.level = n.Value["commu_level"].AsInt;
                    community.exp = n.Value["commu_exp"].AsFloat;
                    community.totalScore = n.Value["commu_score"].AsInt;
                    community.condition = System.Convert.ToBoolean(n.Value["commu_conditiontype"].AsInt);
                    community.leaderNo = n.Value["commu_leaderno"];
                    community.notice = n.Value["commu_notice"];
                    community.mark = n.Value["commu_mark"].AsInt;
                    GlobalValue.communityList.Add(community);
                }

                PageSet();
            }
        }
    }
}
