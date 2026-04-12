using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using UnityEngine.UI;
using TMPro;
using KoreanTyper;
using System.Linq;
using UnityEngine.Networking;
using SimpleJSON;
using AssetKits.ParticleImage;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public PlayerController playerController;
    public GameObject[] touchEffectObj;

    [Header("1.���� ��ŵ��ư/������ư ��������Ʈ")]
    public Sprite skipSprite;
    public Sprite nextForceSprite;

    [Header("2.��� ������ ����")]
    public TextMeshProUGUI nickNameTxt;
    public TextMeshProUGUI churchTxt;
    public TextMeshProUGUI levelTxt;
    public Image expGaugeBar;
    public Image profileFrame;

    [Header("3.���� ��ȣ �ؽ�Ʈ")]
    public TextMeshProUGUI  quizNum;

    [Header("4.���� ���� �ؽ�Ʈ")]
    public TextMeshProUGUI refText;

    [Header("5.���� ���� �ؽ�Ʈ")]
    public TMP_FontAsset[] refFontAssets;

    [Header("6.���� ���� ��ư")]
    public UIButton         startBibleQuizBtn;

    [Header("7.���/Ǫ�� Rect")]
    public RectTransform    headerPanelRT;
    public RectTransform    footerPanelRT;

    [Header("8.Ÿ���ο� �ؽ�Ʈ")]
    public TextMeshProUGUI teacherText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI playerText;

    [Header("9.Ÿ�̸� �ؽ�Ʈ")]
    public TextMeshProUGUI readyTimerText;
    public TextMeshProUGUI quizTimerText;
    
    [Header("10.������ ��ư �̹���")]
    public Sprite[] buttonOnOff;
    public Sprite[] buttonOnOff_LongIdx;

    [Header("11.�ܴ�� ���� ����")]
    public GameObject     virtualKeyboard_Kor; // �ѱ�Ű����
    public InputField     virtualIF;           // ����Ű���� ��ǲ�ʵ�
    public VirtualKeyboard virtualKeyboard;
    public RectTransform  QuizFGUISRect;           // ���� Ǫ�� GUIS

    public GameObject saRowPrefab;  // �ܴ�� Ű���� ����
    public GameObject saKeyword;    // �ܴ�� ��� Ű����
    public GameObject saSpace;      // �ܴ�� ��� Ű����
    public Transform  saPanel;

    [Header("12.��ŵ ��ư")]
    public UIButton skipBtn;

    [Header("13.������ ��ư")]
    // Objective_Short
    public UIButton[] objectiveBtns;

    // Objective_Long
    public GameObject buttonRowsObj;
    public UIButton[] objectiveBtns_Long;
    public UIButton[] objectiveBtns_LongIdx;

    [Header("14.���� ��� ������")]
    public GameObject resultPageObj;

    [Header("15.���� ���� ���� ���� �ؽ�Ʈ")]
    public TextMeshProUGUI newText;          // ���Ӱ� Ǫ�� �������� ������ Ǯ���� �������� ( ������ Ǯ���� ������ �ؽ�Ʈ Off )
    public TextMeshProUGUI recentResultText; // �ֱٿ� �¾Ҵ��� Ʋ�ȴ��� �˷��ִ� �ؽ�Ʈ

    [Header("16.�κ� GUI")]
    public UIButton noteBtn;
    public UIButton myInfoBtn;
    public GameObject myInfoPanel;
    public UIButton menuBtn;
    public TextMeshProUGUI talentText;
    public TextMeshProUGUI heartText;
    public TextMeshProUGUI CBLText; // ���� ���� ���� ���� �ؽ�Ʈ
    public UIButton mailBtn;
    public UIButton noticeBtn;

    [Header("17.���� ��ȭ/����")]
    public TextMeshProUGUI quizTalentText;
    public TextMeshProUGUI quizheartText;
    public TextMeshProUGUI quizScoreText;
    public Transform quizTalentTr;
    public Transform quizHeartTr;


    [Header("18.���� ���")]
    public GameObject answerNode;
    public Transform answerTr;
    public Sprite[] answerSprite;
    List<AnswerNode> answerNodeList = new List<AnswerNode>();

    [Header("19.����Ʈ")]
    public Transform particleGetTalentParentTr;
    public Transform particleGetTalent100ParentTr;

    public Transform particleGetHeartParentTr;
    public Transform particleGetHeart100ParentTr;

    public GameObject getScorePrefab;

    public ParticleImage particlePassTop;
    public ParticleImage particlePassLeft;
    public ParticleImage particlePassRight;
    public ParticleImage particleHighlightAllPass;
    public ParticleImage particleHighlightPass;
    public ParticleImage particleRain;

    // ������ �������� �����ϴ� ���� ����Ʈ
    public ParticleImage particleCorrectSmoke;
    public ParticleImage particleCorrectText;
    public ParticleImage particleCorrectTwinle;

    // ����
    public ParticleImage particleDefCorrect;
    public ParticleImage particleDefCorrectText;

    public Sprite[] correctTextSpr;


    [Header("20.���� ��ũ��")]
    public ScrollRect quizScroll;
    [Header("21.���� ������ ��ư ��ġ")]
    public Transform[] objectiveBtnPos;
    [Header("22.�˶�")]
    public GameObject commuAlarm;
    public GameObject mailAlarm;
    public GameObject achieveAlarm;

    [Header("23.���� �����ȸ")]
    public GameObject[] quizLife;
    
    [Header("24.����Ʈ�� ���� ������... �̤�")]
    public Transform talentBackground;
    public Transform heartBackground;
    public Transform originParent;
    public Image lobbyTalentImg;
    public Image lobbyHeartImg;
    public Transform quizTalentEmitterPos; // ��� Ǯ �� �޶�Ʈ ����Ʈ�� ������ ��ġ

    [Header("25.���� ����Ʈ ���� ������")]
    public GameObject buffNodePrefab;
    public Transform  buffListTr;
    public Transform  quizbuffListTr; // �ܼ��� ����� ���� ������ ������

    float            readyTimer      = 5.99f;
    int              prevTimer       =  -1;

    internal int     quizIndex       = 0;
    internal int     mySelAnswer     = -1;

    internal float maxTime = 40;
    internal float quizTimer       = 0.0f; // ���� Ǯ �� �ִ� �ð�
    internal bool  isDialEnd       = false; // �ؽ�Ʈ ����� ��������

    internal GameState gameState     = GameState.Ready;
    internal GameState prevGameState = GameState.Ready;
    internal QuizState quizState     = QuizState.None;
    internal QuizState prevQuizState = QuizState.None;

    internal List<Quiz> curQuizList = new List<Quiz>();

    internal int inCorrect = 0; // Ʋ��Ƚ��;

    internal int earnScore;
    internal int earnTalent;
    internal int earnHeart;
    internal int earnExp;

    bool isSkip = false;

    float bonusScore = 0;
    float bonusExp = 0;
    float bonusTalent = 0;

    public static bool isPause = false;
    int prevQuizTimer = 0;

    Color selectedObjBtnTxtColor = Color.white;
    Color unselectObjBtnTxtColor = new Color(156.0f / 255.0f, 122.0f / 255.0f, 105.0f / 255.0f);

    // �������� ������ ���� ��¥�� ��ȸ�ϰ� ���� ó�� �����ߴٸ�...
    // ���ӽð� �ʱ�ȭ(���� ������Ʈ) �� ������ ���ӳ�¥ ������Ʈ

    // ������ ���� ������ �����ߴ� �����ߴٸ� ������ �� �� ����.
    // ����, ���� ���ӽð��� �ҷ��ͼ� �̾���� �ʿ䰡 ����.
    // 5�и��� ���ӱ���� ������Ʈ

    public Text virtualText; 
    private void OnDestroy()
    {
        GlobalValue.OnCurrencyUpdated -= UpdateUserMoney;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // ���ҽ� ��ε� �ڵ� ƨ�����ʰ�
            Resources.UnloadUnusedAssets();
        }
    }

    private void Awake()
    {
        Instance = this;
        GlobalValue.OnCurrencyUpdated += UpdateUserMoney;
        Application.targetFrameRate = 60;// ���� ƨ���� �ʰ�
    }

    void Start()
    {
        PlayLobbyBGM();
        //SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Cheer, 0.8f);
        //SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Fanfare, 0.5f);

        // </ ������ ��ư ����Լ�
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            int index;
            index = i;
            objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[0];

            objectiveBtns[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                mySelAnswer = index;
                ButtonOnOffSwitch(index);
                // ��ư ������ �� ��� ����
                string answerStr = objectiveBtns[index].GetComponentInChildren<TextMeshProUGUI>().text;
                if(answerStr.Length > 12)
                {
                    answerStr = answerStr.Substring(0, 10) + "...";
                }
                playerText.text = answerStr + " !!";

                skipBtn.gameObject.SetActive(true);

                GlobalValue.HapticVibration();

                for(int i =0; i < FriendManager.assignedList.Count; i++)
                {
                    FriendManager.assignedList[i].PassiveSpecialAbility_ByObjectiveBtn();
                }
            });
        }

        for(int i = 0; i<objectiveBtns_Long.Length; i++)
        {
            int index;
            index = i;
            
            objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[0];

            objectiveBtns_Long[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                mySelAnswer = index;
                ButtonOnOffSwitch_Long(index);
                // ��ư ������ �� ��� ����
                string answerStr = objectiveBtns_Long[index].GetComponentInChildren<TextMeshProUGUI>().text;
                if (answerStr.Length > 12)
                {
                    answerStr = answerStr.Substring(0, 10) + "...";
                }
                playerText.text = answerStr + " !!";

                skipBtn.gameObject.SetActive(true);
                GlobalValue.HapticVibration();

                for (int i = 0; i < FriendManager.assignedList.Count; i++)
                {
                    FriendManager.assignedList[i].PassiveSpecialAbility_ByObjectiveBtn();
                }
            });

        }

        for(int i =0; i< objectiveBtns_LongIdx.Length; i++)
        {
            int index;
            index = i;
            objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[0];

            objectiveBtns_LongIdx[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                mySelAnswer = index;
                ButtonOnOffSwitch_Long(index);
                // ��ư ������ �� ��� ����
                string answerStr = objectiveBtns_Long[index].GetComponentInChildren<TextMeshProUGUI>().text;
                if (answerStr.Length > 12)
                {
                    answerStr = answerStr.Substring(0, 10) + "...";
                }
                playerText.text = answerStr + " !!";
                skipBtn.gameObject.SetActive(true);

                GlobalValue.HapticVibration();

                for (int i = 0; i < FriendManager.assignedList.Count; i++)
                {
                    FriendManager.assignedList[i].PassiveSpecialAbility_ByObjectiveBtn();
                }
            });
        }
        // ������ ��ư ����Լ� />

        // </ ���� ���� ���� ��ư ����Լ�
        startBibleQuizBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            questionText.text = "";
            quizNum.text = "";
            readyTimer = 5.99f;
            ShowQuizConfirmPopup();
        });
        // ���� ���� ���� ��ư ����Լ� />

        // ������ ��ư�� ������
        HideObjectiveBtn();

        myInfoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            //myInfoPanel.SetActive(true);
        });

        skipBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();


            // ���� Ÿ�̸� �۵����� ���� �߰�
            if (quizState == QuizState.Ongoing && prevQuizState == quizState && quizTimer > 0.0f)
            {
                // ���� Ÿ�̸� ����
                quizTimer = 0.5f;
                skipBtn.gameObject.SetActive(false);
                SoundManager.instance.StopSFXSound(SFX.timerQuiz);
                // ģ���� ���� ��ġ��
                for(int i=0; i < FriendManager.assignedList.Count; i++)
                {
                    FriendManager.assignedList[i].UserTimerSkip();
                }
            }
            else
            {
                isSkip = true;
                skipBtn.gameObject.SetActive(false);
            }
        });

        skipBtn.gameObject.SetActive(false);

        noteBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup notePopup = UIPopup.GetPopup("NotePopup");
            if (notePopup != null)
                notePopup.Show();
        });

        mailBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup mailPopup = UIPopup.GetPopup("MailPopup");
            if (mailPopup != null)
                mailPopup.Show();
        });

        noticeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UIPopup noticePopup = UIPopup.GetPopup("NoticePopup");
            if (noticePopup != null)
                noticePopup.Show();
        });

        SetBuff();
    }

    float tempPlayTime = 0; // 5�и��� �ʱ�ȭ�Ǵ� �÷���Ÿ��
    private void Update()
    {
        if (addTalentIdx.Count > 0 && addTalentTextList.Count > 0)
        {
            string temp = addTalentTextList[0].text.Replace(",", "");
            int prevValue = int.Parse(temp);
            prevValue += addTalentIdx[0];
            addTalentTextList[0].text = prevValue.ToString("#,##0");
            GlobalValue.HapticVibration();
            SoundManager.instance.PlaySFXSound(SFX.talent);

            addTalentTextList.RemoveAt(0);
            addTalentIdx.Remove(0);
        }

        tempPlayTime += Time.deltaTime;
        if (tempPlayTime > 300)
        {
            GlobalValue.playTime += tempPlayTime;
            PlayerPrefs.SetFloat("DailyPlayTime_" + GlobalValue.userData.id, GlobalValue.playTime);
            // �÷��� Ÿ�� ������Ʈ �ϱ�.
            //StartCoroutine(IUpdatePlayTime());
            // �ӽ� Ÿ�̸� �ʱ�ȭ
            tempPlayTime = 0;
            // �˸����� ������Ʈ (����, ����ü, ��������)
            // ����ü   : (��������) ����ü�� ó������ ���� �������� ���� ��
            // ����     : ������ ������ ������ ��
            // �������� : ������ �������� ���� ���������� ������ ��
            NewAlarmConfirm();
        }

#if UNITY_ANDROID
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // �κ��ϰ��
            if(FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Main" || FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Lobby" )
            {
                // ���������˾� ����
                UIPopup popup = UIPopup.GetPopup("AppQuit");
                if (popup != null)
                {
                    popup.Show();
                }
            }
            else if (FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Quiz")
            {
                // ���� ���� �˾� ����
                UIPopup popup = UIPopup.GetPopup("QuizStop");
                if(popup != null)
                {
                    popup.Show();
                } 
            }
        }
#endif

        // �Ͻ����� ���
        if (isPause == true)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }

        if (Input.GetMouseButtonUp(0))
        {
            for (int i = 0; i < touchEffectObj.Length; i++)
            {
                if (touchEffectObj[i].GetComponent<TouchEffect>().isUsable == true)
                {
                    touchEffectObj[i].GetComponent<RectTransform>().position = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                    touchEffectObj[i].gameObject.SetActive(true);
                    break;
                }
            }
        }

        #region ���� ���α׷���

        #region 0. �����ϰ� ���� 5�� Ÿ�̸� ���
        if (gameState == GameState.Playing)
        {
            if(prevGameState == GameState.Ready)
            {
                // �غ� Ÿ�̸Ӱ� 0�� �̻��̶��...
                if (readyTimer > 0.0f)
                {
                    readyTimer -= Time.deltaTime;
                    readyTimerText.gameObject.SetActive(true);
                    readyTimerText.text = ((int)readyTimer).ToString();

                    if(prevTimer != (int)readyTimer)
                    {
                        if((int)readyTimer > 0)
                            SoundManager.instance.PlaySFXSound(SFX.timerChallenge);
                        else
                            SoundManager.instance.PlaySFXSound(SFX.challengeStart);

                        prevTimer = (int)readyTimer;
                    }


                    quizScoreText.text = 0.ToString("#,##0");
                    quizTalentText.text = 0.ToString("#,##0");
                    quizheartText.text = 0.ToString("#,##0");
                }
                else
                {
                    readyTimerText.gameObject.SetActive(false);
                    for (int i =0; i < quizLife.Length; i++)
                    {
                        quizLife[i].SetActive(true);
                    }

                    prevGameState = gameState;

                    inCorrect = 0;
                    earnExp         = 0;
                    earnScore       = 0;
                    earnTalent      = 0;
                    earnHeart       = 0;
                    CalculateBonusRate();
                    StartCoroutine(IResetCL()); // ������ �� �������� 1 ���ҽ��ѳ��� (Ż������ ���� ����ؼ�)
                    PlayQuizBGM(); // BGM ����
                }
            }
        }
        #endregion

        // �غ� Ÿ�̸Ӱ� �Ϸ�Ǹ�
        if (gameState == GameState.Playing && prevGameState == GameState.Playing)
        {
            #region 1. "N�� �����Դϴ�." ����
            // ���� ����
            if (quizState == QuizState.None)
            {
                isDialEnd = false; // ��ȭ����
                // N��° �����Դϴ�.
                if( quizIndex < curQuizList.Count -1 )
                { 
                    StartCoroutine(TypingText(GlobalValue.quizNumStr[quizIndex], new TextMeshProUGUI[] { teacherText, questionText }));
                }
                else
                { 
                    StartCoroutine(TypingText("������ �����Դϴ�.", new TextMeshProUGUI[] { teacherText, questionText }));
                }

                // ������ Ǯ��ô� �������� �˻��ϱ� 
                foreach(UserQuizData node in GlobalValue.userQuizDataList)
                {
                    //Debug.Log(GlobalValue.totalTestamentsEng[curQuizList[quizIndex].section]);
                    if(node.sectionName == GlobalValue.totalTestamentsEng[curQuizList[quizIndex].section]) // ( ���⼭ ������ )
                    { 
                        for(int i =0; i< node.quizIdArray.Length; i++)
                        {
                            // �̹� Ǯ� �������...
                            if (curQuizList[quizIndex].id == node.quizIdArray[i])
                            {
                                recentResultText.gameObject.SetActive(true);
                                if(node.quizCorrectArray[i] == true)
                                {
                                    recentResultText.text = "������ ���� ����";
                                }
                                else
                                {
                                    recentResultText.text = "������ Ʋ�ȴ� ����";
                                }
                                break;
                            }
                        }
                    }
                }

                // �ֱ� Ǭ ��� �ؽ�Ʈ�� �����ִٸ� ó�� Ǯ��� �����̴�.
                if(recentResultText.gameObject.activeSelf == false)
                {
                    newText.gameObject.SetActive(true);
                }

                quizState = QuizState.Intro;
            }
            #endregion

            #region 2. ���� ���ϱ�
            if (quizState == QuizState.Intro && prevQuizState != quizState)
            {
                if(isDialEnd)
                {
                    // ��� ���� �̺�Ʈ
                    for (int i = 0; i < FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].QuizEvent(curQuizList[quizIndex]);
                    }
                    
                    // ��Ʈ�� ���� �� ���� ��������
                    isDialEnd = false; // ��ȭ����
                    teacherText.text = "";
                    ProgressIntro(quizIndex);
                    prevQuizState = quizState;
                    quizNum.text = (quizIndex + 1) + " / " + curQuizList.Count;
                    if (GlobalValue.referenceArray.Length > curQuizList[quizIndex].reference)
                    {
                        refText.text = GlobalValue.referenceArray[curQuizList[quizIndex].reference];
                        refText.font = refFontAssets[curQuizList[quizIndex].reference];
                    }
                }
            }

            if(quizState == QuizState.Intro && prevQuizState == quizState)
            {
                // �������� �������� Ȯ��
                if(isDialEnd)
                {
                    isDialEnd = false; // ��ȭ����
                    StartCoroutine(TypingText("�����ϱ��?", new TextMeshProUGUI[] { teacherText }, false, false));
                    quizState = QuizState.Ongoing;

                    for (int i = 0; i < FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].SetFindAnswer(curQuizList[quizIndex].quizType);
                    }
                }
            }
            #endregion

            #region 3. ���� ���� Ǯ�� (Ÿ�̸ӽ���)
            if (quizState == QuizState.Ongoing && prevQuizState != quizState)
            {
                if(isDialEnd)
                {
                    //for(int i =0; i<4; i++)
                    //{
                    //    Debug.Log(curQuizList[quizIndex].objective[i]);
                    //}
                    // �ѹ���
                    // ��ư
                    if(curQuizList[quizIndex].quizType == false)
                    { 
                        ShowObjectiveBtn(quizIndex);
                    }
                    else
                    {
                        GenerateSA_Keyword();
                        EmptyVirtualIF();
                        ShowVirtualKeyboard(true);
                        skipBtn.gameObject.SetActive(true);
                    }
                    //for (int i = 0; i < 4; i++)
                    //{
                    //    Debug.Log(curQuizList[quizIndex].objective[i]);
                    //}
                    //StartCoroutine(AIShouting());

                    // ���ѽð� �ֱ� (40��)
                    quizTimer = maxTime;

                    prevQuizState = quizState;
                }
            }
            #endregion

            #region 4. ����Ǯ�� Ÿ�̸� ���� �� ���� �˷��ֱ�
            if (quizState == QuizState.Ongoing && prevQuizState == quizState)
            {
                if(curQuizList[quizIndex].quizType == true)// �ܴ�� �� ���� ����
                {
                    //Debug.Log(virtualText.text);

                    //Debug.Log(virtualIF.text.Length);
                    //Debug.LogWarning(VirtualKeyboard.MaxTextCount);

                    string answerText = virtualIF.text;
                    for(int z= 0; z < curQuizList[quizIndex].saAnswers[0].Length; z++)
                    {
                        if(curQuizList[quizIndex].saAnswers[0][z] == ' ')
                        {
                            if(z < answerText.Length)
                            {
                                answerText = answerText.Insert(z, " ");
                            }
                        }
                    }
                    if (answerText.Length > 12)
                    {
                        answerText = answerText.Substring(0, 10) + "...";
                    }

                    if (answerText.Length > 0)
                        playerText.text = answerText + " !!";
                    else
                        playerText.text = "";

                    for (int i = 0; i < saKeyList.Count; i++)
                    {
                        saKeyList[i].text = "";
                        if (i < virtualIF.text.Length)
                        {
                            saKeyList[i].text = virtualIF.text[i].ToString();
                        }
                    }
                }
                

                if (quizTimer < 3.0f && quizTimer > 0.0f)
                {
                    skipBtn.gameObject.SetActive(false);
                }
                // Ÿ�ӿ��� (�ѹ���)
                if (quizTimer <= 0.0f)
                {
                    newText.gameObject.SetActive(false); // ó�� Ǯ��� ���� �ؽ�Ʈ ����
                    recentResultText.gameObject.SetActive(false); // ������ Ǯ��ô� �������� �˷��ִ� �ؽ�Ʈ ����
                    quizTimerText.gameObject.SetActive(false);
                    HideObjectiveBtn();
                    HideVirtualKeyboard();

                    isDialEnd = false; // ��ȭ����
                                       // ���� �ȳ� �ؽ�Ʈ ����

                    // ������ ...(õõ��)
                    string answerStr = "";
                    if (curQuizList[quizIndex].quizType == false)
                        answerStr = curQuizList[quizIndex].objective[curQuizList[quizIndex].answer-1] + " �Դϴ�!!";
                    else
                    {
                        for(int i =0; i < curQuizList[quizIndex].saAnswers.Length; i++)
                        {
                            if(!string.IsNullOrEmpty(answerStr) || !string.IsNullOrWhiteSpace(answerStr))
                            {
                                answerStr += " �Ǵ� ";
                            }

                            answerStr += curQuizList[quizIndex].saAnswers[i];
                        }

                        answerStr += " �Դϴ�!!";
                    }
                    
                    StartCoroutine(TypingAnswerText(answerStr, new TextMeshProUGUI[] { teacherText, questionText }));
                    // ~ �Դϴ�!
                    quizState = QuizState.Result;
                }
            }
            #endregion

            #region 5. ä���ϱ�
            if (quizState == QuizState.Result && quizState != prevQuizState)
            {
                if(isDialEnd)
                {
                    int friendTalentReward = 0; // ģ������ ������ ���� ���� ���� (���� ģ���� +1)
                    int friendHeartReward = 0;  // ��Ʈ�ݷ��� Ư���� ���� ģ������ ������ ���� ���� ���� (���� ģ���� +1)
                    int friendScoreReward = 0;
                    // �ѹ���

                    // ����üũ�ؼ� ������ AI ã��
                    //Debug.Log("���� ������ ��ȣ�� " + mySelAnswer);
                    //Debug.Log("������ " + curQuizList[quizIndex].objective[curQuizList[quizIndex].answer-1]);
                    //Debug.Log("���� ������ ���� " + objectiveBtns[mySelAnswer].TextMeshProLabel.text);
                    //Debug.Log(objectiveBtns[mySelAnswer].TextMeshProLabel.text.Length);
                    //Debug.Log(objectiveBtns[mySelAnswer].TextMeshProLabel.text.Length);
                    // ���� Ʋ�ȴ��� üũ
                    refText.text = "";
                    // ģ���� ���� �������� ��
                    if (quizIndex < curQuizList.Count - 1)
                    {
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            int answerVal = FriendManager.assignedList[i].OpenAnswer();
                            if (answerVal != 1)
                                continue;

                            if (FriendManager.assignedList[i].friend.specialAbility == SpecialAbility.HeartCollector)
                            {
                                int addValue = (FriendManager.assignedList[i].level + curQuizList[quizIndex].level) / 3;
                                friendHeartReward += addValue;
                            }
                            else
                            {
                                int addValue = FriendManager.assignedList[i].level + (curQuizList[quizIndex].level / 2);
                                addValue *= (int)(GetBuffFactor(Buff.Talent) + bonusTalent);
                                friendTalentReward += addValue;
                            }

                            int addScoreVal = FriendManager.assignedList[i].level + (curQuizList[quizIndex].level / 3);
                            addScoreVal = (int)(addScoreVal * bonusScore);
                            friendScoreReward += addScoreVal;
                        }
                    }

                    int answerIdx = 0; // 0�̸� ������, 1�̸� ����, 2�̸� ����
                    ClearSAKeyword();

                    if (mySelAnswer == -1 && curQuizList[quizIndex].quizType == false) // ������ ������ ������ ��� (������ ��쿡�� �̰��� üũ)
                    {
                        Debug.Log("���� ������");
                        answerIdx = 0;
                        inCorrect++;
                        if (inCorrect > 3) // 4�� �̻� Ʋ���� Ż��
                        {
                            quizState = QuizState.End;
                        }
                        StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], false));
                        // O, X ǥ��
                        answerNodeList[quizIndex].correctImg.sprite = answerSprite[1];
                        StartCoroutine(answerNodeList[quizIndex].IPlayChildAnimOn());

                        // ���� ���� (����)
                        CorrectEffect(false);
                        
                        for(int i =0; i < quizLife.Length; i++)
                        {
                            if (quizLife[i].activeSelf == true)
                            { 
                                quizLife[i].SetActive(false);
                                break;
                            }
                        }

                        // ģ���� ����
                        // �޶�Ʈ ���� ��� ���� (������ �����ع����� ���� ����� �ߺ� ���� �Ǿ����)
                        earnTalent += friendTalentReward;
                        earnHeart += friendHeartReward;
                        earnScore += friendScoreReward;
                        if(friendTalentReward > 0)
                            GetQuizTalent(friendTalentReward, quizTalentTr, quizTalentText, earnTalent, quizTalentEmitterPos);
                        if (friendHeartReward > 0)
                            GetQuizHeart(friendHeartReward, quizHeartTr, quizheartText, earnHeart, quizTalentEmitterPos);
                        if (friendScoreReward > 0)
                            StartCoroutine(IGetScoreEffect(friendScoreReward));
                    }
                    else
                    {
                        bool a_IsAnswer = false;

                        // ������ ä��
                        if (curQuizList[quizIndex].quizType == false)
                        {
                            if(mySelAnswer == curQuizList[quizIndex].answer - 1)
                                a_IsAnswer = true;
                        }

                        // �ܴ�� ä��
                        if (curQuizList[quizIndex].quizType == true)
                        {
                            for(int i =0; i < curQuizList[quizIndex].saAnswers.Length; i++)
                            {
                                if (virtualIF.text == curQuizList[quizIndex].saAnswers[i].Replace(" ", string.Empty))
                                    a_IsAnswer = true;
                            }
                        }

                        if (!a_IsAnswer)
                        {
                            answerIdx = 1;

                            // ���� Ʋ�ȴٸ�...
                            Debug.Log("����");

                            // ���� ���⼭ �ٷ� ������ ����
                            //quizState = QuizState.End;

                            // Ʋ��Ƚ�� ����
                            inCorrect++;
                            if(inCorrect > 3) // 4�� �̻� Ʋ���� Ż��
                            {
                                quizState = QuizState.End;
                            }

                            StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], false));

                            // O, X ǥ��
                            answerNodeList[quizIndex].correctImg.sprite = answerSprite[1];

                            // ���� ���� (����)
                            CorrectEffect(false);
                            for (int i = 0; i < quizLife.Length; i++)
                            {
                                if (quizLife[i].activeSelf == true)
                                {
                                    quizLife[i].SetActive(false);
                                    break;
                                }
                            }
                            // ģ���� ����
                            earnTalent += friendTalentReward;
                            earnHeart  += friendHeartReward;
                            earnScore += friendScoreReward;

                            if(friendTalentReward > 0)
                                GetQuizTalent(friendTalentReward, quizTalentTr, quizTalentText, earnTalent, quizTalentEmitterPos);
                            if (friendHeartReward > 0)
                                GetQuizHeart(friendHeartReward, quizHeartTr, quizheartText, earnHeart, quizTalentEmitterPos);
                            if (friendScoreReward > 0)
                                StartCoroutine(IGetScoreEffect(friendScoreReward));
                        }
                        else
                        {
                            answerIdx = 2;

                            // ���� �¾Ҵٸ�...
                            Debug.Log("����");

                            // �޶�Ʈ
                            int AddTalentValue = (int)( ( ( (quizIndex + 1) - inCorrect) + (curQuizList[quizIndex].level * 2) ) * bonusTalent);

                            // ���� ��� ����
                            AddTalentValue = (int)(AddTalentValue * GetBuffFactor(Buff.Talent));

                            // + ���� ģ���� ����
                            AddTalentValue += friendTalentReward;

                            // 보상 계산용 CBL 상한선 40 (CBL 자체는 변경하지 않음)
                            int rewardCBL = Mathf.Min(GlobalValue.userData.CBL, 40);

                            // 점수
                            int AddScoreValue = (int)( ( ( (quizIndex + 1) - inCorrect) + (rewardCBL - 1) ) * bonusScore);

                            if (rewardCBL > 30)
                            {
                                float cblVal = rewardCBL - 30;
                                cblVal *= 0.01f;
                                AddScoreValue += (int)(AddScoreValue * cblVal);
                            }

                            Debug.Log(AddScoreValue);
                            Debug.Log(bonusScore);

                            // + 배치 친구의 보상
                            AddScoreValue += friendScoreReward;
                            Debug.Log(friendScoreReward);


                            earnScore += AddScoreValue;
                            earnTalent  += AddTalentValue;
                            earnHeart   += friendHeartReward;
                            //Debug.LogWarning(AddScoreValue);
                            //Debug.LogWarning(friendScoreReward);

                            // ([퀴즈진행 관련 보상 분](퀴즈번호 - 틀린수) + [도전레벨 관련 보상 배율](도전레벨-1)*2) * bonusExp
                            earnExp += (int)(((quizIndex+1 - inCorrect) + ((rewardCBL - 1) * 2)) * bonusExp);
                            //Debug.Log(earnExp);
                            StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], true));
                            // ���� ȹ�� ����
                            if(AddTalentValue > 0)
                                GetQuizTalent(AddTalentValue, quizTalentTr, quizTalentText, earnTalent, quizTalentEmitterPos);
                            if (friendHeartReward > 0)
                                GetQuizHeart(friendHeartReward, quizHeartTr, quizheartText, earnHeart, quizTalentEmitterPos);
                            if (AddScoreValue > 0)
                                StartCoroutine(IGetScoreEffect(AddScoreValue));
                            // ���� ���� (����)
                            if (quizIndex < curQuizList.Count-1)
                            {
                                CorrectEffect(true);
                            }
                            else
                            {
                                // ������ ���� ����
                                particleCorrectSmoke.Play();
                                particleCorrectText.Play();
                                particleCorrectTwinle.Play();
                            }

                            // O, X ǥ��
                            answerNodeList[quizIndex].correctImg.sprite = answerSprite[0];
                        }

                        // O, X �����Ű��
                        StartCoroutine(answerNodeList[quizIndex].IPlayChildAnimOn());
                    }

                    // �ο����� (������ ������ ��� �ο����� ����, 4�� Ʋ���� �������� ��� �ο����� ����.)
                    if (curQuizList[quizIndex].addDscp != null && curQuizList[quizIndex].addDscp.Length > 0 && (quizIndex < curQuizList.Count-1) && (inCorrect < 4) )
                    {
                        isDialEnd = false;
                        string addDscpStr =curQuizList[quizIndex].addDscp;
                        StartCoroutine(TypingAddDispText(addDscpStr, new TextMeshProUGUI[] { questionText }));
                    }
                    else
                    {
                        // ���� ���� �ƴ� ���
                        if (quizState != QuizState.End)
                        { 
                            isDialEnd = false;
                            string tempStr = "";
                            
                            // �������� ���
                            if (inCorrect > 3)
                            {
                                GlobalValue.HapticVibration();

                                tempStr = "�ƽ��Ե� 3���̻� ������ Ʋ���̽��ϴ�...\n�� ������ �غ��ؼ� ������ �����غ��ƿ�!";
                            }
                            else
                            { 
                                // ��� ������ �� Ǯ���� ������� ���...
                                if(curQuizList.Count == quizIndex+1)
                                { 
                                    if (inCorrect == 0)
                                    {
                                        GlobalValue.Vibration();

                                        tempStr = "��!!! ��� ������ �����̾��!\n����Ѱɿ�? �� �⼼�� ���� ��� ������ƿ�!";
                                        // ����Ʈ ����ȹ��
                                        
                                        // ����Ʈ ����
                                        particlePassTop.rateOverTime = 300;
                                        particlePassTop.Play();
                                        particlePassLeft.Play();
                                        particlePassRight.Play();
                                        particleHighlightAllPass.Play();

                                        SoundManager.instance.PlaySFXSound(SFX.perfectResult_Yay);
                                        SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Cheer, 0.8f);
                                        SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Fanfare, 0.5f);
                                    }
                                    else if(inCorrect <= 3)
                                    {
                                        StartCoroutine(GlobalValue.IMultipleVibration(2));
                                        tempStr = "��! �� " + (curQuizList.Count - inCorrect) + "������ �����̾��!\n���� ����� ������!";
                                        // ��� ����ȹ��

                                        // ����Ʈ ����
                                        particlePassTop.rateOverTime = 100;
                                        particlePassTop.Play();
                                        particleHighlightPass.Play();

                                        SoundManager.instance.PlaySFXSound(SFX.goodResult_Yay);
                                        SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.goodResult_Fanfare, 0.5f);
                                    }
                                }
                                else // ��� �������� ���
                                {
                                    if(answerIdx == 0)
                                    {
                                        GlobalValue.HapticVibration();

                                        tempStr = "��Ÿ���Ե�... ������ �����̴��� ������ ������ ���ϼ̽��ϴ�.";
                                    }
                                    else if(answerIdx == 1)
                                    {
                                        GlobalValue.HapticVibration();

                                        tempStr = "�����Դϴ�... ���� ������ �� Ǯ��ƿ�!";
                                    }
                                    else
                                    {
                                        GlobalValue.Vibration();

                                        tempStr = "�����Դϴ�! ���� ���� �غ����ּ���!";
                                    }
                                }
                            }

                            StartCoroutine(TypingAddDispText(tempStr, new TextMeshProUGUI[] { teacherText, questionText}));
                        }
                        else // 4���� Ʋ���� ������ ���
                        {
                            isDialEnd = false;
                            string tempStr = "�ƽ��Ե� 3���̻� ������ Ʋ���̽��ϴ�...\n������ �غ��ؼ� ���� ��ȸ�� ����غ��ƿ�!";

                            StartCoroutine(TypingAddDispText(tempStr, new TextMeshProUGUI[] { teacherText, questionText }));

                            // ����Ʈ ����
                            particleRain.Play();

                            SoundManager.instance.PlaySFXSound(SFX.failResult_Fanfare);
                            SoundManager.instance.PlaySFXSound(SFX.failResult_Thunder);
                        }
                    }

                    if(quizState != QuizState.End) 
                        prevQuizState = quizState; // ������ ��쿡�� �Ʒ��� ���μ����� ��ģ��. Ʋ���� ��쿣 �ٷ� End ���μ����� �ǳʶڴ�.
                }
            }
            #endregion

            #region 6. ���� ������

            // ��� ��� ��Ǯ���� ��쳪 ������ ���... (������ Ʋ������ �� ������ ��ġ�� ����)
            if (quizState == QuizState.Result && quizState == prevQuizState)
            {
                if (isDialEnd)
                {
                    EmptyPlayerDialogue();
                    for (int i = 0; i < FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].EmptyDialogue();
                    }
                    mySelAnswer = -1;
                    quizIndex++;
                    if (quizIndex >= curQuizList.Count) // 1. ��� ��� �� Ǯ���� ���...
                    {
                        quizState = QuizState.End;
                        // ������
                    }
                    else
                    {
                        isDialEnd = false;
                        quizState = QuizState.None;
                        // ���� ���� Ǯ��
                    }
                }
            }

            if(quizState == QuizState.End && quizState != prevQuizState)
            {
                // ���â �����ְ� �κ�ȭ������...
                if (isDialEnd == true)
                {
                    int updateLevel = 1;

                    if(inCorrect == 0) // ����Ʈ ��Ʈ
                    {
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(0);
                        }
                    }
                    else if(inCorrect <= 3) // �Ϲ� ��� ��Ʈ
                    {
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(1);
                        }
                    }

                    if (inCorrect > 3) // ���� (���߿� ���� ���� ����� �� �ְ�)
                    {
                        StartCoroutine(RequestUpdateEndGame(earnExp, earnScore, updateLevel, earnTalent, quizIndex, 0, GlobalValue.userData.CBL));

                        // Ż�� ��Ʈ
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(2);
                        }

                    }
                    else
                    {
                        // ���
                        StartCoroutine(RequestUpdateEndGame(earnExp, earnScore, updateLevel, earnTalent, quizIndex, 1, GlobalValue.userData.CBL));
                    }

                    // ����ü ����ġ, ���� �߰�
                    if(GlobalValue.userData.churchNo > 1)
                        StartCoroutine(IDevotionChurch(earnScore, earnExp, GlobalValue.userData.churchNo));
                    
                    DecreaseBuff(Buff.Talent);
                    ShowResultPopUp(curQuizList.Count, curQuizList.Count - inCorrect, earnScore, earnExp, earnTalent, quizIndex, earnHeart);
                    StartCoroutine(GlobalValue.IGetUserQuizData());
                    PlayLobbyBGM();
                    // ���� �ʱ�ȭ
                    earnExp = 0;
                    earnScore  = 0;
                    earnTalent = 0;
                    gameState = GameState.Ready;
                    prevGameState = GameState.Ready;
                    quizState = QuizState.None;
                    prevQuizState = QuizState.None;
                    inCorrect = 0;
                    quizIndex = 0;
                }
            }
            #endregion
        }
        #endregion

        #region Ÿ�̸�
        if (quizTimer > 0.0f)
        {
            quizTimer -= Time.deltaTime;
            quizTimerText.gameObject.SetActive(true);
            quizTimerText.text = ((int)quizTimer).ToString();

            if((int)quizTimer != prevQuizTimer)
            {
                if((int)quizTimer == 10)
                {
                    SoundManager.instance.PlaySFXSound(SFX.timerQuiz);
                }

                // ���� ������ 8�� ����, 6�� �̻��� ��, ¦���ʶ��
                if((int)quizTimer % 2 == 0 && quizTimer < (maxTime-8))
                {
                    // �ֱ����� �нú� Ư�� �ɷ¿� ���� �Լ� ȣ��
                    for(int i =0; i< FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].PassiveSpecialAbilityQuiz_Periodic();
                    }
                }
                prevQuizTimer = (int)quizTimer;
            }
        }
        #endregion
    }
    // ���� �����ϱ�
    public void CorrectEffect(bool isCorrect)
    {
        if(isCorrect)
        {
            // ���� ���� (����)
            particleDefCorrectText.sprite = correctTextSpr[0];
            SoundManager.instance.PlaySFXSound(SFX.correct);
        }
        else
        {
            // ���� ���� (����)
            particleDefCorrectText.sprite = correctTextSpr[1];
            SoundManager.instance.PlaySFXSound(SFX.incorrect);
        }
        SoundManager.instance.PlaySFXSound(SFX.pop);
        particleDefCorrect.Play();
    }
    IEnumerator IUpdatePlayTime()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_PlayTime", GlobalValue.playTime.ToString());

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdatePlayTimeUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
            }
        }
    }
    IEnumerator IDevotionChurch(int score, int exp, int churchNo) // ���� Ǯ������ ����ü�� ����, ����ġ �⿩�ϱ�
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Score", score);
        form.AddField("Input_Exp", exp);
        form.AddField("Input_ChurchNo", churchNo);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.DevotionToChurchUrl, form);
        
        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
            }
        }
    }
    IEnumerator IResetCL()
    {
        // �� ���� ���ῡ ����� ��� �������ڸ��� ���� ���������� 1 ���ҽ�Ų��. (���� ��� ��� Ǯ�� ���������� ������� �����ϰ� �ȴ�.)
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nick", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ResetCLUrl, form);

        yield return www.SendWebRequest();

        yield break;
    }
    void CalculateBonusRate()
    {
        bonusScore = 1;
        bonusExp = 1;
        bonusTalent = 1;
        
        // ���� ������ ������ ��ġ�� ģ������ �ɷ�ġ
        foreach(UserFriend friend in GlobalValue.userFriendList)
        {
            if(friend.deskIndex > 1)
            {
                for(int i =0; i < GlobalValue.friendList.Count; i++)
                {
                    if(GlobalValue.friendList[i].no == friend.friendId)
                    {
                        Friend tempFriend = GlobalValue.friendList[i];

                        if(tempFriend.gameAbility != null)
                        { 
                            int gaCount = tempFriend.gameAbility.Length;

                            for(int j =0; j < gaCount; j++)
                            {
                                // ��Ʈ �ɷ�ġ�� ���⼭���� ����... ���� ���ӽ�, ģ���� �����ø��� ���ΰ�ħ

                                if(tempFriend.gameAbility[j].type == GameAbilityType.ExpBonus)
                                {
                                    float addValue = (tempFriend.gameAbility[j].startValue + (((tempFriend.gameAbility[j].endValue - tempFriend.gameAbility[j].startValue) / 9) * (friend.level-1))) / 100;
                                    bonusExp += bonusExp * addValue;
                                }
                                else if(tempFriend.gameAbility[j].type == GameAbilityType.ScoreBonus)
                                {
                                    float addValue = (tempFriend.gameAbility[j].startValue + (((tempFriend.gameAbility[j].endValue - tempFriend.gameAbility[j].startValue) / 9) * (friend.level - 1))) / 100;
                                    bonusScore += bonusScore * addValue;
                                }
                                else if(tempFriend.gameAbility[j].type == GameAbilityType.TalentBonus)
                                {
                                    float addValue = (tempFriend.gameAbility[j].startValue + (((tempFriend.gameAbility[j].endValue - tempFriend.gameAbility[j].startValue) / 9) * (friend.level - 1))) / 100;
                                    bonusTalent += bonusTalent * addValue;
                                }
                            }
                        }
                    }
                }
            }
        }

        // ����ü�� ���ԵǾ� �ִٸ�...
        if(GlobalValue.userData.churchNo > 1)
        {
            Community myCommu = new Community();
            for (int i = 0; i < GlobalValue.communityList.Count; i++)
            {
                if (GlobalValue.communityList[i].no == GlobalValue.userData.churchNo)
                {
                    myCommu = GlobalValue.communityList[i];
                }
            }
            GameAbility[] gaNode = myCommu.gameAbility;
            
            for (int i =0; i < gaNode.Length; i++)
            {
                switch(gaNode[i].type)
                {
                    // ����ġ ���ʽ�
                    case GameAbilityType.ExpBonus :
                    { 
                        float addValue = gaNode[i].startValue / 100;
                        bonusExp += bonusExp * addValue;
                        break;
                    }

                    // ���� ���ʽ�
                    case GameAbilityType.ScoreBonus:
                    { 
                        float addValue = gaNode[i].startValue / 100;
                        bonusScore += bonusScore * addValue;
                        break;
                    }
                    // �޶�Ʈ ���ʽ�
                    case GameAbilityType.TalentBonus:
                    { 
                        float addValue = gaNode[i].startValue / 100;
                        bonusTalent += bonusTalent * addValue;
                        break;
                    }
                }
            }
        }

        //Debug.Log(bonusExp);
    }
    IEnumerator RequestUpdateEndGame(int p_Exp, int p_Score, int p_Level, int p_Talent, int quizNum, int increaseCL, int cl)
    {
        if(increaseCL == 1)
        {
            GlobalValue.dailyPass++;
            PlayerPrefs.SetInt("DailyPass_" + GlobalValue.userData.id, GlobalValue.dailyPass);
        }
        // �켱 �ְ����� �ʱ�ȭ�ؾ��ϴ��� Ȯ�κ���
        WWWForm form = new WWWForm();
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateRegularData, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                form = new WWWForm();
                form.AddField("Input_id", GlobalValue.userData.id);
                form.AddField("Input_nick", GlobalValue.userData.nickName);
                form.AddField("Input_exp", p_Exp);
                form.AddField("Input_level", p_Level);
                form.AddField("Input_score", p_Score);
                form.AddField("Input_talent", p_Talent);
                form.AddField("Input_quizNum", quizNum);
                form.AddField("Input_clear", increaseCL); // 1�̸� �������� ����, 0�̸� 1 ����
                form.AddField("Input_chanllengeLevel", cl);

                www = UnityWebRequest.Post(GlobalValue.RequestUpdateEndQuiz, form);

                yield return www.SendWebRequest();

                if (www.error == null)
                {
                    sz = enc.GetString(www.downloadHandler.data);
                    if (sz.Contains("UpdateSuccess"))
                    {
                        // ����
                        StartCoroutine(IGetUserData());
                        yield break;
                    }
                    else
                    {
                        // ���� �޾ƿ��� ����
                    }
                }
            }
        }
    }
    public AnimationCurve animCurve;
    void GetScore(int value)
    {

    }
    IEnumerator IGetScoreEffect(int value)
    {
        float timer;
        float scale;
        int prevValue;
        string temp;
        
        Instantiate(getScorePrefab, GameObject.Find("View - QuizHeader").transform).GetComponent<GetRewardMsg>().getValueText.text = value.ToString("#,##0");

        timer = 0.0f;

        while (true)
        {
            scale = animCurve.Evaluate(timer);
            quizScoreText.rectTransform.localScale = Vector2.one * scale;

            if (timer > 1.0f)
            { 
                temp = quizScoreText.text.Replace(",", "");
                prevValue = int.Parse(temp);
                prevValue += value;
                quizScoreText.text = prevValue.ToString("#,##0");

                break;
            }

            timer += Time.deltaTime * 30;

            yield return null;
        }
    }
    ParticleImage GetEffect(Transform parentTr)
    {
        int childCount = parentTr.childCount;
        for(int i =0; i < childCount; i++)
        {
            ParticleImage node = parentTr.GetChild(i).GetComponent<ParticleImage>();
            if (node.isPlaying)
                continue;

            return node;
        }

        ParticleImage temp = Instantiate(parentTr.GetChild(0), parentTr).GetComponent<ParticleImage>();
        temp.transform.parent = parentTr;
        return temp;
    }

    List<int> addTalentIdx = new List<int>();
    List<TextMeshProUGUI> addTalentTextList = new List<TextMeshProUGUI>();
    public void AddTalentList(int val, TextMeshProUGUI text)
    {
        addTalentIdx.Add(val);
        addTalentTextList.Add(text);
    }
    public void GetQuizTalent(int value, Transform imgTr, TextMeshProUGUI text, int finalVal, Transform emitterTr) // ����� �޶�Ʈ�� ȹ���� ��
    {
        int under100 = value % 100;
        int upper100 = value / 100;

        if (under100 == 0 && upper100 > 0)
        {
            under100 = 100;
            upper100 -= 1;
        }

        if (under100 > 0)
        {
            // ���� �޾� �� ���ڸ�ŭ �ø��� ����
            ParticleImage particle = GetEffect(particleGetTalentParentTr);
            particle.SetBurst(0, 0, under100);
            particle.emitterConstraintTransform = emitterTr;
            particle.attractorTarget = imgTr;
            particle.onAnyParticleFinished.RemoveAllListeners();
            particle.raycastTarget = false;
            //particle.onAnyParticleFinished.RemoveAllListeners();
            particle.onAnyParticleFinished.AddListener(() =>
            {
                //TalentIncreaseEffect(text);
                AddTalentList(1, text);
                imgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });
            //particle.onLastParticleFinished.RemoveAllListeners();
            particle.onLastParticleFinished.AddListener(() =>
            {
                //EndTalentIncreaseEffect(text, finalVal);
                imgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });

            particle.Play();
        }
        if (upper100 > 0)
        {
            // ���� �޾� �� ���ڸ�ŭ �ø��� ����
            ParticleImage particle = GetEffect(particleGetTalent100ParentTr);
            particle.SetBurst(0, 0, upper100);
            particle.emitterConstraintTransform = emitterTr;
            particle.attractorTarget = imgTr;
            particle.onAnyParticleFinished.RemoveAllListeners();
            particle.raycastTarget = false;

            //particle.onAnyParticleFinished.RemoveAllListeners();
            particle.onAnyParticleFinished.AddListener(() =>
            {
                AddTalentList(100, text);
                //Talent100IncreaseEffect(text);
                imgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
            });
            //particle.onLastParticleFinished.RemoveAllListeners();
            particle.onLastParticleFinished.AddListener(() =>
            {
                //EndTalentIncreaseEffect(text, finalVal);
                imgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
            });

            particle.Play();
        }

        // ���� �޾� �� ���ڸ�ŭ �ø��� ����
        //ParticleImage particle = particleGetTalent.GetComponent<ParticleImage>();
        //particle.SetBurst(0, 0, value);
        //particle.emitterConstraintTransform = emitterTr;
        //particle.attractorTarget = imgTr;
        //particle.onAnyParticleFinished.RemoveAllListeners();
        //particle.onAnyParticleFinished.AddListener(() =>
        //{
        //    TalentIncreaseEffect(text);
        //    imgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
        //});
        //particle.onLastParticleFinished.RemoveAllListeners();
        //particle.onLastParticleFinished.AddListener(() =>
        //{
        //    EndTalentIncreaseEffect(text, finalVal);
        //    imgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
        //});

        //particle.Play();
    }
    public void GetQuizHeart(int value, Transform imgTr, TextMeshProUGUI text, int finalVal, Transform emitterTr) // ����� ��Ʈ�� ȹ���� ��
    {
        // ���� �޾� �� ���ڸ�ŭ �ø��� ����
        ParticleImage particle = GetEffect(particleGetHeartParentTr);
        particle.SetBurst(0, 0, value);

        particle.attractorTarget = imgTr;
        particle.emitterConstraintTransform = emitterTr;

        particle.onAnyParticleFinished.RemoveAllListeners();
        particle.onAnyParticleFinished.AddListener(() =>
        {
            HeartIncreaseEffect(text);
            imgTr.GetComponent<ParticleReact>().DelegateGainEffectCo();
        });
        particle.onLastParticleFinished.RemoveAllListeners();
        particle.onLastParticleFinished.AddListener(() =>
        {
            EndHeartIncreaseEffect(text, finalVal);
            imgTr.GetComponent<ParticleReact>().DelegateStopGainEffectCo();
        });

        particle.Play();
    }
    public void TalentIncreaseEffect(TextMeshProUGUI text)
    {
        string temp = text.text.Replace(",","");
        int prevValue = int.Parse(temp);
        prevValue++;
        text.text = prevValue.ToString("#,##0");
        GlobalValue.HapticVibration();
        SoundManager.instance.PlaySFXSound(SFX.talent);
    }
    void Talent100IncreaseEffect(TextMeshProUGUI text)
    {
        string temp = text.text.Replace(",", "");
        int prevValue = int.Parse(temp);
        prevValue += 100;
        text.text = prevValue.ToString("#,##0");
        GlobalValue.HapticVibration();
        SoundManager.instance.PlaySFXSound(SFX.talent);
    }
    public void EndTalentIncreaseEffect(TextMeshProUGUI text, int finalVal)
    {
        text.text = finalVal.ToString("#,##0");
    }
    public void HeartIncreaseEffect(TextMeshProUGUI text)
    {
        string temp = text.text.Replace(",", "");
        int prevValue = int.Parse(temp);
        prevValue++;
        text.text = prevValue.ToString("#,##0");
        GlobalValue.HapticVibration();
        SoundManager.instance.PlaySFXSound(SFX.heart);
    }
    public void EndHeartIncreaseEffect(TextMeshProUGUI text, int finalVal)
    {
        text.text = finalVal.ToString("#,##0");
    }
    public void PlayLobbyBGM()
    {
        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.Lobby));
    }
    public void PlayQuizBGM()
    {
        StartCoroutine(GameObject.Find("GlobalValue").GetComponent<GlobalValue>().ChangeBGM(Menu.Quiz));
    }
    // �������� ���۹�ư Ŭ���� �����Լ�, �Ű������� �ش����� ��������
    public int SetBibleQuiz(int p_CL)
    {

        // 1. ���������� ���� �������� ��������.
        // 2. ����ڷ����� ���������� ������������ ���� ���� ��������.

        int minLv  = 1;  // ���� �ּ� ���̵�
        int maxLv  = p_CL;  // ���� �ִ� ���̵�

        if (maxLv <= 10)
        {
            minLv = maxLv - 3;
        }
        else if (maxLv > 10 && maxLv <= 15)
        {
            minLv = 5;
        }
        else if (maxLv > 16 && maxLv <= 20)
        {
            minLv = 10;
        }
        else if (maxLv > 20 && maxLv <= 25)
        {
            minLv = 15;
        }
        else if (maxLv > 25 && maxLv < 30)
        {
            minLv = 15;
        }
        else if (maxLv >= 30)
            minLv = 20;

        if (p_CL > 30)
            minLv = 25;

        if (minLv < 1)
            minLv = 1;

        //int num    = GlobalValue.userData.CBL + 9;  // ���� ���� ��
        int num = 10 + ((GlobalValue.userData.CBL - 1) / 5) - 3;  // ���� ���� ��
        if (num > 12)
            num = 12;
        //maxLv += (int)(GlobalValue.userData.level / 100.0f);

        if (maxLv > 30) // �ִ� ���̵� ����
            maxLv = 30;

        List<Quiz> nodeList = new List<Quiz>();
        int minIndex = -1;   // �ּ� ���̵� ù��° ������ �ε���
        int count = 0;       // ���̵� ���� ���� ���� ����
        int index = 0;

        foreach(Quiz node in GlobalValue.bibleQuizList)
        {
            if ((node.level > maxLv) || (count >= GlobalValue.bibleQuizList.Count - 1))
            {
                break;
            }

            if (node.level >= minLv)
            {
                if(minIndex < 0)
                    minIndex = index;

                count++;
            }

            index++;
        }

        int length = GlobalValue.bibleQuizList.Count; // �� ������ ��

        if (length - minIndex < count)
            return -1;

        if (minIndex < 0)
            return -1;

        nodeList = GlobalValue.bibleQuizList.GetRange(minIndex, count); // �߶� ����

        curQuizList = new List<Quiz>();

        if(nodeList.Count < num) // �߶� ������ ������ �����ؾ��� ������ ������ ���ٸ�
        {
            num = nodeList.Count;
        }

        #region ���� �̱�
        // ���� ���� ������ ���� ���� �̱�

        int fixedLevel_Idx = (int)(num * 0.65f); // ���� ���̵��� ��� �ּ� 65%�� ������ �� �ֵ���...

        if(p_CL > 30)
        {
            fixedLevel_Idx = (int)(num * 0.7f);
        }
        if(p_CL < 10)
        {
            fixedLevel_Idx = (int)(num * 0.8f);
        }

        // 1. N%�� ��� �ش� ���̵����� ���� ��������
        for (int i = 0; i < fixedLevel_Idx;)
        {
            int addIdx = Random.Range(0, nodeList.Count);

            if(nodeList[addIdx].level == maxLv)
            {
                curQuizList.Add(nodeList[addIdx]);
                nodeList.RemoveAt(addIdx);

                i++;
            }
        }

        // 2. ������ ���� �̱�
        for(int i = fixedLevel_Idx; i < num; i++)
        {
            int addIdx = Random.Range(0, nodeList.Count);
            curQuizList.Add(nodeList[addIdx]);
            nodeList.RemoveAt(addIdx);
        }

        // 3. ���� ���̵� ������ �迭
        curQuizList.Sort(CompLevelASC);

        // 4. 10% �������� 70%�������� �迭 ����
        int minIdx = (int)(curQuizList.Count * 0.0f);
        int maxIdx = (int)(curQuizList.Count * 0.7f);

        for (int i = minIdx; i < maxIdx; i++)
        {
            int randIdx = Random.Range(minIdx, maxIdx + 1);
            //Debug.Log(curQuizList[i].level + " <-> " + curQuizList[randIdx].level);

            Quiz tempQuiz = curQuizList[randIdx];
            curQuizList[randIdx] = curQuizList[i];
            curQuizList[i] = tempQuiz;

            //Debug.Log(curQuizList[i].level + " <-> " + curQuizList[randIdx].level);
            //Debug.Log("-------------------------");
        }
        #endregion

        #region �ܴ�� ���� �ֱ�
        List<Quiz> nodeListSA = new List<Quiz>();
        int saMinIndex = -1;
        int saCount = 0;
        for(int i =0; i < GlobalValue.bibleQuizSAList.Count; i++)
        {
            Quiz node = GlobalValue.bibleQuizSAList[i];

            if (node.level > maxLv)
            {
                break;
            }

            if (node.level >= minLv)
            {
                if (saMinIndex < 0)
                    saMinIndex = i;

                saCount++;
            }
        }

        nodeListSA = GlobalValue.bibleQuizSAList.GetRange(saMinIndex, saCount); // �߶� ����
        bool isOnePick = false;
        for (int i = 0; i < 3;)
        {
            int randIdx = Random.Range(0, nodeListSA.Count);

            // �� ������ ���� ���̵��� ������ ���̵���...
            if(isOnePick == false)
            {
                if (nodeListSA[randIdx].level == maxLv)
                {
                    curQuizList.Add(nodeListSA[randIdx]);
                    //curQuizList.Insert(0, nodeListSA[randIdx]);
                    nodeListSA.RemoveAt(randIdx);
                    isOnePick = true;
                    num++;
                    i++;
                }
            }
            else
            {
                curQuizList.Insert(curQuizList.Count-1 , nodeListSA[randIdx]);
                //curQuizList.Insert(0, nodeListSA[randIdx]);
                nodeListSA.RemoveAt(randIdx);
                num++;
                i++;
            }
        }
        #endregion

        #region ��� ���� ��� ����
        // ��ܿ� �¾Ҵ��� Ʋ�ȴ��� ǥ���ϴ°� ����
        int childCount = answerTr.childCount;
        for(int i =0; i< childCount; i++)
        {
            Destroy(answerTr.GetChild(i).gameObject);
        }
        answerNodeList.Clear();
        for (int i =0; i < num; i++)
        {
            AnswerNode node = Instantiate(answerNode, answerTr).GetComponent<AnswerNode>();
            node.timer = i * 0.2f;
            answerNodeList.Add(node);
        }
        #endregion

        //for (int i = 0; i < curQuizList.Count; i++)
        //    Debug.LogWarning("Level : " + curQuizList[i].level);
        //curQuizList.Insert(0, GlobalValue.bibleQuizSAList[0]);

        return num;
    }
    int CompLevelASC(Quiz a, Quiz b)
    {
        // ��������(ASC)
        return a.level.CompareTo(b.level);
    }
    void EmptyPlayerDialogue()
    {
        GameObject[] allPlayers = GameObject.FindGameObjectsWithTag("Player");
        
        for(int i =0; i<allPlayers.Length; i++)
        {
            allPlayers[i].GetComponent<PlayerController>().answerText.text = "";
        }
    }
    void ProgressIntro(int index)
    {
        Quiz curQuiz = curQuizList[index];

        skipBtn.gameObject.SetActive(true);

        // ������ ĳ���� ���� ����
        //StartCoroutine(TypingText(curQuiz.quiz, teacherText));

        // ȭ�� ��ܿ� ��������
        StartCoroutine(TypingText(curQuiz.quiz, new TextMeshProUGUI[] { questionText }, true));
    }

    #region ��ư OnOff ���� �Լ�
    void ButtonOnOffSwitch(int index)
    {
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            if (i == index)
            {
                // ������ư ��ȯ
                objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[1];
                objectiveBtns[i].TextMeshProLabel.color = selectedObjBtnTxtColor;
            }
            else
            {
                // �ȴ�����ư ��ȯ
                objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[0];
                objectiveBtns[i].TextMeshProLabel.color = unselectObjBtnTxtColor;
            }
        }
    }
    void ButtonOnOffSwitch_Long(int index)
    {
        for (int i = 0; i < objectiveBtns_Long.Length; i++)
        {
            if (i == index)
            {
                // ������ư ��ȯ
                objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[1];

                objectiveBtns_Long[i].TextMeshProLabel.color = Color.white;
                objectiveBtns_Long[i].GetComponent<Image>().color = new Color(0f/255.0f, 0f/255.0f, 0/255.0f, 0.5f);
            }
            else
            {
                // �ȴ�����ư ��ȯ
                objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[0];

                objectiveBtns_Long[i].TextMeshProLabel.color = new Color(70.0f/255.0f, 49.0f/255.0f, 46.0f/255.0f);
                objectiveBtns_Long[i].GetComponent<Image>().color = new Color(137.0f / 255.0f, 137.0f / 255.0f, 137 / 255.0f, 0f);
            }
        }
    }
    void OffObjectiveBtn()
    {
        for(int i = 0; i< objectiveBtns.Length; i++)
        {
            objectiveBtns[i].gameObject.SetActive(false);
            objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[0];
            objectiveBtns[i].TextMeshProLabel.color = unselectObjBtnTxtColor;
        }

        buttonRowsObj.SetActive(false);
    }
    void ShowObjectiveBtn(int index) // �Ű����� index�� ���� ������ �ε���
    {
        Quiz curQuiz = curQuizList[index];

        string[] objStrs = (string[])curQuiz.objective.Clone();
        bool isLong = false;
        for(int i =0; i < objStrs.Length; i++)
        {
            if(objStrs[i].Length > 14)
                isLong = true;
        }

        if(isLong)
            ShuffleObjBtn_Long(objStrs);
        else
            ShuffleObjBtns_Short(objStrs);
    }
    void ShuffleObjBtns_Short(string[] objStrs)
    {
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            // ���ڿ� ���̰� 17�� �ʰ��ϴ� ���
            if (objStrs[i].Length > 13)
            {
                // 14��° �ε������� ������ ���� ���... 
                int emptyIdx = objStrs[i].IndexOf(" ", 14);
                if (emptyIdx >= 10)
                {
                    objStrs[i] = objStrs[i].Insert(emptyIdx + 1, "\n");
                }
            }

            objectiveBtns[i].TextMeshProLabel.text = objStrs[i];
            objectiveBtns[i].gameObject.SetActive(true);
        }

        // ��ư ��ġ ����
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            int ranIdx = Random.Range(0, objectiveBtns.Length);

            // ���� ��ġ �ڹٲٱ�
            //  ���� ���� ��ġ �ľ��صα�
            int myPosIdx = -1;
            for (int j = 0; j < objectiveBtnPos.Length; j++)
            {
                if (objectiveBtns[i].transform.parent == objectiveBtnPos[j])
                {
                    myPosIdx = j;
                }
            }
            //  ��ġ �ٲ� ���� ���� �Ľ��س���
            Transform otherRect = objectiveBtnPos[ranIdx].GetChild(0);

            // �� ��ġ �������� �ѱ��
            objectiveBtns[i].transform.SetParent(objectiveBtnPos[ranIdx]);
            RectTransform tarRect = objectiveBtnPos[ranIdx].GetComponent<RectTransform>();
            objectiveBtns[i].transform.position = new Vector2(
                                                            tarRect.anchoredPosition.x + (tarRect.sizeDelta.x / 2),
                                                            tarRect.anchoredPosition.y + (tarRect.sizeDelta.y / 2));

            // ��� ��ġ ���� �ִ� ��ġ�� ��������
            otherRect.SetParent(objectiveBtnPos[myPosIdx]); // ���Ⱑ ���� ���� �־��� ��ġ�� �Ǿ����.
            RectTransform myRect = objectiveBtnPos[myPosIdx].GetComponent<RectTransform>();
            otherRect.position = new Vector2(
                                                            myRect.anchoredPosition.x + (myRect.sizeDelta.x / 2),
                                                            myRect.anchoredPosition.y + (myRect.sizeDelta.y / 2));
        }
    }
    void ShuffleObjBtn_Long(string[] objStrs)
    {
        for(int i =0; i < objectiveBtns_Long.Length; i++)
        {
            objectiveBtns_Long[i].TextMeshProLabel.text = objStrs[i];
            //objectiveBtns_Long[i].gameObject.SetActive(true);
            buttonRowsObj.SetActive(true);

            int ranIdx = Random.Range(0, objectiveBtns_Long.Length);

            objectiveBtns_Long[i].transform.SetSiblingIndex(ranIdx);
            objectiveBtns_LongIdx[i].transform.SetSiblingIndex(ranIdx);
        }
    }
    public void HideObjectiveBtn()
    {
        for(int i = 0; i< objectiveBtns.Length; i++)
        {
            objectiveBtns[i].gameObject.SetActive(false);
            objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[0];
            objectiveBtns[i].TextMeshProLabel.color = unselectObjBtnTxtColor;
        }

        for(int i =0; i < objectiveBtns_Long.Length; i++)
        {
            objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[0];
            objectiveBtns_Long[i].GetComponent<Image>().color = new Color(137.0f / 255.0f, 137.0f / 255.0f, 137 / 255.0f, 0f);
            objectiveBtns_Long[i].TextMeshProLabel.color = new Color(70.0f / 255.0f, 49.0f / 255.0f, 46.0f / 255.0f);
        }

        buttonRowsObj.SetActive(false);

    }
    #endregion
    #region Ÿ���� ���� �Լ�
    // N��° �����Դϴ�.
    // �����ϱ��?
    // ������ ���� ����
    public IEnumerator TypingText(string str, TextMeshProUGUI[] textUI, bool isQuiz = false, bool isSkipOn = true)
    {
        for (int i = 0; i < textUI.Length; i++)
        {
            textUI[i].text = "";
        }

        int strTypingLength = str.GetTypingLength();

        if (isSkipOn)
        {
            skipBtn.GetComponent<Image>().sprite = skipSprite;
            skipBtn.gameObject.SetActive(true);
        }

        bool isTag = false;

        for (int i = 0; i <= strTypingLength; i++)
        {
            if(isSkip == true)
            {
                isSkip = false;
                i = strTypingLength;
            }

            if (str.Typing(i).Length > 0)
            {
                if (str.Typing(i).Substring(str.Typing(i).Length-1, 1) == "<")
                    isTag = true;
                if (str.Typing(i).Substring(str.Typing(i).Length-1, 1) == ">")
                    isTag = false;
            }

            if (isTag == false)
            { 
                for (int j = 0; j < textUI.Length; j++)
                {
                    textUI[j].text = str.Typing(i);
                }
            }

            if (quizScroll.verticalScrollbar.value > 0)
               quizScroll.verticalScrollbar.value -= Time.deltaTime * 0.8f;

            yield return new WaitForSeconds(0.03f);
        }

        skipBtn.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        isDialEnd = true;
    }
    // �����Դϴ�. �����Դϴ�. ���� ���� �غ����ּ���.
    // ������ ���� �߰� ����
    public IEnumerator TypingAddDispText(string strs, TextMeshProUGUI[] textUI)
    {
        for (int i = 0; i < textUI.Length; i++)
        {
            textUI[i].text = "";
        }

        int strTypingLength = strs.GetTypingLength();

        skipBtn.GetComponent<Image>().sprite = skipSprite;
        skipBtn.gameObject.SetActive(true);
        
        bool isTag = false;

        // �ؽ�Ʈ �ֱ�
        for (int i = 0; i <= strTypingLength; i++)
        {
            for (int j = 0; j < textUI.Length; j++)
            {
                if (isSkip == true)
                {
                    isSkip = false;
                    i = strTypingLength;
                }

                if (strs.Typing(i).Length > 0)
                {
                    if (strs.Typing(i).Substring(strs.Typing(i).Length - 1, 1) == "<")
                        isTag = true;
                    if (strs.Typing(i).Substring(strs.Typing(i).Length - 1, 1) == ">")
                        isTag = false;
                }

                if (isTag == false)
                    textUI[j].text = strs.Typing(i);
            }

            yield return new WaitForSeconds(0.03f);
        }

        skipBtn.gameObject.SetActive(false);

        // ������ �ؽ�Ʈ �� ǥ���ϸ�(��ŵ�� �͵� ��������) �Ʒ���
        if (isSkip == true)
        {
            isSkip = false;
        }

        skipBtn.GetComponent<Image>().sprite = nextForceSprite;
        skipBtn.gameObject.SetActive(true);
        //skipBtn.gameObject.SetActive(false);
        while (true)
        { 
            if(isSkip)
            {
                // ���� ��ư���� ����
                isDialEnd = true;
                isSkip = false;
                yield break;
            }

            yield return null;
        }
    }
    // ���� �����ִ� Ÿ����
    public IEnumerator TypingAnswerText(string str, TextMeshProUGUI[] textUI)
    {
        for (int i = 0; i < textUI.Length; i++)
        {
            textUI[i].text = "";
        }

        skipBtn.GetComponent<Image>().sprite = skipSprite;
        skipBtn.gameObject.SetActive(true);

        string temp = "������...";
        int strTypingLength = temp.GetTypingLength();

        for (int i = 0; i <= strTypingLength; i++)
        {
            if (isSkip == true)
            {
                isSkip = false;
                i = strTypingLength;
            }

            for(int j =0; j<textUI.Length; j++)
                textUI[j].text = temp.Typing(i);

            if (i > 8)
                yield return new WaitForSeconds(0.35f);  // "..." ��Ÿ��
            else
                yield return new WaitForSeconds(0.03f); // "������" ��Ÿ��
        }

        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < textUI.Length; i++)
        {
            textUI[i].text = "";
        }

        strTypingLength = str.GetTypingLength();

        for (int i = 0; i <= strTypingLength; i++)
        {
            for (int j = 0; j < textUI.Length; j++)
            {
                textUI[j].text = str.Typing(i);
                if(j == 0)
                {
                    if (textUI[j].text.Length > 18)
                    {
                        textUI[j].text = textUI[j].text.Replace(" �Դϴ�!!","");
                        textUI[j].text = textUI[j].text.Substring(0, 12) + "... �Դϴ�!!";
                    }
                }
            }

            yield return new WaitForSeconds(0.03f);
        }
        
        for (int i = 0; i < FriendManager.assignedList.Count; i++)
        {
            FriendManager.assignedList[i].CorrectColor();
        }

        skipBtn.gameObject.SetActive(false);
        yield return new WaitForSeconds(2.0f);

        isDialEnd = true;
    }
    #endregion
    UIPopup confirmPopup;
    void ShowQuizConfirmPopup()
    {
        if (confirmPopup == null)
        { 
            confirmPopup = UIPopup.GetPopup("QuizConfirm");

            QuizConfirm quizConfirm = confirmPopup.GetComponent<QuizConfirm>();
            int cLevel = GlobalValue.userData.CBL;
            int remain = 0;
            if(cLevel > 30)
            {
                remain = cLevel - 30;
                cLevel = 30;
            }
            if(cLevel >= 30)
                quizConfirm.challengeLevelText.text = "Lv Max" + "(+"+ remain + ")";
            else
                quizConfirm.challengeLevelText.text = "���� Lv " + GlobalValue.userData.CBL;
            confirmPopup.Show();
        }
    }
    void ShowResultPopUp(int totalQuizNum, int correctQuizNum, int earnScore, int earnExp, int earnTalent, int curQuizIndex, int earnHeart)
    {
        NewAlarmConfirm();

        UIPopup resultPopup = UIPopup.GetPopup("Result");

        if (resultPopup == null)
            return;

        ResultPopup result = resultPopup.GetComponent<ResultPopup>();
        result.totalQuiz = totalQuizNum;
        result.correctQuiz = correctQuizNum;
        result.score = earnScore;
        result.exp = earnExp;
        result.talent = earnTalent;
        result.heart = earnHeart;
        result.quizStep = curQuizIndex;
        resultPopup.Show();
    }
    public void EmptyText()
    {
        playerText.text = "";
        teacherText.text = "";
    }
    internal IEnumerator IGetUserData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nickname", GlobalValue.userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                GlobalValue.userData.nickName = N["data"]["nickname"];

                int level = N["data"]["level"].AsInt;
                GlobalValue.userData.level = level;
                //Debug.Log(GlobalValue.CalculateNeedExp(level));

                GlobalValue.userData.exp        = N["data"]["exp"];
                GlobalValue.userData.talent     = N["data"]["talent"];
                GlobalValue.userData.heart      = N["data"]["heart"];
                GlobalValue.userData.CBL        = N["data"]["CBL"];
                GlobalValue.userData.MCL        = N["data"]["MCL"];
                GlobalValue.userData.church     = N["data"]["church"];
                GlobalValue.userData.deskCount  = N["data"]["deskCount"];

                GlobalValue.userData.dailyQuizNum = N["data"]["dailyQuizNum"];
                GlobalValue.userData.totalQuizNum = N["data"]["totalQuizNum"];
            }


            // ��ȭ, ����, ����ġ ���ΰ�ħ
            nickNameTxt.text = GlobalValue.userData.nickName;
            churchTxt.text = GlobalValue.userData.church;
            //levelTxt.text = "Lv " + GlobalValue.userData.level.ToString() + " [" + (((float)GlobalValue.userData.exp / GlobalValue.needExpArray[GlobalValue.userData.level - 1]) * 100).ToString("F2") + "%]";
            levelTxt.text = GlobalValue.userData.level.ToString();
            UpdateUserMoney();
            expGaugeBar.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]);

            int cLevel = GlobalValue.userData.CBL;
            int remain = 0;
            if (cLevel > 30)
            {
                remain = cLevel - 30;
                cLevel = 30;
            }
            if (cLevel >= 30)
                CBLText.text = "Lv Max" + " (+" + remain + ")";
            else
                CBLText.text = "���� Lv " + GlobalValue.userData.CBL;
        }
    }
    public void SetUserProfile()
    {
        // ��ȭ, ����, ����ġ ���ΰ�ħ
        nickNameTxt.text = GlobalValue.userData.nickName;
        churchTxt.text = GlobalValue.userData.church;
        //levelTxt.text = "Lv " + GlobalValue.userData.level.ToString() + " [" + (((float)GlobalValue.userData.exp / GlobalValue.needExpArray[GlobalValue.userData.level - 1]) * 100).ToString("F2") + "%]";
        levelTxt.text = GlobalValue.userData.level.ToString();
        UpdateUserMoney();
        expGaugeBar.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]);
        int cLevel = GlobalValue.userData.CBL;
        int remain = 0;
        if (cLevel > 30)
        {
            remain = cLevel - 30;
            cLevel = 30;
        }
        if (cLevel >= 30)
            CBLText.text = "Lv Max" + " (+" + remain + ")";
        else
            CBLText.text = "���� Lv " + GlobalValue.userData.CBL;
    }
    public void UpdateUserMoney()
    {
        talentText.text = GlobalValue.userData.talent.ToString("#,##0");
        heartText.text = GlobalValue.userData.heart.ToString("#,##0");
    }
    public void ShowSettingsPopup()
    {
        UIPopup settingsPopup = UIPopup.GetPopup("Settings");

        if(settingsPopup != null)
        {
            settingsPopup.Show();
        }
    }
    IEnumerator IUpdateUserQuizData(Quiz quiz, bool isCorrect)
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", GlobalValue.userData.id);
        form.AddField("Input_nick", GlobalValue.userData.nickName);
        form.AddField("Input_quizNo", quiz.id);
        form.AddField("Input_section", GlobalValue.totalTestamentsEng[quiz.section]);
        form.AddField("Input_isCorrect", System.Convert.ToInt16(isCorrect));

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateUserQuizDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {

            }
        }
    }

    #region �˶� ���� �Լ�
    Coroutine alarmCo = null;
    public void NewAlarmConfirm()
    {
        // �������� �� Ȯ��                            *
        // 5�и��� (�÷���Ÿ�� ������Ʈ �� ��) Ȯ��    *
        // ���� ���� ������ Ȯ��                       * 
        // ���� ���� ������ Ȯ��                       *
        // ������ �����ϰų� ������ ������ Ȯ��        *
        // �������� ���� ������ ������ Ȯ��            
        commuAlarm.SetActive(false);
        achieveAlarm.SetActive(false);
        mailAlarm.SetActive(false);
        if (alarmCo != null)
        {
            StopCoroutine(alarmCo);
        }

        alarmCo = StartCoroutine(AlarmCallback());

        if (CheckAheivement())
            achieveAlarm.SetActive(true);
    }
    public bool CheckAheivement() // �Ϸ������ ������ �̼����� ���������� �ִ��� üũ
    {
        // 같은 타입의 업적은 첫 번째 미완료 항목만 평가 (isExist = 해당 타입 평가 완료)
        bool[] isExist = new bool[System.Enum.GetValues(typeof(AchieveType)).Length];

        // O(1) 조회를 위해 achievementList -> HashSet
        var completedSet = new System.Collections.Generic.HashSet<int>(GlobalValue.userData.achievementList);

        for (int i = 0; i < GlobalValue.achieveDataList.Count; i++)
        {
            AchieveData data = GlobalValue.achieveDataList[i];

            // 비일일 업적: 해당 타입의 첫 미완료 항목만 평가
            if (!data.isDaily && isExist[(int)data.achievetype])
                continue;

            // 일일 업적: 오늘 이미 완료했으면 건너뜀
            if (data.isDaily)
            {
                if (GlobalValue.dailyAchievementIdList.TryGetValue(data.no, out bool doneToday) && doneToday)
                    continue;
            }

            // 이미 영구 완료된 업적 건너뜀
            if (completedSet.Contains(data.no))
                continue;

            // 비일일: 이 타입의 첫 미완료 항목 도달 -> 이후 같은 타입 건너뜀
            if (!data.isDaily)
                isExist[(int)data.achievetype] = true;

            float progressValue = 0;

            switch (data.achievetype)
            {
                case AchieveType.Level:
                    progressValue = GlobalValue.userData.level;
                    break;
                case AchieveType.Desk:
                    progressValue = GlobalValue.userData.deskCount;
                    break;
                case AchieveType.Theme:
                    progressValue = GlobalValue.userThemeList.Count;
                    break;
                case AchieveType.Friend:
                    progressValue = GlobalValue.userFriendList.Count;
                    break;
                case AchieveType.Cloth:
                    progressValue = GlobalValue.userItemList.Count;
                    break;
                case AchieveType.Quiz:
                    progressValue = GlobalValue.userData.totalQuizNum;
                    break;
                case AchieveType.DailyPlayTime:
                    progressValue = (GlobalValue.playTime / 60);
                    break;
                case AchieveType.DailyPass:
                    progressValue = (float)GlobalValue.dailyPass;
                    break;
                case AchieveType.DailyQuiz:
                    progressValue = (float)GlobalValue.userData.dailyQuizNum;
                    break;
                case AchieveType.Community:
                    if (GlobalValue.userData.churchNo > 1)
                        progressValue = 1;
                    else
                        progressValue = 0;
                    break;
                case AchieveType.MCL:
                    progressValue = GlobalValue.userData.MCL;
                    break;
            }

            // �Ϸ�� �̼��� ��� true ����
            if ((progressValue / data.achieveGoal) >= 1)
            {
                //Debug.LogWarning("�˶� !!!!!!!!!!! : " + data.content);
                //Debug.LogWarning("goal : " + data.achieveGoal);
                //Debug.LogWarning("value : " + progressValue);

                return true;
            }
        }
        
        return false;
    }
    IEnumerator AlarmCallback()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.AlarmConfirmUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                bool commuAlarmVal = System.Convert.ToBoolean(N["data"]["Commu_Alarm"].AsInt);
                bool mailAlarmVal  = System.Convert.ToBoolean(N["data"]["Mail_Alarm"].AsInt);

                if (commuAlarmVal)
                    commuAlarm.SetActive(true);
                if (mailAlarmVal)
                    mailAlarm.SetActive(true);
            }
        }
    }
    #endregion

    // �̼��� �� �޶�Ʈ, ��Ʈ ���°� ������.
    public void TakeMoneyBack(Transform takerTr)
    {
        talentBackground.parent = takerTr;
        heartBackground.parent = takerTr;
    }

    // �޶�Ʈ, ��Ʈ ���� ���� �ٽ� ����Lobby�� ������
    public void ReturnMoneyBack()
    {
        talentBackground.parent = originParent;
        heartBackground.parent = originParent;
    }

    #region ���� ���� �Լ�
    public void AddBuff(Buff buff, int chance, float effect)
    {
        string setVal = GlobalValue.GetToday() + "," + chance + "," + effect;

        switch(buff)
        {
            case Buff.Talent:
                int buffTalentLastIndex = 1;
                if (PlayerPrefs.HasKey("Buff_Talent_LastIndex"))
                {
                    buffTalentLastIndex = PlayerPrefs.GetInt("Buff_Talent_LastIndex");
                    buffTalentLastIndex++;
                }
                PlayerPrefs.SetInt("Buff_Talent_LastIndex", buffTalentLastIndex);
                string setKey = "Buff_Talent_" + buffTalentLastIndex;
                PlayerPrefs.SetString(setKey, setVal);

                break;
            case Buff.Heart:
                break;
            case Buff.Exp:
                break;
            case Buff.Score:
                break;
        }

        SetBuff();
    }
    void TestSekBuffKey()
    {
        PlayerPrefs.SetInt("Buff_Talent_LastIndex", 10);

        for(int i =1; i < 10; i++)
        {
            if(PlayerPrefs.HasKey("Buff_Talent_" + i))
            {
                PlayerPrefs.DeleteKey("Buff_Talent_" + i);
            }
        }
        PlayerPrefs.SetString("Buff_Talent_1", "2025-07-24, 1, 1");
        PlayerPrefs.SetString("Buff_Talent_5", "2025-07-24, 1, 1");
        //PlayerPrefs.SetString("Buff_Talent_3", "2025-07-24, 1, 0.2");
        //PlayerPrefs.SetString("Buff_Talent_2", "2025-07-23, 1, 0.8");
        //PlayerPrefs.SetString("Buff_Talent_9", "2025-07-24, 1, 1.0");
    }
    public void SetBuff()
    {
        // ���� ���� ��尡 �ִٸ� ��� ����
        int childCount = buffListTr.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(buffListTr.GetChild(i).gameObject);
        }
        //TestSekBuffKey();
        //PrintBuffList();
        SetTalentBuff();
        //PrintBuffList();
    }
    public void SetTalentBuff()
    {
        string today = GlobalValue.GetToday();
        string dateFormat = "yyyy-MM-dd";

        string buffTalentData = "";

        // ������ �����ߴ� �޶�Ʈ ������ ���� ���ؿ���
        int buffTalentLastIndex = 0; // ���������� �����ߴ� ������ �ε���
        if(PlayerPrefs.HasKey("Buff_Talent_LastIndex"))
        {
            buffTalentLastIndex = PlayerPrefs.GetInt("Buff_Talent_LastIndex");
        }
        
        System.DateTime dateToday = System.DateTime.ParseExact(today, dateFormat, null);

        // �����ߴ� ������ŭ �޶�Ʈ ���� ��ȸ�ϱ�.
        if (buffTalentLastIndex > 0)
        {
            int deleteCount = 0;
            for (int i = 1; i <= buffTalentLastIndex; i++)
            {
                string buffKey = "Buff_Talent_" + i;
                if (PlayerPrefs.HasKey(buffKey))
                {
                    // ������ �����ߴ� �޶�Ʈ ������ �ִٸ�...
                    buffTalentData = PlayerPrefs.GetString(buffKey);
                    buffTalentData = buffTalentData.Replace(" ", "");
                    if(deleteCount > 0)
                    {
                        int index = i - deleteCount;
                        if(index > 0)
                        {
                            string prevBuffKey = "Buff_Talent_" + index;
                            PlayerPrefs.SetString(prevBuffKey, buffTalentData);
                            // ���ο� Ű�� �Ҵ��ߴٸ� ���� Ű�� �ʿ� �����Ƿ� ����
                            PlayerPrefs.DeleteKey(buffKey);
                            buffKey = prevBuffKey;
                        }
                    }

                    string[] buffSplit = buffTalentData.Split(","); // ��¥, ����, ȿ���� ������
                    if (buffSplit.Length < 3)
                    {
                        PlayerPrefs.DeleteKey(buffKey);
                        deleteCount++;
                        continue;
                    }
                    string buffDateStr = buffSplit[0];
                    System.DateTime buffDate = System.DateTime.ParseExact(buffDateStr, dateFormat, null);
                    int compareVal = System.DateTime.Compare(dateToday, buffDate);

                    // compareVal�� 0���� ���� ��� -> ������ �� ����          (����)
                    // compareVal�� 0��   ���� ��� -> ���ð� ���� ��¥�� ���� (���� ��ȿ)
                    // compareVal�� 0���� ū   ��� -> ������¥�� �� ����      (���� ��ȿ)
                    if (compareVal == 0)
                    {
                        BuffNode buffNode = Instantiate(buffNodePrefab, buffListTr).GetComponent<BuffNode>();
                        if (int.TryParse(buffSplit[1], out int chance))
                        {
                            if(chance < 1)
                            {
                                PlayerPrefs.DeleteKey(buffKey);
                                deleteCount++;
                                Destroy(buffNode.gameObject);
                                continue;
                            }

                            buffNode.chance = chance;
                        }
                        else
                        { 
                            PlayerPrefs.DeleteKey(buffKey);
                            deleteCount++;
                            continue;
                        }
                        if (float.TryParse(buffSplit[2], out float effect))
                        {
                            buffNode.effect = effect;
                        }
                        else
                        {
                            PlayerPrefs.DeleteKey(buffKey);
                            deleteCount++;
                            continue;
                        }
                    }
                    else
                    {
                        PlayerPrefs.DeleteKey(buffKey);
                        deleteCount++;
                    }
                }
                else
                {
                    // �ش�Ű�� �������� ���� ���...
                    deleteCount++;
                }
            }

            if(deleteCount > 0)
            { 
                int newLastIndex = buffTalentLastIndex - deleteCount;
                PlayerPrefs.SetInt("Buff_Talent_LastIndex", newLastIndex);
            }
        }

    }
    void PrintBuffList()
    {
        int buffTalentLastIndex = 0; // ���������� �����ߴ� ������ �ε���
        if (PlayerPrefs.HasKey("Buff_Talent_LastIndex"))
        {
            buffTalentLastIndex = PlayerPrefs.GetInt("Buff_Talent_LastIndex");
            Debug.LogWarning("LastIndex => " + buffTalentLastIndex);
        }
        for (int i = 1; i <= buffTalentLastIndex; i++)
        {
            string buffKey = "Buff_Talent_" + i;
            if (PlayerPrefs.HasKey(buffKey))
            {
                Debug.LogWarning(buffKey + " => " + PlayerPrefs.GetString(buffKey));
            }
        }
    }
    float GetBuffFactor(Buff buff)
    {
        float returnVal = 1.0f;
        
        if(buff == Buff.Talent)
        {
            int childCount = buffListTr.childCount;
            for(int i =0; i < childCount; i++)
            {
                BuffNode node = buffListTr.GetChild(i).GetComponent<BuffNode>();
                if(node.chance > 0)
                {
                    returnVal += node.effect;
                }
            }
        }

        //Debug.LogWarning(buff.ToString() + "�������: " + returnVal);
        return returnVal;
    }
    int GetLastBuffIndex()
    {
        int val = 0;

        if(PlayerPrefs.HasKey("Buff_Talent_LastIndex"))
        {
            val = PlayerPrefs.GetInt("Buff_Talent_LastIndex");
        }

        return val;
    }
    void DecreaseBuff(Buff buff)
    {
        if(buff == Buff.Talent)
        {
            int lastIndex = GetLastBuffIndex();
            for(int i = 1; i <= lastIndex; i++)
            {
                string buffKey = "Buff_Talent_" + i;
                if(PlayerPrefs.HasKey(buffKey))
                {
                    string buffVal = PlayerPrefs.GetString(buffKey);
                    string[] valArray = buffVal.Split(",");

                    if(int.TryParse(valArray[1], out int chance))
                    {
                        chance--;
                        if(chance < 1)
                        {
                            // Ű ����
                            PlayerPrefs.DeleteKey(buffKey);
                        }
                        else
                        {
                            string newVal = valArray[0] + "," + chance + "," + valArray[2];
                            PlayerPrefs.SetString( buffKey, newVal);
                        }
                    }
                }
            }

            SetBuff();
        }
    }
    public void SetQuizBuffList()
    {
        // ������ �ִ� �����������Ʈ û��
        for(int i =0; i < quizbuffListTr.childCount; i++)
        {
            Destroy(quizbuffListTr.GetChild(i).gameObject);
        }

        int childCount = buffListTr.childCount;

        for(int i =0; i < childCount; i++)
        {
            BuffNode tempNode = buffListTr.GetChild(i).GetComponent<BuffNode>();
            BuffNode buffNode = Instantiate(buffListTr.GetChild(i), quizbuffListTr).GetComponent<BuffNode>();
            buffNode.chance = tempNode.chance;
            buffNode.effect = tempNode.effect;
            buffNode.chanceText.gameObject.SetActive(false);
            buffNode.effectText.gameObject.SetActive(false);
            buffNode.GetComponent<RectTransform>().sizeDelta = new Vector2(80, 80);
            
        }
    }
    #endregion

    #region ���� Ű���� ���� �Լ�
    public void EmptyVirtualIF() // ���� Ű���� ��ǲ�ʵ� ����
    {
        //virtualIF.text = "";
        virtualKeyboard.Clear();
    }
    public void ShowVirtualKeyboard(bool isKor) // ���� Ű���� ����
    {
        if(isKor)
            virtualKeyboard_Kor.SetActive(true);
        else
        {
        }
        TakeGUIs();
    }
    public void HideVirtualKeyboard() // ���� Ű���� ���߱�
    {
        virtualKeyboard_Kor.SetActive(false);
        ReturnGUIs();
    }

    public void TakeGUIs()
    {
        RectTransform virtualKeyRect = virtualKeyboard_Kor.GetComponent<RectTransform>();
        RectTransform tarRect = null;
        for (int i = 0; i < virtualKeyboard_Kor.transform.childCount; i++)
        {
            if (virtualKeyboard_Kor.transform.GetChild(i).gameObject.activeSelf)
            {
                tarRect = virtualKeyboard_Kor.transform.GetChild(i).GetComponent<RectTransform>();
                break;
            }
        }
        virtualKeyRect.sizeDelta = new Vector2(virtualKeyRect.sizeDelta.x, tarRect.sizeDelta.y);
        RectTransform guisParRect = QuizFGUISRect.parent.GetComponent<RectTransform>();
        float newY = tarRect.sizeDelta.y - guisParRect.sizeDelta.y;
        QuizFGUISRect.anchoredPosition = new Vector2(0, newY);
    }

    public void ReturnGUIs()
    {
        QuizFGUISRect.anchoredPosition = new Vector2(0, 0);
    }

    List<TextMeshProUGUI> saKeyList = new List<TextMeshProUGUI>();
    public void GenerateSA_Keyword()
    {
        ClearSAKeyword();

        saKeyList.Clear();
        
        // ��� ��������
        string answerStr = curQuizList[quizIndex].saAnswers[0];

        // ���� �� ����ϱ�
        int spaceCount = answerStr.Count(f => (f == ' '));

        // ���� �� �� ��ŭ Ű���� ����
        int keywordCount = answerStr.Length - spaceCount;

        // ��ǲ�ʵ� ���� ����
        virtualIF.characterLimit = keywordCount;
        VirtualKeyboard.MaxTextCount = keywordCount;
        
        GameObject rowObj = null;
        for(int i =0; i < answerStr.Length; i++)
        {
            if (i % 8 == 0) // 6���ڸ��� Row ����
            {
                rowObj = Instantiate(saRowPrefab, saPanel);
            }

            if (answerStr[i] == ' ')
            {
                if (rowObj != null)
                    Instantiate(saSpace, rowObj.transform);
            }
            else
            {
                if (rowObj != null)
                {
                    // Ű���� ������ ���ÿ� ����Ʈ ����
                    saKeyList.Add(Instantiate(saKeyword, rowObj.transform).GetComponentInChildren<TextMeshProUGUI>());
                }
            }
        }
    }

    public void ClearSAKeyword()
    {
        int childCount = saPanel.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Destroy(saPanel.GetChild(i).gameObject);
        }
    }
    #endregion
}