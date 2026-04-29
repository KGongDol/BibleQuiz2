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

    [Header("1.퀴즈 스킵버튼/강제버튼 스프라이트")]
    public Sprite skipSprite;
    public Sprite nextForceSprite;

    [Header("2.상단 프로필 정보")]
    public TextMeshProUGUI nickNameTxt;
    public TextMeshProUGUI churchTxt;
    public TextMeshProUGUI levelTxt;
    public Image expGaugeBar;
    public Image profileFrame;

    [Header("3.퀴즈 번호 텍스트")]
    public TextMeshProUGUI  quizNum;

    [Header("4.퀴즈 참조 텍스트")]
    public TextMeshProUGUI refText;

    [Header("5.퀴즈 참조 텍스트")]
    public TMP_FontAsset[] refFontAssets;

    [Header("6.퀴즈 시작 버튼")]
    public UIButton         startBibleQuizBtn;

    [Header("7.헤더/푸터 Rect")]
    public RectTransform    headerPanelRT;
    public RectTransform    footerPanelRT;

    [Header("8.타이핑용 텍스트")]
    public TextMeshProUGUI teacherText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI playerText;

    [Header("9.타이머 텍스트")]
    public TextMeshProUGUI readyTimerText;
    public TextMeshProUGUI quizTimerText;
    
    [Header("10.객관식 버튼 이미지")]
    public Sprite[] buttonOnOff;
    public Sprite[] buttonOnOff_LongIdx;

    [Header("11.단답식 관련 변수")]
    public GameObject     virtualKeyboard_Kor; // 한글키보드
    public InputField     virtualIF;           // 가상키보드 인풋필드
    public VirtualKeyboard virtualKeyboard;
    public RectTransform  QuizFGUISRect;           // 퀴즈 푸터 GUIS

    public GameObject saRowPrefab;  // 단답식 키워드 라인
    public GameObject saKeyword;    // 단답식 답안 키워드
    public GameObject saSpace;      // 단답식 답안 키워드
    public Transform  saPanel;

    [Header("12.스킵 버튼")]
    public UIButton skipBtn;
    public RectTransform blockRect; // SkipButton의 상위 Block 오브젝트 (네이티브 키보드 높이 조절용)

    [Header("13.객관식 버튼")]
    // Objective_Short
    public UIButton[] objectiveBtns;

    // Objective_Long
    public GameObject buttonRowsObj;
    public UIButton[] objectiveBtns_Long;
    public UIButton[] objectiveBtns_LongIdx;

    [Header("14.퀴즈 결과 페이지")]
    public GameObject resultPageObj;

    [Header("15.유저 퀴즈 정보 관련 텍스트")]
    public TextMeshProUGUI newText;          // 새롭게 푸는 문제인지 이전에 풀었던 문제인지 ( 이전에 풀었던 문제면 텍스트 Off )
    public TextMeshProUGUI recentResultText; // 최근에 맞았는지 틀렸는지 알려주는 텍스트

    [Header("16.로비 GUI")]
    public UIButton noteBtn;
    public UIButton myInfoBtn;
    public GameObject myInfoPanel;
    public UIButton menuBtn;
    public TextMeshProUGUI talentText;
    public TextMeshProUGUI heartText;
    public TextMeshProUGUI CBLText; // 성경 퀴즈 도전 레벨 텍스트
    public UIButton mailBtn;
    public UIButton noticeBtn;

    [Header("17.퀴즈 재화/점수")]
    public TextMeshProUGUI quizTalentText;
    public TextMeshProUGUI quizheartText;
    public TextMeshProUGUI quizScoreText;
    public Transform quizTalentTr;
    public Transform quizHeartTr;


    [Header("18.정답 노드")]
    public GameObject answerNode;
    public Transform answerTr;
    public Sprite[] answerSprite;
    List<AnswerNode> answerNodeList = new List<AnswerNode>();

    [Header("19.이펙트")]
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

    // 마지막 문제에서 등장하는 정답 이펙트
    public ParticleImage particleCorrectSmoke;
    public ParticleImage particleCorrectText;
    public ParticleImage particleCorrectTwinle;

    // 정답
    public ParticleImage particleDefCorrect;
    public ParticleImage particleDefCorrectText;

    public Sprite[] correctTextSpr;


    [Header("20.퀴즈 스크롤")]
    public ScrollRect quizScroll;
    [Header("21.퀴즈 객관식 버튼 위치")]
    public Transform[] objectiveBtnPos;
    [Header("22.알람")]
    public GameObject commuAlarm;
    public GameObject mailAlarm;
    public GameObject achieveAlarm;

    [Header("23.남은 퀴즈기회")]
    public GameObject[] quizLife;
    
    [Header("24.이펙트를 위한 변수들... ㅜㅜ")]
    public Transform talentBackground;
    public Transform heartBackground;
    public Transform originParent;
    public Image lobbyTalentImg;
    public Image lobbyHeartImg;
    public Transform quizTalentEmitterPos; // 퀴즈를 풀 때 달란트 이펙트가 생성될 위치

    [Header("25.버프 리스트 관련 변수들")]
    public GameObject buffNodePrefab;
    public Transform  buffListTr;
    public Transform  quizbuffListTr; // 단순히 적용된 버프 종류만 보여줌

    float            readyTimer      = 5.99f;
    int              prevTimer       =  -1;

    internal int     quizIndex       = 0;
    internal int     mySelAnswer     = -1;

    internal float maxTime = 40;
    internal float quizTimer       = 0.0f; // 퀴즈 풀 수 있는 시간
    internal bool  isDialEnd       = false; // 텍스트 출력이 끝났는지

    internal GameState gameState     = GameState.Ready;
    internal GameState prevGameState = GameState.Ready;
    internal QuizState quizState     = QuizState.None;
    internal QuizState prevQuizState = QuizState.None;

    internal List<Quiz> curQuizList = new List<Quiz>();

    internal int inCorrect = 0; // 틀린횟수;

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

    // 서버에서 마지막 접속 날짜를 조회하고 오늘 처음 접속했다면...
    // 접속시간 초기화(서버 업데이트) 및 마지막 접속날짜 업데이트

    // 유저가 같은 날에도 접속했다 종료했다를 여러번 할 수 있음.
    // 따라서, 이전 접속시간을 불러와서 이어가야할 필요가 있음.
    // 5분마다 접속기록을 업데이트

    public Text virtualText;

    private TouchScreenKeyboard nativeKeyboard;
    private bool usingNativeKeyboard = false;

    private void OnDestroy()
    {
        GlobalValue.OnCurrencyUpdated -= UpdateUserMoney;
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // 리소스 재로딩 코드 튕기지않게
            Resources.UnloadUnusedAssets();
        }
    }

    private void Awake()
    {
        Instance = this;
        GlobalValue.OnCurrencyUpdated += UpdateUserMoney;
        Application.targetFrameRate = 60;
        Debug.Log($"[GM.Awake] GameManager 초기화 | userData.id={GlobalValue.userData.id}");
    }

    void Start()
    {
        Debug.Log("[GM.Start] GameManager.Start() 진입");
        PlayLobbyBGM();
        //SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Cheer, 0.8f);
        //SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.perfectResult_Fanfare, 0.5f);

        // </ 객관식 버튼 대기함수
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            int index;
            index = i;
            objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[0];

            objectiveBtns[i].OnClick.OnTrigger.Event.AddListener(() =>
            {
                mySelAnswer = index;
                ButtonOnOffSwitch(index);
                // 버튼 눌렀을 때 대답 띄우기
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
                // 버튼 눌렀을 때 대답 띄우기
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
                // 버튼 눌렀을 때 대답 띄우기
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
        // 객관식 버튼 대기함수 />

        // </ 성경 퀴즈 시작 버튼 대기함수
        startBibleQuizBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            questionText.text = "";
            quizNum.text = "";
            readyTimer = 5.99f;
            ShowQuizConfirmPopup();
        });
        // 성경 퀴즈 시작 버튼 대기함수 />

        // 객관식 버튼은 꺼놓기
        HideObjectiveBtn();

        myInfoBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            //myInfoPanel.SetActive(true);
        });

        skipBtn.OnClick.OnTrigger.Event.AddListener(() => OnSkipPressed());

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

    float tempPlayTime = 0; // 5분마다 초기화되는 플레이타임
    private void Update()
    {
        if (addTalentIdx.Count > 0 && addTalentTextList.Count > 0)
        {
            string temp = addTalentTextList[0].text.Replace(",", "");
            int prevValue = int.Parse(temp);
            prevValue += addTalentIdx[0];
            addTalentTextList[0].text = CurrencyFormatter.Format(prevValue);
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
            // 플레이 타임 업데이트 하기.
            //StartCoroutine(IUpdatePlayTime());
            // 임시 타이머 초기화
            tempPlayTime = 0;
            // 알림사항 업데이트 (메일, 공동체, 도전과제)
            // 공동체   : (리더기준) 공동체에 처리하지 않은 지원서가 있을 때
            // 메일     : 안읽은 메일이 존재할 때
            // 도전과제 : 보상을 수령하지 않은 도전과제가 존재할 때
            NewAlarmConfirm();
        }

#if UNITY_ANDROID
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 로비일경우
            if(FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Main" || FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Lobby" )
            {
                // 게임종료팝업 띄우기
                UIPopup popup = UIPopup.GetPopup("AppQuit");
                if (popup != null)
                {
                    popup.Show();
                }
            }
            else if (FindObjectOfType<HeartGenerator>().graphCtrl.GraphModel.ActiveNode.Name == "Quiz")
            {
                // 퀴즈 종료 팝업 띄우기
                UIPopup popup = UIPopup.GetPopup("QuizStop");
                if(popup != null)
                {
                    popup.Show();
                } 
            }
        }
