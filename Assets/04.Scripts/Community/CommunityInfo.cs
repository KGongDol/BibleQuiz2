using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;
using UnityEngine.AddressableAssets;

public class CommunityInfo : MonoBehaviour
{
    internal Community community;

    public Image markImg;

    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI leaderTxt;

    public TextMeshProUGUI introduceTxt;
    public TextMeshProUGUI levelTxt;
    public TextMeshProUGUI typeTxt;
    public TextMeshProUGUI conditionTxt;
    public TextMeshProUGUI totalScoreTxt;
    public TextMeshProUGUI effectTxt;
    public TextMeshProUGUI memberTxt;

    public TextMeshProUGUI talentAbility;
    public TextMeshProUGUI scoreAbility;
    public TextMeshProUGUI expAbility;
    public TextMeshProUGUI heartAbility;

    public Transform memberContentTr;
    public GameObject memberPrefab;

    public GameObject introduceYourselfGroup;

    public GameObject introduceYourselfLabel;
    public UIButton introduceYourselfBtn;
    public TextMeshProUGUI introduceYourselfTxt;


    public UIButton applyBtn;
    public UIButton exitBtn;

    internal int no;
    internal int leaderNo;

    bool isApply = false;
    bool isNetworking = false;

    int applyCount = 0;

    public RectTransform containerRect;
    public RectTransform labelGroupRect;
    public RectTransform valueGroupRect;
    public RectTransform memberSVRect;
    float width;
    float minFontSize = 10000;

    internal int curMember;
    internal int maxMember;
    
