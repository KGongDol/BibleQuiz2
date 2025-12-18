using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using SimpleJSON;
public class MyCommunity : MonoBehaviour
{
    public Image markImg;

    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI leaderTxt;

    public TextMeshProUGUI levelTxt;
    public TextMeshProUGUI typeTxt;
    public TextMeshProUGUI conditionTxt;
    public TextMeshProUGUI totalScoreTxt;
    public TextMeshProUGUI memberTxt;
    public TextMeshProUGUI applyCountText;

    public Image expGauge;

    public Transform memberContentTr;
    public GameObject memberPrefab;

    public TextMeshProUGUI introduceText;

    public TextMeshProUGUI noticeText;

    public UIButton manageBtn;
    public UIButton applyListBtn;

    public UIButton leaveBtn;

    internal bool isLeader = false;

    Community myCommunity;

    [Header("Ability Group")]
    public TextMeshProUGUI talentAbilityText;
    public TextMeshProUGUI scoreAbilityText;
    public TextMeshProUGUI expAbilityText;
    public TextMeshProUGUI heartAbilityText;


    private void OnEnable()
    {
        if(GlobalValue.userData.churchNo > 1)
        {
            StartCoroutine(IGetMyCommunityData());
        }
    }

    private void Start()
    {
        manageBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("ManageCommunityInfoPopup");
            if(popup != null)
            {
                ManageCommunity manager = popup.GetComponent<ManageCommunity>();
                manager.nameText.text = nameTxt.text;
                manager.typeKor = myCommunity.commuTypeKor;
                manager.conditionType = myCommunity.condition;
                manager.introduceText.text = myCommunity.introduce;
                manager.noticeText.text = myCommunity.notice;
                manager.myCommunity = myCommunity;
                manager.memberCountText.text = myCommunity.curMember + " / " + myCommunity.maxMember;
                manager.markIdx = myCommunity.mark;
                manager.myCommunity = myCommunity;
                popup.Show();
            }
        });

        applyListBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("CommuApplyListPopup");
            if(popup != null)
            {
                CommuApplyList commuApplyList = popup.GetComponent<CommuApplyList>();
                commuApplyList.commuNo = myCommunity.no;
                commuApplyList.myCommunity = myCommunity;
                popup.Show();
            }
        });

        leaveBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup popup = UIPopup.GetPopup("LeaveCommunity");
            if(popup != null)
            {
                LeaveCommunity leaveCommu = popup.GetComponent<LeaveCommunity>();
                leaveCommu.commuNo = myCommunity.no;
                leaveCommu.commuName = myCommunity.name;
                leaveCommu.myCommu = this;
                popup.Show();
            }
        });
    }

    public void DelegateGetCommuDataCo()
    {
        StartCoroutine(IGetMyCommunityData());
    }

    public void DelegateLeaveCommuCo()
    {
        StartCoroutine(ILeaveCommunity());
    }

    // 공동체 탈퇴
    IEnumerator ILeaveCommunity()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_CommuNo", GlobalValue.userData.churchNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.LeaveCommunityUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 내 정보 다시받아오기
                StartCoroutine(IGetUserData());

                // 공동체 리더에게 메일 보내기
                string title = "공동체 인원 탈퇴 알림";
                string content = GlobalValue.userData.nickName + "님께서 " + myCommunity.name + " 공동체를 떠나셨습니다.";
                int sender = GlobalValue.userData.no;
                int[] receiver = new int[1];
                receiver[0] = myCommunity.leaderNo;
                
                FindObjectOfType<GlobalValue>().DelegateSendMail(title, content, sender, receiver);
            }
        }
    }

    //유저 정보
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

                GlobalValue.userData.nickName = N["data"]["nickname"];
                GlobalValue.userData.talent = N["data"]["talent"];
                GlobalValue.userData.heart = N["data"]["heart"];
                GlobalValue.userData.church = N["data"]["church"];
                GlobalValue.userData.churchNo = N["data"]["churchNo"].AsInt;
            }
            
            FindObjectOfType<GameManager>().churchTxt.text = GlobalValue.userData.church;

            // 찾기로 넘어가기
            CommunityView tempView = FindObjectOfType<CommunityView>();
            tempView.searchView.Show();
            tempView.myCommuBtn.Interactable = false;
            GetComponent<UIView>().Hide();
        }
    }

    // 내 공동체 정보
    IEnumerator IGetMyCommunityData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", GlobalValue.userData.churchNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetMyCommunityDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                myCommunity = new Community();
                myCommunity.no = N["data"]["commu_no"].AsInt;
                myCommunity.name = N["data"]["commu_name"];
                myCommunity.commuType = (CommuType)System.Enum.Parse(typeof(CommuType), N["data"]["commu_type"]);
                myCommunity.commuTypeKor = (CommuTypeKor)myCommunity.commuType;
                myCommunity.introduce = N["data"]["commu_introduce"];
                myCommunity.notice = N["data"]["commu_notice"];
                myCommunity.curMember = N["data"]["commu_curmember"].AsInt;
                myCommunity.maxMember = N["data"]["commu_maxmember"].AsInt;
                myCommunity.level = N["data"]["commu_level"].AsInt;
                myCommunity.exp = N["data"]["commu_exp"].AsFloat;
                myCommunity.totalScore = N["data"]["commu_score"].AsInt;
                myCommunity.leaderNo = N["data"]["commu_leaderno"].AsInt;
                myCommunity.condition = System.Convert.ToBoolean(N["data"]["commu_conditiontype"].AsInt);
                myCommunity.mark = N["data"]["commu_mark"].AsInt;

                nameTxt.text = myCommunity.name;
                markImg.sprite = FindObjectOfType<CommunityView>().markSprite[myCommunity.mark];
                levelTxt.text = "Lv " + myCommunity.level.ToString();
                typeTxt.text = myCommunity.commuTypeKor.ToString();

                if(myCommunity.level == 1)
                {
                    float value = myCommunity.exp / 50000;
                    expGauge.fillAmount = value;
                }
                else if(myCommunity.level == 2)
                {
                    float value = myCommunity.exp / 150000;
                    expGauge.fillAmount = value;
                }
                else if (myCommunity.level == 3)
                {
                    float value = myCommunity.exp / 450000;
                    expGauge.fillAmount = value;
                }
                else if (myCommunity.level == 4)
                {
                    float value = myCommunity.exp / 1500000;
                    expGauge.fillAmount = value;
                }
                else if (myCommunity.level == 5)
                {
                    expGauge.fillAmount = 1.0f;
                }

                if (myCommunity.condition)
                    conditionTxt.text = "즉시 가입";
                else
                    conditionTxt.text = "승인 가입";

                totalScoreTxt.text = myCommunity.totalScore.ToString("#,##0");
                introduceText.text = myCommunity.introduce;
                noticeText.text = myCommunity.notice;
                memberTxt.text = myCommunity.curMember + " / " + myCommunity.maxMember;
                if (GlobalValue.userData.no == myCommunity.leaderNo)
                {
                    manageBtn.gameObject.SetActive(true);
                    applyListBtn.gameObject.SetActive(true);
                    leaveBtn.gameObject.SetActive(false);
                    StartCoroutine(IGetMyCommuApplyList());
                }
                else
                { 
                    manageBtn.gameObject.SetActive(false);
                    applyListBtn.gameObject.SetActive(false);
                    leaveBtn.gameObject.SetActive(true);
                }

                myCommunity.gameAbility = new GameAbility[4];

                if (myCommunity.level == 1)
                {
                    // 경험치
                    myCommunity.gameAbility[0] = new GameAbility();
                    myCommunity.gameAbility[0].type = GameAbilityType.ExpBonus;
                    myCommunity.gameAbility[0].startValue = 0.6f;
                    myCommunity.gameAbility[0].endValue = 0.6f;

                    // 점수
                    myCommunity.gameAbility[1] = new GameAbility();
                    myCommunity.gameAbility[1].type = GameAbilityType.ScoreBonus;
                    myCommunity.gameAbility[1].startValue = 0.5f;
                    myCommunity.gameAbility[1].endValue = 0.5f;

                    // 달란트
                    myCommunity.gameAbility[2] = new GameAbility();
                    myCommunity.gameAbility[2].type = GameAbilityType.TalentBonus;
                    myCommunity.gameAbility[2].startValue = 1.0f;
                    myCommunity.gameAbility[2].endValue = 1.0f;

                    // 하트
                    myCommunity.gameAbility[3] = new GameAbility();
                    myCommunity.gameAbility[3].type = GameAbilityType.HeartBonus;
                    myCommunity.gameAbility[3].startValue = 0f;
                    myCommunity.gameAbility[3].endValue = 0f;
                }
                else if (myCommunity.level == 2)
                {
                    // 경험치
                    myCommunity.gameAbility[0] = new GameAbility();
                    myCommunity.gameAbility[0].type = GameAbilityType.ExpBonus;
                    myCommunity.gameAbility[0].startValue = 1.0f;
                    myCommunity.gameAbility[0].endValue = 1.0f;

                    // 점수
                    myCommunity.gameAbility[1] = new GameAbility();
                    myCommunity.gameAbility[1].type = GameAbilityType.ScoreBonus;
                    myCommunity.gameAbility[1].startValue = 1.0f;
                    myCommunity.gameAbility[1].endValue = 1.0f;

                    // 달란트
                    myCommunity.gameAbility[2] = new GameAbility();
                    myCommunity.gameAbility[2].type = GameAbilityType.TalentBonus;
                    myCommunity.gameAbility[2].startValue = 3.0f;
                    myCommunity.gameAbility[2].endValue = 3.0f;

                    // 하트
                    myCommunity.gameAbility[3] = new GameAbility();
                    myCommunity.gameAbility[3].type = GameAbilityType.HeartBonus;
                    myCommunity.gameAbility[3].startValue = 0.2f;
                    myCommunity.gameAbility[3].endValue = 0.2f;
                }
                else if (myCommunity.level == 3)
                {
                    // 경험치
                    myCommunity.gameAbility[0] = new GameAbility();
                    myCommunity.gameAbility[0].type = GameAbilityType.ExpBonus;
                    myCommunity.gameAbility[0].startValue = 1.5f;
                    myCommunity.gameAbility[0].endValue = 1.5f;

                    // 점수
                    myCommunity.gameAbility[1] = new GameAbility();
                    myCommunity.gameAbility[1].type = GameAbilityType.ScoreBonus;
                    myCommunity.gameAbility[1].startValue = 2.0f;
                    myCommunity.gameAbility[1].endValue = 2.0f;

                    // 달란트
                    myCommunity.gameAbility[2] = new GameAbility();
                    myCommunity.gameAbility[2].type = GameAbilityType.TalentBonus;
                    myCommunity.gameAbility[2].startValue = 6.0f;
                    myCommunity.gameAbility[2].endValue = 6.0f;

                    // 하트
                    myCommunity.gameAbility[3] = new GameAbility();
                    myCommunity.gameAbility[3].type = GameAbilityType.HeartBonus;
                    myCommunity.gameAbility[3].startValue = 0.5f;
                    myCommunity.gameAbility[3].endValue = 0.5f;
                }
                else if (myCommunity.level == 4)
                {
                    // 경험치
                    myCommunity.gameAbility[0] = new GameAbility();
                    myCommunity.gameAbility[0].type = GameAbilityType.ExpBonus;
                    myCommunity.gameAbility[0].startValue = 2.1f;
                    myCommunity.gameAbility[0].endValue = 2.1f;

                    // 점수
                    myCommunity.gameAbility[1] = new GameAbility();
                    myCommunity.gameAbility[1].type = GameAbilityType.ScoreBonus;
                    myCommunity.gameAbility[1].startValue = 4.0f;
                    myCommunity.gameAbility[1].endValue = 4.0f;

                    // 달란트
                    myCommunity.gameAbility[2] = new GameAbility();
                    myCommunity.gameAbility[2].type = GameAbilityType.TalentBonus;
                    myCommunity.gameAbility[2].startValue = 10.0f;
                    myCommunity.gameAbility[2].endValue = 10.0f;

                    // 하트
                    myCommunity.gameAbility[3] = new GameAbility();
                    myCommunity.gameAbility[3].type = GameAbilityType.HeartBonus;
                    myCommunity.gameAbility[3].startValue = 1.0f;
                    myCommunity.gameAbility[3].endValue = 1.0f;
                }
                else if (myCommunity.level == 5)
                {
                    // 경험치
                    myCommunity.gameAbility[0] = new GameAbility();
                    myCommunity.gameAbility[0].type = GameAbilityType.ExpBonus;
                    myCommunity.gameAbility[0].startValue = 3.0f;
                    myCommunity.gameAbility[0].endValue = 3.0f;

                    // 점수
                    myCommunity.gameAbility[1] = new GameAbility();
                    myCommunity.gameAbility[1].type = GameAbilityType.ScoreBonus;
                    myCommunity.gameAbility[1].startValue = 8.0f;
                    myCommunity.gameAbility[1].endValue = 8.0f;

                    // 달란트
                    myCommunity.gameAbility[2] = new GameAbility();
                    myCommunity.gameAbility[2].type = GameAbilityType.TalentBonus;
                    myCommunity.gameAbility[2].startValue = 15.0f;
                    myCommunity.gameAbility[2].endValue = 15.0f;

                    // 하트
                    myCommunity.gameAbility[3] = new GameAbility();
                    myCommunity.gameAbility[3].type = GameAbilityType.HeartBonus;
                    myCommunity.gameAbility[3].startValue = 1.6f;
                    myCommunity.gameAbility[3].endValue = 1.6f;
                }

                for (int i =0; i < myCommunity.gameAbility.Length; i++)
                {
                    if(myCommunity.gameAbility[i].type == GameAbilityType.ExpBonus)
                    {
                        expAbilityText.text = "경험치 획득 증가 +" + myCommunity.gameAbility[i].startValue + "%";
                        //effectStr += "경험치 : +" + myCommunity.gameAbility[i].startValue + "%\n";
                    }
                    else if(myCommunity.gameAbility[i].type == GameAbilityType.ScoreBonus)
                    {
                        scoreAbilityText.text = "점수 획득 증가 +" + myCommunity.gameAbility[i].startValue +"%";
                        //effectStr += "점수 : +" + myCommunity.gameAbility[i].startValue + "%\n";
                    }
                    else if (myCommunity.gameAbility[i].type == GameAbilityType.TalentBonus)
                    {
                        talentAbilityText.text = "달란트 획득 증가 +" + myCommunity.gameAbility[i].startValue + "%";
                        //effectStr += "달란트 : +" + myCommunity.gameAbility[i].startValue + "%\n";
                    }
                    else if (myCommunity.gameAbility[i].type == GameAbilityType.HeartBonus)
                    {
                        heartAbilityText.text = "하트풍선 등장 확률 +" + myCommunity.gameAbility[i].startValue + "%";
                        //effectStr += "하트풍선 등장 확률 : +" + myCommunity.gameAbility[i].startValue + "%\n";
                    }
                }
                //effectTxt.text = effectStr;
                StartCoroutine(IGetCommunityMemberData());
            }
        }
    }

    IEnumerator IGetMyCommuApplyList()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_CommuNo", myCommunity.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityApplyListUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                if (N["data"].Count > 0)
                    applyCountText.text = N["data"].Count.ToString("#,##0");
                else
                    applyCountText.text = "";
            }
        }
    }

    public void DelegateGetMemberDateCo()
    {
        StartCoroutine(IGetCommunityMemberData());
    }

    IEnumerator IGetCommunityMemberData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_CommuNo", GlobalValue.userData.churchNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetCommunityMemberDataUrl, form);
        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                int childCount = memberContentTr.childCount;
                for(int i =0; i < childCount; i++)
                {
                    Destroy(memberContentTr.GetChild(i).gameObject);
                }
                var N = JSON.Parse(sz);
                
                memberTxt.text =N["data"].Count + " / " + myCommunity.maxMember;
                myCommunity.curMember = N["data"].Count;
                foreach (var n in N["data"])
                {
                    MemberNode node = Instantiate(memberPrefab, memberContentTr).GetComponent<MemberNode>();

                    node.nickNameTxt.text = n.Value["nickname"];

                    if (myCommunity.leaderNo == n.Value["no"].AsInt)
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

                        ItemType type = (ItemType)n.Value["item"][i]["item_type"].AsInt;

                        if (gender != itemGender && (type == ItemType.shirt || type == ItemType.tightShirt || type == ItemType.pants))
                        {
                            continue;
                        }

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
}