#endif

        // 일시정지 기능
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

        #region 퀴즈 프로그레스

        #region 0. 시작하고 나서 5초 타이머 재기
        if (gameState == GameState.Playing)
        {
            if(prevGameState == GameState.Ready)
            {
                // 준비 타이머가 0초 이상이라면...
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


                    quizScoreText.text  = CurrencyFormatter.Format(0);
                    quizTalentText.text = CurrencyFormatter.Format(0);
                    quizheartText.text  = 0.ToString("#,##0");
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
                    StartCoroutine(IResetCL()); // 시작할 때 도전레벨 1 감소시켜놓기 (탈주했을 때를 대비해서)
                    PlayQuizBGM(); // BGM 변경
                }
            }
        }
        #endregion

        // 준비 타이머가 완료되면
        if (gameState == GameState.Playing && prevGameState == GameState.Playing)
        {
            #region 1. "N번 문제입니다." 읊기
            // 퀴즈 시작
            if (quizState == QuizState.None)
            {
                isDialEnd = false; // 대화시작
                // N번째 문제입니다.
                if( quizIndex < curQuizList.Count -1 )
                {
                    StartCoroutine(TypingText(LocalizationTable.Get("game.quiz.ordinal_fmt", quizIndex + 1), new TextMeshProUGUI[] { teacherText, questionText }));
                }
                else
                {
                    StartCoroutine(TypingText(LocalizationTable.Get("game.quiz.last"), new TextMeshProUGUI[] { teacherText, questionText }));
                }

                // 이전에 풀어봤던 문제인지 검사하기 
                foreach(UserQuizData node in GlobalValue.userQuizDataList)
                {
                    //Debug.Log(GlobalValue.totalTestamentsEng[curQuizList[quizIndex].section]);
                    if(node.sectionName == GlobalValue.totalTestamentsEng[curQuizList[quizIndex].section]) // ( 여기서 오류남 )
                    { 
                        for(int i =0; i< node.quizIdArray.Length; i++)
                        {
                            // 이미 풀어본 문제라면...
                            if (curQuizList[quizIndex].id == node.quizIdArray[i])
                            {
                                recentResultText.gameObject.SetActive(true);
                                if(node.quizCorrectArray[i] == true)
                                {
                                    recentResultText.text = LocalizationTable.Get("game.label.recent_correct");
                                }
                                else
                                {
                                    recentResultText.text = LocalizationTable.Get("game.label.recent_wrong");
                                }
                                break;
                            }
                        }
                    }
                }

                // 최근 푼 결과 텍스트가 꺼져있다면 처음 풀어보는 문제이다.
                if(recentResultText.gameObject.activeSelf == false)
                {
                    newText.gameObject.SetActive(true);
                }

                quizState = QuizState.Intro;
            }
            #endregion

            #region 2. 문제 말하기
            if (quizState == QuizState.Intro && prevQuizState != quizState)
            {
                if(isDialEnd)
                {
                    // 퀴즈별 시작 이벤트
                    for (int i = 0; i < FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].QuizEvent(curQuizList[quizIndex]);
                    }
                    
                    // 인트로 설명 한 번만 내보내기
                    isDialEnd = false; // 대화시작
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
                // 문제설명 끝났는지 확인
                if(isDialEnd)
                {
                    isDialEnd = false; // 대화시작
                    StartCoroutine(TypingText(LocalizationTable.Get("game.quiz.what_is_it"), new TextMeshProUGUI[] { teacherText }, false, false));
                    quizState = QuizState.Ongoing;

                    for (int i = 0; i < FriendManager.assignedList.Count; i++)
                    {
                        FriendManager.assignedList[i].SetFindAnswer(curQuizList[quizIndex].quizType);
                    }
                }
            }
            #endregion

            #region 3. 유저 문제 풀기 (타이머시작)
            if (quizState == QuizState.Ongoing && prevQuizState != quizState)
            {
                if(isDialEnd)
                {
                    //for(int i =0; i<4; i++)
                    //{
                    //    Debug.Log(curQuizList[quizIndex].objective[i]);
                    //}
                    // 한번만
                    // 버튼
                    if(curQuizList[quizIndex].quizType == false)
                    { 
                        ShowObjectiveBtn(quizIndex);
                    }
                    else
                    {
                        GenerateSA_Keyword();
                        EmptyVirtualIF();
                        ShowVirtualKeyboard();
                        skipBtn.gameObject.SetActive(true);
                    }
                    //for (int i = 0; i < 4; i++)
                    //{
                    //    Debug.Log(curQuizList[quizIndex].objective[i]);
                    //}
                    //StartCoroutine(AIShouting());

                    // 제한시간 주기 (40초)
                    quizTimer = maxTime;

                    prevQuizState = quizState;
                }
            }
            #endregion

            #region 4. 문제풀기 타이머 종료 후 정답 알려주기
            if (quizState == QuizState.Ongoing && prevQuizState == quizState)
            {
                if(curQuizList[quizIndex].quizType == true)// 단답식 일 때만 동작
                {
                    if (usingNativeKeyboard)
                        UpdateNativeKeyboardInput();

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
                // 타임오버 (한번만)
                if (quizTimer <= 0.0f)
                {
                    newText.gameObject.SetActive(false); // 처음 풀어보는 퀴즈 텍스트 끄기
                    recentResultText.gameObject.SetActive(false); // 이전에 풀어봤던 문제인지 알려주는 텍스트 끄기
                    quizTimerText.gameObject.SetActive(false);
                    HideObjectiveBtn();
                    HideVirtualKeyboard();

                    isDialEnd = false; // 대화시작
                                       // 정답 안내 텍스트 띄우기

                    // 정답은 ...(천천히)
                    // string answerStr = string.Format(LocalizationTable.Get("game.quiz.answer_is_fmt"),
                    // curQuizList[quizIndex].objective[curQuizList[quizIndex].answer-1]);
                    string answerStr = "";

                    if (curQuizList[quizIndex].quizType == false)
                        answerStr = curQuizList[quizIndex].objective[curQuizList[quizIndex].answer-1] + LocalizationTable.Get("game.result.answer_suffix");
                    else
                    {
                        for(int i =0; i < curQuizList[quizIndex].saAnswers.Length; i++)
                        {
                            // if(!string.IsNullOrEmpty(answerStr) || !string.IsNullOrWhiteSpace(answerStr))
                            if(i > 0)
                            {
                                answerStr += LocalizationTable.Get("game.quiz.or");
                            }

                            answerStr += curQuizList[quizIndex].saAnswers[i];
                        }

                        answerStr += LocalizationTable.Get("game.quiz.is_correct");
                    }
                    
                    StartCoroutine(TypingAnswerText(answerStr, new TextMeshProUGUI[] { teacherText, questionText }));
                    // ~ 입니다!
                    quizState = QuizState.Result;
                }
            }
            #endregion

            #region 5. 채점하기
            if (quizState == QuizState.Result && quizState != prevQuizState)
            {
                if(isDialEnd)
                {
                    int friendTalentReward = 0; // 친구들이 문제를 맞혀 얻은 보상 (맞힌 친구당 +1)
                    int friendHeartReward = 0;  // 하트콜렉터 특성을 가진 친구들이 문제를 맞혀 얻은 보상 (맞힌 친구당 +1)
                    int friendScoreReward = 0;
                    // 한번만

                    // 정답체크해서 실패한 AI 찾기
                    //Debug.Log("내가 선택한 번호는 " + mySelAnswer);
                    //Debug.Log("정답은 " + curQuizList[quizIndex].objective[curQuizList[quizIndex].answer-1]);
                    //Debug.Log("내가 선택한 답은 " + objectiveBtns[mySelAnswer].TextMeshProLabel.text);
                    //Debug.Log(objectiveBtns[mySelAnswer].TextMeshProLabel.text.Length);
                    //Debug.Log(objectiveBtns[mySelAnswer].TextMeshProLabel.text.Length);
                    // 내가 틀렸는지 체크
                    refText.text = "";
                    // 친구들 정답 공개됐을 때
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

                    int answerIdx = 0; // 0이면 못고름, 1이면 오답, 2이면 정답
                    ClearSAKeyword();

                    if (mySelAnswer == -1 && curQuizList[quizIndex].quizType == false) // 정답을 고르지 못했을 경우 (객관식 경우에만 이것을 체크)
                    {
                        Debug.Log("정답 못고름");
                        answerIdx = 0;
                        inCorrect++;
                        if (inCorrect > 3) // 4개 이상 틀릴시 탈락
                        {
                            quizState = QuizState.End;
                        }
                        StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], false));
                        // O, X 표기
                        answerNodeList[quizIndex].correctImg.sprite = answerSprite[1];
                        StartCoroutine(answerNodeList[quizIndex].IPlayChildAnimOn());

                        // 정답 연출 (오답)
                        CorrectEffect(false);
                        
                        for(int i =0; i < quizLife.Length; i++)
                        {
                            if (quizLife[i].activeSelf == true)
                            { 
                                quizLife[i].SetActive(false);
                                break;
                            }
                        }

                        // 친구들 보상
                        // 달란트 버프 계수 적용 (위에서 적용해버리면 퀴즈 정답시 중복 적용 되어버림)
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

                        // 객관식 채점
                        if (curQuizList[quizIndex].quizType == false)
                        {
                            if(mySelAnswer == curQuizList[quizIndex].answer - 1)
                                a_IsAnswer = true;
                        }

                        // 단답식 채점
                        if (curQuizList[quizIndex].quizType == true)
                        {
                            for(int i =0; i < curQuizList[quizIndex].saAnswers.Length; i++)
                            {
                                string input   = GlobalValue.g_Language == Language.English
                                    ? virtualIF.text.ToLower()
                                    : virtualIF.text;
                                string correct = GlobalValue.g_Language == Language.English
                                    ? curQuizList[quizIndex].saAnswers[i].Replace(" ", string.Empty).ToLower()
                                    : curQuizList[quizIndex].saAnswers[i].Replace(" ", string.Empty);
                                if (input == correct)
                                    a_IsAnswer = true;
                            }
                        }

                        if (!a_IsAnswer)
                        {
                            answerIdx = 1;

                            // 내가 틀렸다면...
                            Debug.Log("오답");

                            // 이제 여기서 바로 끝내지 않음
                            //quizState = QuizState.End;

                            // 틀린횟수 증가
                            inCorrect++;
                            if(inCorrect > 3) // 4개 이상 틀릴시 탈락
                            {
                                quizState = QuizState.End;
                            }

                            StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], false));

                            // O, X 표기
                            answerNodeList[quizIndex].correctImg.sprite = answerSprite[1];

                            // 정답 연출 (오답)
                            CorrectEffect(false);
                            for (int i = 0; i < quizLife.Length; i++)
                            {
                                if (quizLife[i].activeSelf == true)
                                {
                                    quizLife[i].SetActive(false);
                                    break;
                                }
                            }
                            // 친구들 보상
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

                            // 내가 맞았다면...
                            Debug.Log("정답");

                            // 달란트
                            int AddTalentValue = (int)( ( ( (quizIndex + 1) - inCorrect) + (curQuizList[quizIndex].level * 2) ) * bonusTalent);

                            // 버프 계수 적용
                            AddTalentValue = (int)(AddTalentValue * GetBuffFactor(Buff.Talent));

                            // + 맞춘 친구들 보상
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

                            // + 맞춘 친구들 보상
                            AddScoreValue += friendScoreReward;
                            Debug.Log(friendScoreReward);


                            earnScore += AddScoreValue;
                            earnTalent  += AddTalentValue;
                            earnHeart   += friendHeartReward;
                            //Debug.LogWarning(AddScoreValue);
                            //Debug.LogWarning(friendScoreReward);

                            // ([현재까지 맞힌 퀴즈 수](현재퀴즈번호 - 틀린수) + [도전레벨에 의한 보정 경험치](도전레벨-1)*2) * bonusExp
                            earnExp += (int)(((quizIndex+1 - inCorrect) + ((rewardCBL - 1) * 2)) * bonusExp);
                            //Debug.Log(earnExp);
                            StartCoroutine(IUpdateUserQuizData(curQuizList[quizIndex], true));
                            // 보상 획득 연출
                            if(AddTalentValue > 0)
                                GetQuizTalent(AddTalentValue, quizTalentTr, quizTalentText, earnTalent, quizTalentEmitterPos);
                            if (friendHeartReward > 0)
                                GetQuizHeart(friendHeartReward, quizHeartTr, quizheartText, earnHeart, quizTalentEmitterPos);
                            if (AddScoreValue > 0)
                                StartCoroutine(IGetScoreEffect(AddScoreValue));
                            // 정답 연출 (정답)
                            if (quizIndex < curQuizList.Count-1)
                            {
                                CorrectEffect(true);
                            }
                            else
                            {
                                // 마지막 정답 연출
                                particleCorrectSmoke.Play();
                                particleCorrectText.Play();
                                particleCorrectTwinle.Play();
                            }

                            // O, X 표기
                            answerNodeList[quizIndex].correctImg.sprite = answerSprite[0];
                        }

                        // O, X 등장시키기
                        StartCoroutine(answerNodeList[quizIndex].IPlayChildAnimOn());
                    }

                    // 부연설명 (마지막 문제인 경우 부연설명 안함, 4개 틀려서 실패했을 경우 부연설명 안함.)
                    if (curQuizList[quizIndex].addDscp != null && curQuizList[quizIndex].addDscp.Length > 0 && (quizIndex < curQuizList.Count-1) && (inCorrect < 4) )
                    {
                        isDialEnd = false;
                        string addDscpStr =curQuizList[quizIndex].addDscp;
                        StartCoroutine(TypingAddDispText(addDscpStr, new TextMeshProUGUI[] { questionText }));
                    }
                    else
                    {
                        // 아직 끝이 아닌 경우
                        if (quizState != QuizState.End)
                        { 
                            isDialEnd = false;
                            string tempStr = "";
                            
                            // 실패했을 경우
                            if (inCorrect > 3)
                            {
                                GlobalValue.HapticVibration();

                                tempStr = LocalizationTable.Get("game.result.fail_during");
                            }
                            else
                            { 
                                // 모든 문제를 다 풀었고 통과했을 경우...
                                if(curQuizList.Count == quizIndex+1)
                                { 
                                    if (inCorrect == 0)
                                    {
                                        GlobalValue.Vibration();

                                        tempStr = LocalizationTable.Get("game.result.perfect");
                                        // 퍼펙트 보상획득
                                        
                                        // 이펙트 나열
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
                                        tempStr = LocalizationTable.Get("game.result.good_fmt", curQuizList.Count - inCorrect);
                                        // 통과 보상획득

                                        // 이펙트 나열
                                        particlePassTop.rateOverTime = 100;
                                        particlePassTop.Play();
                                        particleHighlightPass.Play();

                                        SoundManager.instance.PlaySFXSound(SFX.goodResult_Yay);
                                        SoundManager.instance.PlaySFXSoundDelayDelegate(SFX.goodResult_Fanfare, 0.5f);
                                    }
                                }
                                else // 퀴즈를 진행중인 경우
                                {
                                    if(answerIdx == 0)
                                    {
                                        GlobalValue.HapticVibration();

                                        tempStr = LocalizationTable.Get("game.result.timeout");
                                    }
                                    else if(answerIdx == 1)
                                    {
                                        GlobalValue.HapticVibration();

                                        tempStr = LocalizationTable.Get("game.result.wrong");
                                    }
                                    else
                                    {
                                        GlobalValue.Vibration();

                                        tempStr = LocalizationTable.Get("game.result.correct");
                                    }
                                }
                            }

                            StartCoroutine(TypingAddDispText(tempStr, new TextMeshProUGUI[] { teacherText, questionText}));
                        }
                        else // 4문제 틀려서 실패한 경우
                        {
                            isDialEnd = false;
                            string tempStr = LocalizationTable.Get("game.result.fail_final");

                            StartCoroutine(TypingAddDispText(tempStr, new TextMeshProUGUI[] { teacherText, questionText }));

                            // 이펙트 나열
                            particleRain.Play();

                            SoundManager.instance.PlaySFXSound(SFX.failResult_Fanfare);
                            SoundManager.instance.PlaySFXSound(SFX.failResult_Thunder);
                        }
                    }

                    if(quizState != QuizState.End) 
                        prevQuizState = quizState; // 맞췄을 경우에만 아래의 프로세스를 거친다. 틀렸을 경우엔 바로 End 프로세스로 건너뛴다.
                }
            }
            #endregion

            #region 6. 퀴즈 끝내기

            // 모든 퀴즈를 다풀었을 경우나 맞췄을 경우... (문제를 틀린경우는 이 과정을 거치지 않음)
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
                    if (quizIndex >= curQuizList.Count) // 1. 모든 퀴즈를 다 풀었을 경우...
                    {
                        quizState = QuizState.End;
                        // 끝내기
                    }
                    else
                    {
                        isDialEnd = false;
                        quizState = QuizState.None;
                        // 다음 퀴즈 풀기
                    }
                }
            }

            if(quizState == QuizState.End && quizState != prevQuizState)
            {
                // 결산창 보여주고 로비화면으로...
                if (isDialEnd == true)
                {
                    int updateLevel = 1;

                    if(inCorrect == 0) // 퍼펙트 멘트
                    {
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(0);
                        }
                    }
                    else if(inCorrect <= 3) // 일반 통과 멘트
                    {
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(1);
                        }
                    }

                    if (inCorrect > 3) // 실패 (나중에 강등 방어권 사용할 수 있게)
                    {
                        StartCoroutine(RequestUpdateEndGame(earnExp, earnScore, updateLevel, earnTalent, quizIndex, 0, GlobalValue.userData.CBL));

                        // 탈락 멘트
                        for (int i = 0; i < FriendManager.assignedList.Count; i++)
                        {
                            float randDelay = Random.Range(0, 0.7f);
                            FriendManager.assignedList[i].EndQuiz(2);
                        }

                    }
                    else
                    {
                        // 통과
                        StartCoroutine(RequestUpdateEndGame(earnExp, earnScore, updateLevel, earnTalent, quizIndex, 1, GlobalValue.userData.CBL));
                    }

                    // 공동체 경험치, 점수 추가
                    if(GlobalValue.userData.churchNo > 1)
                        StartCoroutine(IDevotionChurch(earnScore, earnExp, GlobalValue.userData.churchNo));
                    
                    DecreaseBuff(Buff.Talent);
                    ShowResultPopUp(curQuizList.Count, curQuizList.Count - inCorrect, earnScore, earnExp, earnTalent, quizIndex, earnHeart);
                    StartCoroutine(GlobalValue.IGetUserQuizData());
                    PlayLobbyBGM();
                    // 변수 초기화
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

        #region 타이머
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

                // 퀴즈 시작후 8초 이후, 6초 이상일 때, 짝수초라면
                if((int)quizTimer % 2 == 0 && quizTimer < (maxTime-8))
                {
                    // 주기적인 패시브 특수 능력에 대한 함수 호출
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
    // 정답 연출하기
    public void CorrectEffect(bool isCorrect)
    {
        if(isCorrect)
        {
            // 정답 연출 (정답)
            particleDefCorrectText.sprite = correctTextSpr[0];
            SoundManager.instance.PlaySFXSound(SFX.correct);
        }
        else
        {
            // 정답 연출 (오답)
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
    IEnumerator IDevotionChurch(int score, int exp, int churchNo) // 퀴즈 풀고나면 공동체에 점수, 경험치 기여하기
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
        // 앱 강제 종료에 대비해 퀴즈를 시작하자마자 유저 도전레벨을 1 감소시킨다. (만약 퀴즈를 모두 풀면 정상적으로 퀴즈레벨이 증가하게 된다.)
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
        
        // 퀴즈 진행중 영향을 미치는 친구들의 능력치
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
                                // 하트 능력치는 여기서말고 따로... 게임 접속시, 친구들 배정시마다 새로고침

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

        // 공동체에 가입되어 있다면...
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
                    // 경험치 보너스
                    case GameAbilityType.ExpBonus :
                    { 
                        float addValue = gaNode[i].startValue / 100;
                        bonusExp += bonusExp * addValue;
                        break;
                    }

                    // 점수 보너스
                    case GameAbilityType.ScoreBonus:
                    { 
                        float addValue = gaNode[i].startValue / 100;
                        bonusScore += bonusScore * addValue;
                        break;
                    }
                    // 달란트 보너스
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
        // 우선 주간정보 초기화해야하는지 확인부터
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
                form.AddField("Input_clear", increaseCL); // 1이면 도전레벨 증가, 0이면 1 감소
                form.AddField("Input_chanllengeLevel", cl);

                www = UnityWebRequest.Post(GlobalValue.RequestUpdateEndQuiz, form);

                yield return www.SendWebRequest();

                if (www.error == null)
                {
                    sz = enc.GetString(www.downloadHandler.data);
                    if (sz.Contains("UpdateSuccess"))
                    {
                        // 성공
                        StartCoroutine(IGetUserData());
                        yield break;
                    }
                    else
                    {
                        // 정보 받아오기 실패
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
        
        Instantiate(getScorePrefab, GameObject.Find("View - QuizHeader").transform).GetComponent<GetRewardMsg>().getValueText.text = CurrencyFormatter.Format(value);

        timer = 0.0f;

        while (true)
        {
            scale = animCurve.Evaluate(timer);
            quizScoreText.rectTransform.localScale = Vector2.one * scale;

            if (timer > 1.0f)
            { 
                prevValue = (int)CurrencyFormatter.Parse(quizScoreText.text);
                prevValue += value;
                quizScoreText.text = CurrencyFormatter.Format(prevValue);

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
    public void GetQuizTalent(int value, Transform imgTr, TextMeshProUGUI text, int finalVal, Transform emitterTr) // 퀴즈에서 달란트를 획득할 때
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
            // 값을 받아 그 숫자만큼 올리는 연출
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
            // 값을 받아 그 숫자만큼 올리는 연출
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

        // 값을 받아 그 숫자만큼 올리는 연출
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
    public void GetQuizHeart(int value, Transform imgTr, TextMeshProUGUI text, int finalVal, Transform emitterTr) // 퀴즈에서 하트를 획득할 때
    {
        // 값을 받아 그 숫자만큼 올리는 연출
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
        long prevValue = CurrencyFormatter.Parse(text.text);
        prevValue++;
        text.text = CurrencyFormatter.Format(prevValue);
        GlobalValue.HapticVibration();
        SoundManager.instance.PlaySFXSound(SFX.talent);
    }
    void Talent100IncreaseEffect(TextMeshProUGUI text)
    {
        long prevValue = CurrencyFormatter.Parse(text.text);
        prevValue += 100;
        text.text = CurrencyFormatter.Format(prevValue);
        GlobalValue.HapticVibration();
        SoundManager.instance.PlaySFXSound(SFX.talent);
    }
    public void EndTalentIncreaseEffect(TextMeshProUGUI text, int finalVal)
    {
        text.text = CurrencyFormatter.Format(finalVal);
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
    // 성경퀴즈 시작버튼 클릭시 동작함수, 매개변수는 해당퀴즈 도전레벨
    public int SetBibleQuiz(int p_CL)
    {

        // 1. 도전레벨과 같은 레벨문제 가져오기.
        // 2. 사용자레벨이 높아질수록 도전레벨보다 높은 문제 가져오기.

        int minLv  = 1;  // 문제 최소 난이도
        int maxLv  = p_CL;  // 문제 최대 난이도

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

        //int num    = GlobalValue.userData.CBL + 9;  // 문항 출제 수
        int num = 10 + ((GlobalValue.userData.CBL - 1) / 5) - 3;  // 문항 출제 수
        if (num > 12)
            num = 12;
        //maxLv += (int)(GlobalValue.userData.level / 100.0f);

        if (maxLv > 30) // 최대 난이도 제한
            maxLv = 30;

        List<Quiz> nodeList = new List<Quiz>();
        int minIndex = -1;   // 최소 난이도 첫번째 퀴즈의 인덱스
        int count = 0;       // 난이도 범위 안의 퀴즈 개수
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

        int length = GlobalValue.bibleQuizList.Count; // 총 문제의 수

        if (length - minIndex < count)
            return -1;

        if (minIndex < 0)
            return -1;

        nodeList = GlobalValue.bibleQuizList.GetRange(minIndex, count); // 잘라낸 문제

        curQuizList = new List<Quiz>();

        if(nodeList.Count < num) // 잘라낸 문항의 개수가 출제해야할 문항의 수보다 적다면
        {
            num = nodeList.Count;
        }

        #region 퀴즈 뽑기
        // Option C:
        // 1. 틀린 문제 최대 3개 먼저 뽑기
        // 2. 부족한 복습 슬롯은 현재 난이도(maxLv)로 채우기
        // 3. 나머지 (num-3)개를 현재 난이도에서 채우기 (중복 없음)

        const int reviewSlots = 3;

        // 틀린 문제 풀 구성 (nodeList 내에서)
        List<Quiz> wrongPool = new List<Quiz>();
        for (int i = nodeList.Count - 1; i >= 0; i--)
        {
            if (GlobalValue.wrongQuizIds.Contains(nodeList[i].id))
            {
                wrongPool.Add(nodeList[i]);
                nodeList.RemoveAt(i);
            }
        }

        // 현재 난이도 풀 구성 (nodeList 내에서, wrongPool 제외 후 남은 것)
        List<Quiz> maxLvPool = new List<Quiz>();
        for (int i = nodeList.Count - 1; i >= 0; i--)
        {
            if (nodeList[i].level == maxLv)
            {
                maxLvPool.Add(nodeList[i]);
                nodeList.RemoveAt(i);
            }
        }

        // 복습 슬롯: 틀린 문제 최대 3개
        List<Quiz> reviewPicks = new List<Quiz>();
        while (reviewPicks.Count < reviewSlots && wrongPool.Count > 0)
        {
            int idx = Random.Range(0, wrongPool.Count);
            reviewPicks.Add(wrongPool[idx]);
            wrongPool.RemoveAt(idx);
        }
        // 틀린 문제가 부족하면 현재 난이도에서 채우기
        while (reviewPicks.Count < reviewSlots && maxLvPool.Count > 0)
        {
            int idx = Random.Range(0, maxLvPool.Count);
            reviewPicks.Add(maxLvPool[idx]);
            maxLvPool.RemoveAt(idx);
        }

        // 메인 슬롯: (num - reviewSlots)개를 현재 난이도에서 채우기
        int mainSlots = Mathf.Max(0, num - reviewSlots);
        List<Quiz> mainPicks = new List<Quiz>();
        while (mainPicks.Count < mainSlots && maxLvPool.Count > 0)
        {
            int idx = Random.Range(0, maxLvPool.Count);
            mainPicks.Add(maxLvPool[idx]);
            maxLvPool.RemoveAt(idx);
        }
        // maxLvPool 부족 시 나머지 nodeList에서 보충
        while (mainPicks.Count < mainSlots && nodeList.Count > 0)
        {
            int idx = Random.Range(0, nodeList.Count);
            mainPicks.Add(nodeList[idx]);
            nodeList.RemoveAt(idx);
        }

        curQuizList.AddRange(mainPicks);
        curQuizList.AddRange(reviewPicks);
        num = curQuizList.Count;

        // 난이도 순서로 정렬 후 앞 70% 섞기
        curQuizList.Sort(CompLevelASC);

        int minIdx = 0;
        int maxIdx = (int)(curQuizList.Count * 0.7f);

        for (int i = minIdx; i < maxIdx; i++)
        {
            int randIdx = Random.Range(minIdx, maxIdx + 1);
            Quiz tempQuiz = curQuizList[randIdx];
            curQuizList[randIdx] = curQuizList[i];
            curQuizList[i] = tempQuiz;
        }
        #endregion

        #region 단답식 퀴즈 넣기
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

        if (saMinIndex >= 0 && saCount > 0)
        {
            nodeListSA = GlobalValue.bibleQuizSAList.GetRange(saMinIndex, saCount);

            // 현재 난이도와 같은 SA 문제가 없으면 maxLv 조건 없이 랜덤 픽
            bool hasMaxLvSA = nodeListSA.Exists(q => q.level == maxLv);

            int saAddCount = Mathf.Min(3, nodeListSA.Count);
            bool isOnePick = false;
            for (int i = 0; i < saAddCount;)
            {
                int randIdx = Random.Range(0, nodeListSA.Count);

                // 한 문제는 현재 난이도와 동일한 난이도로 (가능한 경우)
                if(isOnePick == false && hasMaxLvSA)
                {
                    if (nodeListSA[randIdx].level == maxLv)
                    {
                        curQuizList.Add(nodeListSA[randIdx]);
                        nodeListSA.RemoveAt(randIdx);
                        isOnePick = true;
                        num++;
                        i++;
                    }
                }
                else
                {
                    curQuizList.Insert(curQuizList.Count-1 , nodeListSA[randIdx]);
                    nodeListSA.RemoveAt(randIdx);
                    isOnePick = true;
                    num++;
                    i++;
                }
            }
        }
        #endregion

        #region 상단 정답 노드 생성
        // 상단에 맞았는지 틀렸는지 표시하는거 생성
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
        // 오름차순(ASC)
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

        // 선생님 캐릭터 문제 읊기
        //StartCoroutine(TypingText(curQuiz.quiz, teacherText));

        // 화면 상단에 문제띄우기
        StartCoroutine(TypingText(curQuiz.quiz, new TextMeshProUGUI[] { questionText }, true));
    }

    #region 버튼 OnOff 관련 함수
    void ButtonOnOffSwitch(int index)
    {
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            if (i == index)
            {
                // 눌린버튼 전환
                objectiveBtns[i].GetComponent<Image>().sprite = buttonOnOff[1];
                objectiveBtns[i].TextMeshProLabel.color = selectedObjBtnTxtColor;
            }
            else
            {
                // 안눌린버튼 전환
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
                // 눌린버튼 전환
                objectiveBtns_LongIdx[i].GetComponent<Image>().sprite = buttonOnOff_LongIdx[1];

                objectiveBtns_Long[i].TextMeshProLabel.color = Color.white;
                objectiveBtns_Long[i].GetComponent<Image>().color = new Color(0f/255.0f, 0f/255.0f, 0/255.0f, 0.5f);
            }
            else
            {
                // 안눌린버튼 전환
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
    void ShowObjectiveBtn(int index) // 매개변수 index는 현재 퀴즈의 인덱스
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
            // 문자열 길이가 17을 초과하는 경우
            if (objStrs[i].Length > 13)
            {
                // 14번째 인덱스부터 공백이 있을 경우... 
                int emptyIdx = objStrs[i].IndexOf(" ", 14);
                if (emptyIdx >= 10)
                {
                    objStrs[i] = objStrs[i].Insert(emptyIdx + 1, "\n");
                }
            }

            objectiveBtns[i].gameObject.SetActive(true);
            objectiveBtns[i].TextMeshProLabel.text = objStrs[i];
            var lt = objectiveBtns[i].TextMeshProLabel.GetComponent<LocalizedText>();
            if (lt != null) lt.SetKey("");
        }

        // 버튼 위치 섞기
        for (int i = 0; i < objectiveBtns.Length; i++)
        {
            int ranIdx = Random.Range(0, objectiveBtns.Length);

            // 서로 위치 뒤바꾸기
            //  현재 나의 위치 파악해두기
            int myPosIdx = -1;
            for (int j = 0; j < objectiveBtnPos.Length; j++)
            {
                if (objectiveBtns[i].transform.parent == objectiveBtnPos[j])
                {
                    myPosIdx = j;
                }
            }
            //  위치 바꿀 상대방 먼저 파싱해놓기
            Transform otherRect = objectiveBtnPos[ranIdx].GetChild(0);

            // 내 위치 상대방으로 넘기기
            objectiveBtns[i].transform.SetParent(objectiveBtnPos[ranIdx]);
            RectTransform tarRect = objectiveBtnPos[ranIdx].GetComponent<RectTransform>();
            objectiveBtns[i].transform.position = new Vector2(
                                                            tarRect.anchoredPosition.x + (tarRect.sizeDelta.x / 2),
                                                            tarRect.anchoredPosition.y + (tarRect.sizeDelta.y / 2));

            // 상대 위치 내가 있던 위치로 가져오기
            otherRect.SetParent(objectiveBtnPos[myPosIdx]); // 여기가 내가 원래 있었던 위치가 되어야함.
            RectTransform myRect = objectiveBtnPos[myPosIdx].GetComponent<RectTransform>();
            otherRect.position = new Vector2(
                                                            myRect.anchoredPosition.x + (myRect.sizeDelta.x / 2),
                                                            myRect.anchoredPosition.y + (myRect.sizeDelta.y / 2));
        }
    }
    void ShuffleObjBtn_Long(string[] objStrs)
    {
        buttonRowsObj.SetActive(true); // OnEnable fires on LocalizedText before we override text
        for(int i =0; i < objectiveBtns_Long.Length; i++)
        {
            objectiveBtns_Long[i].TextMeshProLabel.text = objStrs[i];
            var lt = objectiveBtns_Long[i].TextMeshProLabel.GetComponent<LocalizedText>();
            if (lt != null) lt.SetKey("");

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
    #region 타이핑 관련 함수
    // N번째 문제입니다.
    // 무엇일까요?
    // 문제에 대한 설명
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
    // 오답입니다. 정답입니다. 다음 문제 준비해주세요.
    // 문제에 대한 추가 설명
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

        // 텍스트 넣기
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

        // 위에서 텍스트 다 표출하면(스킵한 것도 마찬가지) 아래서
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
                // 빨간 버튼으로 변경
                isDialEnd = true;
                isSkip = false;
                yield break;
            }

            yield return null;
        }
    }
    // 정답 말해주는 타이퍼
    public IEnumerator TypingAnswerText(string str, TextMeshProUGUI[] textUI)
    {
        for (int i = 0; i < textUI.Length; i++)
        {
            textUI[i].text = "";
        }

        skipBtn.GetComponent<Image>().sprite = skipSprite;
        skipBtn.gameObject.SetActive(true);

        string temp = LocalizationTable.Get("game.result.answer_is");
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
                yield return new WaitForSeconds(0.35f);  // "..." 쿨타임
            else
                yield return new WaitForSeconds(0.03f); // "정답은" 쿨타임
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
                        textUI[j].text = textUI[j].text.Replace(LocalizationTable.Get("game.result.answer_suffix_long"), "");
                        textUI[j].text = textUI[j].text.Substring(0, 12) + LocalizationTable.Get("game.result.answer_suffix_truncated");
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
                quizConfirm.challengeLevelText.text = LocalizationTable.Get("game.quiz.challenge_level_fmt", GlobalValue.userData.CBL);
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


            // 재화, 레벨, 경험치 새로고침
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
                CBLText.text = LocalizationTable.Get("game.quiz.challenge_level_fmt", GlobalValue.userData.CBL);
        }
    }
    public void SetUserProfile()
    {
        // 재화, 레벨, 경험치 새로고침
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
            CBLText.text = LocalizationTable.Get("game.quiz.challenge_level_fmt", GlobalValue.userData.CBL);
    }
    public void UpdateUserMoney()
    {
        talentText.text = CurrencyFormatter.Format(GlobalValue.userData.talent);
        heartText.text  = GlobalValue.userData.heart.ToString("#,##0"); // 하트는 기존 표기 유지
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
        form.AddField("Input_quizType", quiz.quizType ? 1 : 0);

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

    #region 알람 관련 함수
    Coroutine alarmCo = null;
    public void NewAlarmConfirm()
    {
        // 접속했을 때 확인                            *
        // 5분마다 (플레이타임 업데이트 될 때) 확인    *
        // 퀴즈 끝날 때마다 확인                       *
        // 메일 읽을 때마다 확인                       *
        // 지원서 수령하거나 거절할 때마다 확인        *
        // 도전과제 보상 수령할 때마다 확인
        if (this == null || !gameObject.activeInHierarchy)
            return;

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
    public bool CheckAheivement() // 완료됐지만 보상을 미수령한 도전과제가 있는지 체크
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

            // 완료된 미션일 경우 true 리턴
            if ((progressValue / data.achieveGoal) >= 1)
            {
                //Debug.LogWarning("알람 !!!!!!!!!!! : " + data.content);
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

    // 미션할 때 달란트, 하트 띄우는거 가져감.
    public void TakeMoneyBack(Transform takerTr)
    {
        talentBackground.parent = takerTr;
        heartBackground.parent = takerTr;
    }

    // 달란트, 하트 띄우는 것을 다시 메인Lobby로 돌려줌
    public void ReturnMoneyBack()
    {
        talentBackground.parent = originParent;
        heartBackground.parent = originParent;
    }

    #region 버프 관련 함수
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
        // 기존 버프 노드가 있다면 모두 삭제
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

        // 이전에 저장했던 달란트 버프의 개수 구해오기
        int buffTalentLastIndex = 0; // 마지막으로 저장했던 버프의 인덱스
        if(PlayerPrefs.HasKey("Buff_Talent_LastIndex"))
        {
            buffTalentLastIndex = PlayerPrefs.GetInt("Buff_Talent_LastIndex");
        }
        
        System.DateTime dateToday = System.DateTime.ParseExact(today, dateFormat, null);

        // 저장했던 개수만큼 달란트 버프 조회하기.
        if (buffTalentLastIndex > 0)
        {
            int deleteCount = 0;
            for (int i = 1; i <= buffTalentLastIndex; i++)
            {
                string buffKey = "Buff_Talent_" + i;
                if (PlayerPrefs.HasKey(buffKey))
                {
                    // 이전에 저장했던 달란트 버프가 있다면...
                    buffTalentData = PlayerPrefs.GetString(buffKey);
                    buffTalentData = buffTalentData.Replace(" ", "");
                    if(deleteCount > 0)
                    {
                        int index = i - deleteCount;
                        if(index > 0)
                        {
                            string prevBuffKey = "Buff_Talent_" + index;
                            PlayerPrefs.SetString(prevBuffKey, buffTalentData);
                            // 새로운 키를 할당했다면 기존 키는 필요 없으므로 삭제
                            PlayerPrefs.DeleteKey(buffKey);
                            buffKey = prevBuffKey;
                        }
                    }

                    string[] buffSplit = buffTalentData.Split(","); // 날짜, 찬스, 효과로 나누기
                    if (buffSplit.Length < 3)
                    {
                        PlayerPrefs.DeleteKey(buffKey);
                        deleteCount++;
                        continue;
                    }
                    string buffDateStr = buffSplit[0];
                    System.DateTime buffDate = System.DateTime.ParseExact(buffDateStr, dateFormat, null);
                    int compareVal = System.DateTime.Compare(dateToday, buffDate);

                    // compareVal이 0보다 작은 경우 -> 오늘이 더 이전          (에러)
                    // compareVal이 0과   같은 경우 -> 오늘과 버프 날짜가 같음 (버프 유효)
                    // compareVal이 0보다 큰   경우 -> 버프날짜가 더 이전      (버프 무효)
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
                    // 해당키만 존재하지 않을 경우...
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
        int buffTalentLastIndex = 0; // 마지막으로 저장했던 버프의 인덱스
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

        //Debug.LogWarning(buff.ToString() + "버프계수: " + returnVal);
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
                            // 키 삭제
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
        // 기존에 있던 퀴즈버프리스트 청소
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

    #region 가상 키보드 관련 함수
    public void EmptyVirtualIF() // 가상 키보드 인풋필드 비우기
    {
        //virtualIF.text = "";
        virtualKeyboard.Clear();
    }
    public void ShowVirtualKeyboard() // 가상 키보드 띄우기 (언어 설정에 따라 분기)
    {
        Language lang = GlobalValue.g_Language;

        if (lang == Language.Korean || lang == Language.English)
        {
            virtualKeyboard.DefaultLanguage = lang == Language.Korean
                ? VirtualKeyboard.kLanguage.kKorean
                : VirtualKeyboard.kLanguage.kEnglish;
            virtualKeyboard_Kor.SetActive(true);
            usingNativeKeyboard = false;
            TakeGUIs();
        }
        else
        {
            // 중국어 번체 / 일본어: 네이티브 키보드 사용
            virtualKeyboard_Kor.SetActive(false);
            usingNativeKeyboard = true;
            nativeKeyboard = TouchScreenKeyboard.Open(
                "",
                TouchScreenKeyboardType.Default,
                false, false, false, false
            );
        }
    }

    public void HideVirtualKeyboard() // 가상 키보드 감추기
    {
        virtualKeyboard_Kor.SetActive(false);
        if (usingNativeKeyboard)
        {
            if (nativeKeyboard != null)
                nativeKeyboard.active = false;
            nativeKeyboard = null;
            usingNativeKeyboard = false;
            ResetBlockPosition();
        }
        ReturnGUIs();
    }

    private void UpdateNativeKeyboardInput()
    {
        if (nativeKeyboard == null) return;

        // 글자수 제한 적용 후 virtualIF에 반영
        string text = nativeKeyboard.text;
        if (text.Length > VirtualKeyboard.MaxTextCount)
            text = text.Substring(0, VirtualKeyboard.MaxTextCount);
        virtualIF.text = text;

        // Block 위치를 네이티브 키보드 높이만큼 위로 올리기
        if (blockRect != null)
        {
            float kbHeight = nativeKeyboard.active ? TouchScreenKeyboard.area.height : 0f;
            if (kbHeight > 0f)
            {
                Canvas rootCanvas = blockRect.GetComponentInParent<Canvas>().rootCanvas;
                float canvasHeight = rootCanvas.GetComponent<RectTransform>().rect.height;
                float kbInCanvas = kbHeight * (canvasHeight / Screen.height);
                blockRect.anchoredPosition = new Vector2(blockRect.anchoredPosition.x, kbInCanvas);
            }
            else
            {
                ResetBlockPosition();
            }
        }

        // 키보드가 닫혔으면 정리
        var status = nativeKeyboard.status;
        if (status == TouchScreenKeyboard.Status.Done     ||
            status == TouchScreenKeyboard.Status.Canceled ||
            status == TouchScreenKeyboard.Status.LostFocus)
        {
            nativeKeyboard = null;
            usingNativeKeyboard = false;
            ResetBlockPosition();

            // Enter/Return(Done) 입력 시 스킵 버튼과 동일하게 동작
            if (status == TouchScreenKeyboard.Status.Done)
                OnSkipPressed();
        }
    }

    private void ResetBlockPosition()
    {
        if (blockRect != null)
            blockRect.anchoredPosition = new Vector2(blockRect.anchoredPosition.x, 0f);
    }

    public void OnSkipPressed()
    {
        GlobalValue.HapticVibration();

        if (quizState == QuizState.Ongoing && prevQuizState == quizState && quizTimer > 0.0f)
        {
            quizTimer = 0.5f;
            skipBtn.gameObject.SetActive(false);
            SoundManager.instance.StopSFXSound(SFX.timerQuiz);
            for (int i = 0; i < FriendManager.assignedList.Count; i++)
                FriendManager.assignedList[i].UserTimerSkip();
        }
        else
        {
            isSkip = true;
            skipBtn.gameObject.SetActive(false);
        }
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
        
        // 답안 가져오기
        string answerStr = curQuizList[quizIndex].saAnswers[0];

        // 공백 수 기억하기
        int spaceCount = answerStr.Count(f => (f == ' '));

        // 공백 수 뺀 만큼 키워드 생성
        int keywordCount = answerStr.Length - spaceCount;

        // 인풋필드 길이 제한
        virtualIF.characterLimit = keywordCount;
        VirtualKeyboard.MaxTextCount = keywordCount;
        
        GameObject rowObj = null;
        for(int i =0; i < answerStr.Length; i++)
        {
            if (i % 8 == 0) // 6글자마다 Row 생성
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
                    // 키워드 생성과 동시에 리스트 저장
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