    public RectTransform containerTr;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerTr, 0.9f);
    }

    void Start()
    {
        //width = containerRect.rect.width;
        //markImg.rectTransform.sizeDelta = new Vector2(width, width) * 0.25f;
        //labelGroupRect.sizeDelta = new Vector2(width, width) * 0.2f;
        //valueGroupRect.sizeDelta = new Vector2(width, width) * 0.2f;
        //SetFontSize();

        introduceTxt.rectTransform.sizeDelta = new Vector2(width, width) * 0.8f;
        memberSVRect.sizeDelta = new Vector2(width, width) * 0.8f;

        applyBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 즉시가입
            if(community.condition)
            {
                StartCoroutine(IDirectJoinCommunity());
                return;
            }

            if (isApply == false)
                StartCoroutine(IApplyCommunity());
            else
                StartCoroutine(ICancelApply());
        });

        exitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });

        introduceYourselfBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("IntroduceYourselfPopup");

            if(popup != null)
            {
                IntroduceYourself yourself = popup.GetComponent<IntroduceYourself>();
                
                if(yourself.introduceText.text != LocalizationTable.Get("community.introduce_yourself_placeholder"))
                    yourself.introduceText.text = introduceYourselfTxt.text;

                yourself.commuInfo = this;
                popup.Show();
            }
        });

        StartCoroutine(IGetCommunityMemberData());
        StartCoroutine(IGetApplyLog());

        if(community.condition)
        {
            // 즉시가입이니까 자기소개 필요 x
            introduceYourselfGroup.SetActive(false);
            //introduceYourselfBtn.gameObject.SetActive(false);
            //introduceYourselfLabel.SetActive(false);
        }
        else
        {
            introduceYourselfGroup.SetActive(true);
            //introduceYourselfBtn.gameObject.SetActive(true);
            //introduceYourselfLabel.SetActive(true);
        }
    }

    private void Update()
    {
        if (isNetworking || applyCount > 6 || GlobalValue.userData.churchNo > 1 || curMember >= maxMember)
        {
            applyBtn.Interactable = false;

        }
        else
        { 
            applyBtn.Interactable = true;
        }
    }

    void SetFontSize()
    {
        for (int i = 0; i < labelGroupRect.childCount; i++)
        {
            Transform childTr = labelGroupRect.GetChild(i);
            //childTr.GetComponent<RectTransform>().sizeDelta = new Vector2(labelGroupRect.sizeDelta.x, 40);
            TextMeshProUGUI childFont = childTr.GetComponent<TextMeshProUGUI>();

            if (childFont.fontSize > minFontSize)
                childFont.fontSize = minFontSize;

            if (childFont.preferredWidth > labelGroupRect.sizeDelta.x)
            {
                childFont.fontSize -= 1;
                minFontSize = childFont.fontSize;
                SetFontSize();
                return;
            }
        }

        for (int i = 0; i < valueGroupRect.childCount; i++)
        {
            Transform childTr = valueGroupRect.GetChild(i);
            //childTr.GetComponent<RectTransform>().sizeDelta = new Vector2(valueGroupRect.sizeDelta.x, 40);
            TextMeshProUGUI childFont = childTr.GetComponent<TextMeshProUGUI>();

            if (childFont.fontSize > minFontSize)
                childFont.fontSize = minFontSize;

            if (childFont.preferredWidth > labelGroupRect.sizeDelta.x)
            {
                childFont.fontSize -= 1;
                minFontSize = childFont.fontSize;
                SetFontSize();
                return;
            }
        }
    }

    IEnumerator IDirectJoinCommunity()
    {
        isNetworking = true;
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_CommuNo", no);
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.DirectJoinCommunityUrl, form);
        yield return www.SendWebRequest();
        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                GlobalValue.userData.church = community.name;
                GlobalValue.userData.churchNo = no;
                // 메인화면 상단 정보 바꾸기
                GameManager.Instance.churchTxt.text = GlobalValue.userData.church;

                // 이거 닫고 MyCommunityView 띄우기
                GetComponent<UIPopup>().Hide();
                CommunityView commuView = FindObjectOfType<CommunityView>();
                commuView.searchView.Hide();
                commuView.myCommunityView.Show();

                // 공동체 리더에게 메일 보내기
                string title = "공동체 신규인원 가입 알림";
                string content = GlobalValue.userData.nickName + "님께서 " + community.name + "공동체의 새로운 가족이 되었습니다!";
                int sender = GlobalValue.userData.no;
                int[] receiver = new int[1];
                receiver[0] = community.leaderNo;

                FindObjectOfType<GlobalValue>().DelegateSendMail(title, content, sender, receiver);
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    // 신청하기
    IEnumerator IApplyCommunity()
    {
        isNetworking = true;

        WWWForm form = new WWWForm();

        // 누가지원? 닉네임도 같이
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Nickname", GlobalValue.userData.nickName);
        // 어떤 커뮤니티 지원?
        form.AddField("Input_CommuNo", no);

        // 자기소개는 어떻게 할거?
        if(introduceYourselfTxt.text == LocalizationTable.Get("community.introduce_yourself_placeholder"))
        {
            introduceYourselfTxt.text = LocalizationTable.Get("community.introduce_default");
        }

        form.AddField("Input_Introduce", introduceYourselfTxt.text);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ApplyCommunityUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetApplyLog());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    // 멤버리스트 받기
    IEnumerator IGetCommunityMemberData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityMemberDataUrl, form);
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    MemberNode node = Instantiate(memberPrefab, memberContentTr).GetComponent<MemberNode>();

                    node.nickNameTxt.text = n.Value["nickname"];

                    if (leaderNo == n.Value["no"].AsInt)
                    { 
                        node.leaderObj.SetActive(true);
                        node.transform.SetAsFirstSibling();
                        leaderTxt.text = n.Value["nickname"];
                    }
                    else
                        node.leaderObj.SetActive(false);

                    int skinColor = n.Value["skinColor"].AsInt;
                    int eyeColor = n.Value["eyeColor"].AsInt;
                    int lipColor = n.Value["lipColor"].AsInt;
                    string genderPath;
                    bool gender = !System.Convert.ToBoolean(n.Value["Gender"].AsInt);

                    if (gender)
                        genderPath = "Male";
                    else
                        genderPath = "Female";

                    for (int i = 0; i < n.Value["item"].Count; i++)
                    {
                        bool itemGender = !System.Convert.ToBoolean(n.Value["item"][i]["item_gender"].AsInt);

                        // 신체
                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/Head/Head_" + skinColor + ".png").Completed += (spr) =>
                        {
                            node.headSkinClothImg.sprite = spr.Result;
                        };
                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor + ".png").Completed += (spr) =>
                        {
                            node.bodySkinClothImg.sprite = spr.Result;
                        };
                        Addressables.LoadAssetAsync<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor + ".png").Completed += (spr) =>
                        {
                            node.legSkinClothImg.sprite = spr.Result;
                        };

                        // 신체
                        //Sprite headSpr = Resources.Load<Sprite>("Skin/Stand/Head/Head_" + skinColor);
                        //Sprite bodySpr = Resources.Load<Sprite>("Skin/Stand/" + genderPath + "/Body/Body_" + skinColor);
                        //Sprite legSpr = Resources.Load<Sprite>("Skin/Stand/" + genderPath + "/Leg/Leg_" + skinColor);
                        //node.headSkinClothImg.sprite = headSpr;
                        //node.bodySkinClothImg.sprite = bodySpr;
                        //node.legSkinClothImg.sprite  = legSpr;

                        ItemType type = (ItemType)n.Value["item"][i]["item_type"].AsInt;
                        
                        if (gender != itemGender && (type == ItemType.shirt || type == ItemType.tightShirt || type == ItemType.pants))
                            continue;

                        if (type == ItemType.hair)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Hair/S_H_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.hairClothImg.sprite = spr.Result;
                            };
                        }
                        else if (type == ItemType.shirt || type == ItemType.tightShirt)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shirt/S_S_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.shirtClothImg.sprite = spr.Result;
                            };
                        }
                        else if (type == ItemType.pants)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Pants/S_P_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.pantsClothImg.sprite = spr.Result;
                            };
                        }
                        else if (type == ItemType.shoes)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Shoes/S_O_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.shoesClothImg.sprite = spr.Result;
                            };
                        }
                        else if (type == ItemType.glasses)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_G_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.glassesClothImg.sprite = spr.Result;
                                node.glassesClothImg.gameObject.SetActive(true);
                            };
                        }
                        else if (type == ItemType.painting)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_A_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.paintingClothImg.sprite = spr.Result;
                                node.paintingClothImg.gameObject.SetActive(true);
                            };
                        }
                        else if (type == ItemType.earing)
                        {
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Accessory/S_E_" + n.Value["item"][i]["item_path"] + ".png").Completed += (spr) =>
                            {
                                node.earingClothImg.sprite = spr.Result;
                                node.earingClothImg.gameObject.SetActive(true);
                            };
                        }
                        else if (type == ItemType.eye)
                        {
                            string itemPath = n.Value["item"][i]["item_path"];
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Eye/" + itemPath + "/" + itemPath + "_" + eyeColor + ".png").Completed += (spr) =>
                            {
                                node.eyesClothImg.sprite = spr.Result;
                            };
                        }
                        else if (type == ItemType.lip)
                        {
                            string itemPath = n.Value["item"][i]["item_path"];
                            Addressables.LoadAssetAsync<Sprite>(GlobalValue.charStandPath + "Lip/" + itemPath + "/" + itemPath + "_" + lipColor + ".png").Completed += (spr) =>
                            {
                                node.lipClothImg.sprite = spr.Result;
                            };
                        }
                    }
                }
            }
        }
    }

    // 지원한 기록 있는지 알아보기
    IEnumerator IGetApplyLog()
    {
        isNetworking = true;

        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_CommuNo", no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetApplyLogUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                if (N.Count > 0)
                {
                    Apply apply = new Apply();

                    apply.no = N["data"]["apply_no"].AsInt;
                    apply.communityId = N["data"]["apply_communityid"].AsInt;
                    apply.applicant = N["data"]["apply_applicant"];
                    apply.nickname = N["data"]["apply_nickname"];
                    apply.introduce = N["data"]["apply_introduce"];

                    // 정보넣기
                    introduceYourselfTxt.color = Color.black;
                    introduceYourselfTxt.text = apply.introduce;
                    applyBtn.TextMeshProLabel.text = LocalizationTable.Get("community.cancel_apply");
                    isApply = true;
                }
                StartCoroutine(IGetApplyCount());
            }
            else if(sz.Contains("None"))
            {
                introduceYourselfTxt.color = Color.gray;
                introduceYourselfTxt.text = LocalizationTable.Get("community.introduce_yourself_placeholder");
                applyBtn.TextMeshProLabel.text = LocalizationTable.Get("community.apply_btn");
                isApply = false;
                StartCoroutine(IGetApplyCount());

            }
            else
            {
                isNetworking = false;
            }
        }
        else
            isNetworking = false;
    }

    IEnumerator ICancelApply()
    {
        isNetworking = true;
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_CommuNo", no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.CancelApplyUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                StartCoroutine(IGetApplyLog());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }

    IEnumerator IGetApplyCount()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetApplyListUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                applyCount = N["data"].Count;
                isNetworking = false;
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }
}