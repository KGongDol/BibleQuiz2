using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using System.Collections.Generic;
using UnityEngine.Networking;
using System.Collections;
using SimpleJSON;
using UnityEngine.Serialization;

public class NonSenseQuiz
{
    public string quizStr;
    public string answerStr;
}

public class WordQuiz
{
    public string quizSentenceEng;   // English sentence with ______
    public string quizSentenceKor;   // Korean sentence with ______
    public string answerEng;         // English answer word (lowercase)
    public string answerKor;         // Korean answer syllables
    public string translationKor;    // Korean translation
    public string translationEng;    // English translation
    public string translationJpn;    // Japanese translation
    public string translationZhTw;   // Chinese Traditional translation
}

public class PuzzleBalloonManager : MonoBehaviour
{
    enum QuizState
    {
        Ready,
        Playing,
        End,
    }
    QuizState quizState = QuizState.Ready;

    private static PuzzleBalloonManager instance = null;

    public GameObject       puzzleQuizPanel;        // 시작 3초 타이머가 끝나면 오픈
    public Transform        answerPanelTr;          // 정답 키워드 노드 여기다가
    [FormerlySerializedAs("puzzleText")]
    public TextMeshProUGUI  originLangQuizText;     // Text_OriginLangaugeQuiz: 현재 언어 번역 문장
    public TextMeshProUGUI  quizSentenceText;       // Text_Quiz: 빈칸 채우기 문장 (Inspector에서 연결 필요)
    public TextMeshProUGUI  puzzleTimerText;        // 퀴즈 타이머 텍스트
    public GameObject       guidePanel;
    public TextMeshProUGUI  timerText;              // 퍼즐 자체 시작하는 타이머 텍스트
    public GameObject       answerKeywordPrefab;    // 정답 키워드 프리팝
    public GameObject[]     keywordBalloonPrefab;   // 키워드 풍선 프리팝
    public TouchCamera      touchCam;
    public GameObject       msgPrefab;
    public UIButton         skipQuizBtn;            // 퀴즈 스킵 버튼
    List<WordQuiz>          wordQuizList        = new List<WordQuiz>();
    string                  currentAnswerStr    = "";
    List<TextMeshProUGUI>   answerKeywordList   = new List<TextMeshProUGUI>();
    bool[]                  answerResult;
    //Dictionary<TextMeshProUGUI, bool> answerKeywordDic = new Dictionary<TextMeshProUGUI, bool>();
    List<GameObject> answerBalloon = new List<GameObject>();
    public Transform nodeListTr;
    int curQuizIndex    = -1;
    bool            nextQuiz        = false;
    
    internal float  puzzleOriginTimer = 180f;
    internal float  puzzleTimer;

    float           timer           = 4f;
    float           balloonCoolTimer = 0.5f;
    int             answerValuePer = 80; // 정답 키워드 생산할 확률
    int             correctCount = 0;       // 맞춘 문제 수
    int earnTalent = 0;
    int earnHeart  = 0;
    int earnScore  = 0;
    int earnExp    = 0;

    // 퀴즈 방식은 어떻게 할 것인가? (몇 문제?) or (고스탑?) or (타이머가 다 될때까지?)
    // 타이머가 다 될때까지 방식은 -> 퀴즈를 맞추면 타이머 조금 추가?
    // 보상은 어떻게?

    public GameManager gameManager;
    float skipBtnCoolTime = 0.0f;
    // 퀴즈 넘어가기 버튼 만들기 (대신 패널티 부과) (시간 -20)


    void Awake()
    {
        if (null == instance)
        {
            //이 클래스 인스턴스가 탄생했을 때 전역변수 instance에 게임매니저 인스턴스가 담겨있지 않다면, 자신을 넣어준다.
            instance = this;
        }
        else
        {
            //만약 씬 이동이 되었는데 그 씬에도 Hierarchy에 GameMgr이 존재할 수도 있다.
            //그럴 경우엔 이전 씬에서 사용하던 인스턴스를 계속 사용해주는 경우가 많은 것 같다.
            //그래서 이미 전역변수인 instance에 인스턴스가 존재한다면 자신(새로운 씬의 GameMgr)을 삭제해준다.
            Destroy(this.gameObject);
        }
    }

    public static PuzzleBalloonManager Instance
    {
        get
        {
            if (null == instance)
            {
                return null;
            }
            return instance;
        }
    }

    // 1. 우선 퀴즈 할거냐고 물어보기
    //  - 시작하면 3초 타이머
    //  - 아니면 로비 화면으로 돌아가기
    // 2. 시작하면 3초 후 문제랑 답안 글자 수 주어짐.
    // 3. 가-힣 중 랜덤으로 풍선 주기적으로 띄우기
    // 4. 답안 글자 별로 분류해서 지속적으로 띄우기.
    // 5. 풍선 기회는 3번?
    void Start()
    {
        SetEnglishWordQuizList(); // 논센스 퀴즈 세팅

        skipQuizBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (puzzleTimer < 20f)
                return;
            skipQuizBtn.Interactable = false;
            skipBtnCoolTime = 3.0f;
            // 다음 퀴즈로...
            NextQuiz();
            // 시간초 패널티 부과

            WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 200.0f;
            int addVal = AddQuizTimer(-20);
            msg.warningMsg.text = LocalizationTable.Get("game.balloon.penalty_fmt", addVal);
            msg.warningMsg.color = new Color(0.8584906f, 0.3570696f, 0.3523051f);
            AllExplosion();
        });
    }

    private void OnEnable()
    {
        PuzzleInit();

        gameManager.talentText.text = 0.ToString();
        gameManager.heartText.text = 0.ToString();
    }

    void Update()
    {
        if (skipBtnCoolTime > 0f)
            skipBtnCoolTime -= Time.deltaTime;
        else
            skipQuizBtn.Interactable = true;

        PuzzleStartTimer(); // 시작 타이머
        PuzzleTimer();      // 퀴즈 타이머 진행
        QuizProcess();      // 퀴즈 프로세스 진행
        BalloonSensor();    // 풍선 터치 감지
    }
    
    void QuizProcess() // 퀴즈 본격적으로 시작
    {
        // 1. Display Quiz
        if (curQuizIndex < 0)
            return;
        
        DisplayQuiz();
        GenerateBalloon();
    }

    void BalloonSensor() // 풍선 터치 감지
    {
        // 하트 풍선 터치 감지
        if (Input.GetMouseButtonDown(0))
        {
            // UI를 터치중이 아닐 때 가능
            if (!touchCam.IsPointerOverUIObject())
            {
                Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero, 15.0f);
                if (hit.transform != null)
                {
                    if (hit.transform.tag == "KeywordBalloon")
                    {
                        KeywordBalloon keyword = hit.transform.GetComponent<KeywordBalloon>();
                        keyword.GetComponent<Collider2D>().enabled = false;
                        CheckKeyword(keyword);
                    }
                }
            }
        }
    }

    public void CheckAnswer()
    {
        if (answerResult.Length < 1)
            return;

        for(int i =0; i < answerKeywordList.Count; i++)
        {
            if(answerKeywordList[i].IsActive() == false)
            {
                return;
            }
        }

        for(int i =0; i < answerResult.Length; i++)
        {
            // 아직 정답처리가 안된 키워드가 있다면...
            if (!answerResult[i])
                return;
        }
        
        GameManager.Instance.CorrectEffect(true);

        // 모든 정답처리가 완료됐다면...
        WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
        msg.GetComponent<RectTransform>().position -= Vector3.up * 200.0f;
        int addVal = AddQuizTimer(10);
        msg.warningMsg.text = LocalizationTable.Get("game.balloon.bonus_fmt", addVal);
        msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);

        if(correctCount < 10)
            nodeListTr.GetChild(correctCount).GetComponent<AnswerNode>().CheckOn();
        correctCount++;

        if(GlobalValue.userData.isNonsense == false)
        {
            earnScore += (correctCount * 10) + (GlobalValue.userData.level / (11 - correctCount) * 3);
            earnExp += (correctCount * 10) + (GlobalValue.userData.level / (11 - correctCount) * 3);
        }
        
        //if(correctCount == 1)
        //{
        //    EndGame();
        //}

        // 3번째 정답시 => 하트10개, 6번째 정답시 => 하트 20개, 10번째 정답시 => 하트 30개
        if (correctCount == 3 && GlobalValue.userData.isNonsense == false)
        {
            int heartReward = 10;
            earnHeart += heartReward;
            msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
            msg.warningMsg.text = LocalizationTable.Get("game.balloon.heart_reward_fmt", heartReward);
            msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
            gameManager.GetQuizHeart(heartReward, gameManager.lobbyHeartImg.transform, gameManager.heartText, earnHeart, gameManager.quizTalentEmitterPos);
        }
        else if(correctCount == 6 && GlobalValue.userData.isNonsense == false)
        {
            int heartReward = 20;
            earnHeart += heartReward;
            msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
            msg.warningMsg.text = LocalizationTable.Get("game.balloon.heart_reward_fmt", heartReward);
            msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
            gameManager.GetQuizHeart(heartReward, gameManager.lobbyHeartImg.transform, gameManager.heartText, earnHeart, gameManager.quizTalentEmitterPos);
        }
        else if(correctCount == 10)
        {
            if(GlobalValue.userData.isNonsense == false)
            {
                int heartReward = 40;
                earnHeart += heartReward;
                msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
                msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
                msg.warningMsg.text = LocalizationTable.Get("game.balloon.heart_reward_fmt", heartReward);
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
                gameManager.GetQuizHeart(heartReward, gameManager.lobbyHeartImg.transform, gameManager.heartText, earnHeart, gameManager.quizTalentEmitterPos);
            }

            // 게임 끝내기
            EndGame();
            return;
        }
        else
        {
            if (GlobalValue.userData.isNonsense == false)
            {
                int talentReward = 100 * correctCount;
                earnTalent += talentReward;
                msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
                msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
                msg.warningMsg.text = LocalizationTable.Get("game.balloon.talent_reward_fmt", talentReward);
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
                gameManager.GetQuizTalent(talentReward, gameManager.lobbyTalentImg.transform, gameManager.talentText, earnTalent, gameManager.quizTalentEmitterPos);
            }
        }

        //모든 풍선 터뜨리기
        AllExplosion();

        // 다음 퀴즈로 ㄱㄱ
        Invoke("NextQuiz", 1.0f);
    }
    bool CheckKeyword(KeywordBalloon keyword)
    {
        WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
        msg.GetComponent<RectTransform>().position = Camera.main.WorldToScreenPoint(keyword.transform.position + (Vector3.up * 0.6f));
        // 이미 정답으로 체크된 키워드는 어떻게 스킵할 것인가?
        for (int i =0; i < answerKeywordList.Count; i++)
        {
            if(answerResult[i])
            {
                continue;
            }
            
            if(currentAnswerStr[i] == keyword.keyword)
            {
                // 정답일 경우

                // 정답 풍선 리스트에서 해당 풍선 제거
                for (int j = 0; j < answerBalloon.Count; j++)
                {
                    if (answerBalloon[j] != null)
                    {
                        if (answerBalloon[j] == keyword.gameObject)
                        {
                            answerBalloon.RemoveAt(j);
                        }
                    }
                }

                answerResult[i] = true;
                //answerKeywordList[i].gameObject.SetActive(true); // 이거는 키워드가 ui에 도착하고 하도록 하자.
                // answerKeywordList[i] 의 World위치를 얻어서 Explosion의 두번째 인자로 넘겨주자.
                Vector3 tarPos = Camera.main.ScreenToWorldPoint(answerKeywordList[i].rectTransform.position);
                tarPos.z = 0;
                CorrectEffect();
                keyword.ExplosionCorrect(answerKeywordList[i]);

                int addVal = AddQuizTimer(3);
                msg.warningMsg.text = "+" + addVal + "초";
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);

                // 키워드 보상
                int unitValue = 15;
                earnTalent += unitValue;
                gameManager.GetQuizTalent(unitValue, gameManager.lobbyTalentImg.transform, gameManager.talentText, earnTalent, keyword.transform);
                return true;
            }
        }

        // 위에서 정답으로 리턴되지 않으면 오답 ( 벌칙으로 3초 감소 )
        int addVal2 = AddQuizTimer(-5);
        msg.warningMsg.text = addVal2 + "초";
        msg.warningMsg.color = new Color(0.8773585f, 0.5504183f, 0.6513259f);

        InCorrectEffect();
        keyword.ExplosionInCorrect();
        return false;
    }
    int AddQuizTimer(int addVal)
    {
        puzzleTimer += addVal;
        int returnVal = addVal;
        if (puzzleTimer > 180)
        {
            puzzleTimer = 180f;
            returnVal = addVal - (int)(puzzleTimer - 180f);
        }

        return returnVal;
    }
    void CorrectEffect()
    {
        // 시각적 효과
        // 소리 효과
    }
    void InCorrectEffect()
    {
        // 시각적 효과
        // 소리 효과
    }
    void GenerateBalloon()
    {
        if (puzzleTimer <= 0f)
            return;

        if (balloonCoolTimer > 0f)
        { 
            balloonCoolTimer -= Time.deltaTime;
            return;
        }
        
        float minT = 1f;
        float maxT = 2.5f;
        float offsetT = ((puzzleOriginTimer - puzzleTimer) / 20) / 5;

        float maxVal = maxT - (offsetT * 2.5f);
        float minVal = minT - offsetT;

        if (minVal < 0.1f)
            minVal = 0.1f;
        if (maxVal < 0.3f)
            maxVal = 0.3f;

        //Debug.LogWarning(maxVal + " - " + minVal);

        balloonCoolTimer = Random.Range(minVal, maxVal);
        // 정답 풍선 확률 측정
        KeywordBalloon keywordBalloon;
        int randVal = Random.Range(0, 100);
        // 글자 수에 따라 (글자수가 많을수록 확률업)
        //int keyNumRandVal = currentAnswerStr.Length * 10;
        //if (keyNumRandVal > 30)
        //    keyNumRandVal = 30;
        //// 시간에 따라 (시간이 촉박할 수록 확률업)
        //int timerRandVal = ((int)(puzzleTimer - puzzleOriginTimer) * -1) / 10;
        //// 퀴즈 인덱스에 따라 (퀴즈 인덱스가 작을 수록 확률업)
        //int indexRandVal = 50 - (curQuizIndex * 10);
        //if (indexRandVal < 0)
        //    indexRandVal = 0;

        //answerValuePer = indexRandVal + timerRandVal + keyNumRandVal;
      
        answerValuePer = 20;
        if(currentAnswerStr.Length > 2)
        {
            answerValuePer += (currentAnswerStr.Length - 2) * 5;
        }
        if (answerValuePer > 40)
            answerValuePer = 40;
        //Debug.LogWarning(answerValuePer);

        if (randVal < answerValuePer)
        {
            keywordBalloon = GenerateAnswerKeywordBalloon();
            //Debug.LogWarning("정답키워드!");
        }
        else
        {
            keywordBalloon = GenerateRandomKeywordBalloon();
            //Debug.LogWarning("랜덤키워드!");
        }

        float size = Camera.main.orthographicSize;
        float offset = 0.8f;
        float minX = -size / 2 + offset;
        float maxX =  size / 2 - offset;

        float randX = Random.Range(minX, maxX);

        // 시간이 지남에 따라 풍선 속도가 빨라짐
        float addSpeed = ((puzzleOriginTimer - puzzleTimer) / 20) * 0.15f;
        addSpeed = Random.Range(addSpeed / 2, addSpeed * 1.5f) + 0.5f;
        keywordBalloon.speed += addSpeed;
        if (keywordBalloon.speed <= 0)
            keywordBalloon.speed = 0.5f;
        keywordBalloon.gameObject.transform.position = new Vector3(randX, -size - 1, 0);
    }
    KeywordBalloon GenerateRandomKeywordBalloon()
    {
        //Debug.LogWarning("랜덤 키워드 풍선 생산!");
        // 랜덤 쿨타임 마다 랜덤 풍선 생산
        int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
        KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();
        char keyword = GetKeyword();
        keywordBalloon.keyword = keyword;
        return keywordBalloon;
    }
    KeywordBalloon GenerateAnswerKeywordBalloon()
    {
        for (int i = 0; i < answerBalloon.Count; i++)
        {
            if (answerBalloon[i] == null)
                answerBalloon.RemoveAt(i);
        }

        // 현재 답에 대한 키워드 풍선 생산
        if (answerBalloon.Count < 1)
        {
            // 만약 현재 존재하는 정답 풍선이 없다면...
            // 랜덤으로 정답 키워드 중 생산
            //int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
            //KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();

            // 이게 오류였던 이유... currentAnswerStr.Length 를 사용했어야 했는데 nonSenseQuizList.Count를 써버렸다잉...
            //while (true)
            //{
            //    int randAnswerKeyword = Random.Range(0, currentAnswerStr.Length);
            //    char keyword = currentAnswerStr[randAnswerKeyword];
            //    keywordBalloon.keyword = keyword;
            //    if(!answerResult[randAnswerKeyword])
            //    {
            //        break;
            //    }
            //}

            int randIdx = Random.Range(0, currentAnswerStr.Length);
            for(int i =0; i < currentAnswerStr.Length; i++)
            {
                int randAnswerKeyword = i + randIdx;
                if (randAnswerKeyword >= currentAnswerStr.Length)
                {
                    randAnswerKeyword -= currentAnswerStr.Length;
                }

                if (!answerResult[randAnswerKeyword])
                {
                    int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
                    KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();

                    char keyword = currentAnswerStr[randAnswerKeyword];
                    keywordBalloon.keyword = keyword;
                    answerBalloon.Add(keywordBalloon.gameObject);
                    return keywordBalloon;
                }

                // 정답 맞추고 다음 퀴즈로 넘어가는 순간에 허점이 있음
                if (i == currentAnswerStr.Length - 1)
                {
                    Debug.LogWarning("헐 못찾음...");
                    //char keyword = currentAnswerStr[randAnswerKeyword];
                    //keywordBalloon.keyword = keyword;
                }
            }

            //answerBalloon.Add(keywordBalloon.gameObject);
            //Debug.LogWarning("없어서 정답 키워드 새로 생산!");
            return GenerateRandomKeywordBalloon();
        }
        else
        {
            // 기존에 생산한 이력이 있다면
            for(int i =0; i < currentAnswerStr.Length; i++)
            {
                char keyword = currentAnswerStr[i];

                // 현재 해당 키워드가 정답처리 되었는지 확인
                if(answerResult[i])
                {
                    // 이미 정답 처리된 키워드라면...
                    //Debug.LogWarning("이미 정답 처리된 키워드!");
                    continue;
                }
                else
                {
                    bool isExist = false;
                    // 이미 생산되어 있는 풍선인지 검사
                    for(int j =0; j < answerBalloon.Count; j++)
                    {
                        if(answerBalloon[j] == null)
                        {
                            continue;
                        }

                        string keywordStr = answerBalloon[j].GetComponentInChildren<TextMeshProUGUI>().text;
                        if(keywordStr == keyword.ToString())
                        {
                            // 이미 생산되어 있는 풍선이라면...
                            //Debug.LogWarning("이미 존재하는 정답 키워드!");
                            isExist = true;
                            break;
                        }
                    }

                    if(isExist == false)
                    { 
                        int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
                        KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();
                        keywordBalloon.keyword = keyword;
                        //Debug.LogWarning("현재 없는 정답키워드 새로 생산!");
                        answerBalloon.Add(keywordBalloon.gameObject);
                        return keywordBalloon;
                    }
                }
            }
        }

        // 생산할 정답 키워드가 없다면 랜덤 키워드 생산
        //Debug.LogWarning("랜덤 키워드 풍선 생산!");
        return GenerateRandomKeywordBalloon();
    }
    // 풍선을 터뜨리면 정답 체크
    // 정답이면 기록하고 해당 키워드는 더 이상 생산x
    // 아직 답안으로 체크되지 않은 현재 키워드가 존재 하지 않으면 생산
    char GetKeyword()
    {
        string pool = GlobalValue.g_Language == Language.English ? allKeywordKor : allKeywordEng;
        int randKeyword = Random.Range(0, pool.Length);
        if (string.IsNullOrWhiteSpace(pool[randKeyword].ToString()))
            return GetKeyword();
        return pool[randKeyword];
    }
    void DisplayQuiz()
    {
        if (!nextQuiz)
            return;

        bool isEngQuiz = GlobalValue.g_Language != Language.English;
        WordQuiz quiz = wordQuizList[curQuizIndex];
        currentAnswerStr = isEngQuiz ? quiz.answerEng : quiz.answerKor;

        if (originLangQuizText != null)
            originLangQuizText.text = GetOriginLangText(quiz);
        if (quizSentenceText != null)
            quizSentenceText.text = isEngQuiz ? quiz.quizSentenceEng : quiz.quizSentenceKor;

        answerKeywordList.Clear();
        int childCount = answerPanelTr.childCount;
        for (int i = 0; i < childCount; i++)
            Destroy(answerPanelTr.GetChild(i).gameObject);

        for (int i = 0; i < currentAnswerStr.Length; i++)
        {
            GameObject answerKeyword = Instantiate(answerKeywordPrefab, answerPanelTr);
            TextMeshProUGUI keywordText = answerKeyword.GetComponentInChildren<TextMeshProUGUI>();
            keywordText.text = currentAnswerStr[i].ToString();
            keywordText.gameObject.SetActive(false);
            answerKeywordList.Add(keywordText);

            int len = currentAnswerStr.Length;
            if (len >= 9)
            {
                answerKeyword.GetComponent<RectTransform>().sizeDelta = new Vector2(70f, 70f);
                keywordText.fontSize = 58;
            }
            else if (len > 6)
            {
                answerKeyword.GetComponent<RectTransform>().sizeDelta = new Vector2(85f, 85f);
                keywordText.fontSize = 75;
            }
        }
        answerResult = new bool[answerKeywordList.Count];
        nextQuiz = false;
    }

    string GetOriginLangText(WordQuiz quiz)
    {
        switch (GlobalValue.g_Language)
        {
            case Language.English:            return quiz.translationEng;
            case Language.Japanese:           return quiz.translationJpn;
            case Language.ChineseTraditional: return quiz.translationZhTw;
            default:                          return quiz.translationKor;
        }
    }
    void PuzzleInit()
    {
        if (puzzleQuizPanel != null) puzzleQuizPanel.SetActive(false);
        if (guidePanel != null) guidePanel.SetActive(true);
        if (timerText != null) timerText.gameObject.SetActive(true);
        timer = 4;
        quizState = QuizState.Ready;
        correctCount = 0;
        earnScore = 0;
        earnHeart = 0;
        earnTalent = 0;
        earnExp = 0;
        curQuizIndex = -1;
        nextQuiz = false;
        answerBalloon.Clear();
        puzzleTimer = puzzleOriginTimer;
    }
    void PuzzleStartTimer()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timerText != null && timerText.text != ((int)timer).ToString())
            {
                SoundManager.instance.PlaySFXSound(SFX.timerChallenge);
                timerText.text = ((int)timer).ToString();
            }
        }
        else
        {
            // 아직 시작하지 않은 상태라면...
            if(quizState == QuizState.Ready)
            {
                // 재진입 방지: 예외가 나더라도 이 블록이 매 프레임 반복되지 않도록 먼저 상태 변경
                quizState = QuizState.Playing;

                if (timerText == null)
                    Debug.LogError("[PuzzleBalloonManager] timerText is null! Inspector 연결 확인 필요.");

                SoundManager.instance.PlaySFXSound(SFX.challengeStart);
                if (timerText != null) timerText.gameObject.SetActive(false);
                if (guidePanel != null) guidePanel.SetActive(false);
                if (puzzleQuizPanel != null) puzzleQuizPanel.SetActive(true);
                // 퀴즈 시작하기
                StartQuiz();

                int childCount = nodeListTr.childCount;

                for (int i = 0; i < childCount; i++)
                {
                    AnswerNode answerNode = nodeListTr.GetChild(i).GetComponent<AnswerNode>();

                    if (GlobalValue.userData.isNonsense == false)
                    {
                        StartCoroutine(answerNode.IPlayChildAnimOn());
                    }
                    else
                    {
                        answerNode.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
    void StartQuiz() // 3초 타이머 끝나면 퀴즈 시작하기
    {
        ShuffleQuiz();
        quizState  = QuizState.Playing;
        earnHeart  = 0;
        earnTalent = 0;
        earnScore  = 0;
        earnExp    = 0;

        NextQuiz();
        // 플레이어 앉기
        StartCoroutine(FindObjectOfType<PlayerController>().AvatarMode(false));
    }
    void NextQuiz()
    {
        nextQuiz = true;

        if (curQuizIndex < wordQuizList.Count - 1)
            curQuizIndex++;
        else
            curQuizIndex = 0;
    }
    void PuzzleTimer()
    {
        if(quizState == QuizState.Playing)
        {
            puzzleTimer -= Time.deltaTime;
            puzzleTimerText.text = ((int)puzzleTimer).ToString();

            if(puzzleTimer <= 0f)
            {
                TimeOver();
            }
        }
    } // 퀴즈를 풀 수 있는 시간 타이머(만료되면 종료)
    void TimeOver() // 퀴즈를 푸는 시간이 오버되면 호출
    {
        AllExplosion();
        EndGame(); // 퀴즈 끝내기
    }
    void ShuffleQuiz() // 퀴즈 셔플 -> 3초 타이머 끝나고 StartQuiz()에서 호출
    {
        for(int i =0; i < wordQuizList.Count; i++)
        {
            int rand = Random.Range(0, wordQuizList.Count);
            WordQuiz temp       = wordQuizList[rand];
            wordQuizList[rand]  = wordQuizList[i];
            wordQuizList[i]     = temp;
        }
    }
    void AllExplosion()
    {
        GameObject[] kbs = GameObject.FindGameObjectsWithTag("KeywordBalloon");
        for(int i =0; i < kbs.Length; i++)
        {
            kbs[i].GetComponent<KeywordBalloon>().ExplosionDelay();
        }

        GameObject[] keywordBubble = GameObject.FindGameObjectsWithTag("KeywordBubble");
        for (int i = 0; i < keywordBubble.Length; i++)
        {
            Destroy(keywordBubble[i]);
        }
    }
    void EndGame() // 게임 끝내기
    {
        // 정산
        AllExplosion();
        quizState = QuizState.End;
        puzzleTimer = 0;
        // 맞은 퀴즈 수에 비례해서 버프 주기
        if(GlobalValue.userData.isNonsense == false)
        {
            float effect = correctCount * 0.1f;
            int chance = 3;
            // 맞은 퀴즈 수 * 10% 만큼 퀴즈 3회동안 증가
            if(effect > 0)
                gameManager.AddBuff(Buff.Talent, chance, effect);
        }

        StartCoroutine(IRequestUpdateMissionResult());
    }
    void ShowResultPopup()
    {
        gameManager.NewAlarmConfirm();

        UIPopup resultPopup = UIPopup.GetPopup("Result");

        if (resultPopup == null)
            return;
        
        resultPopup.Show();

        ResultPopup result = resultPopup.GetComponent<ResultPopup>();
        result.totalQuiz   = correctCount;
        result.correctQuiz = correctCount;
        result.talent = earnTalent;
        result.heart  = earnHeart;
        result.exp    = earnExp;
        result.score  = earnScore;
    }

    void SetEnglishWordQuizList()
    {
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "In the beginning God created the ______ and the earth.",
            quizSentenceKor = "하나님이 천지 창조하실 때, 하나님은 ______을 창조하셨습니다.",
            answerEng = "world",
            answerKor = "세상",
            translationKor = "태초에 하나님이 천지를 창조하시니라",
            translationEng = "In the beginning God created the heavens and the earth.",
            translationJpn = "はじめに神は天と地を創造された。",
            translationZhTw = "起初，神創造天地。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "God said, Let there be ______; and there was light.",
            quizSentenceKor = "하나님이 이르시되 ______이 있으라 하시니 빛이 있었고",
            answerEng = "light",
            answerKor = "빛",
            translationKor = "하나님이 이르시되 빛이 있으라 하시니 빛이 있었고",
            translationEng = "God said, Let there be light; and there was light.",
            translationJpn = "神は言われた、「光あれ」。すると光があった。",
            translationZhTw = "神說：「要有光」，就有了光。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Noah built an ______ to save his family and the animals.",
            quizSentenceKor = "노아는 가족과 동물들을 구하기 위해 ______을 지었습니다.",
            answerEng = "ark",
            answerKor = "방주",
            translationKor = "노아는 방주를 지어 가족과 동물들을 구하였다",
            translationEng = "Noah built an ark to save his family and the animals.",
            translationJpn = "ノアは家族と動物たちを救うために箱舟を造った。",
            translationZhTw = "挪亞建造方舟，拯救他的家人和動物。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "By ______ we are saved, not by our own works.",
            quizSentenceKor = "우리는 행위가 아니라 ______으로 구원을 받습니다.",
            answerEng = "faith",
            answerKor = "믿음",
            translationKor = "너희는 그 은혜에 의하여 믿음으로 말미암아 구원을 받았으니",
            translationEng = "For by grace you have been saved through faith.",
            translationJpn = "あなたがたは、信仰によって救われたのです。",
            translationZhTw = "你們得救是本乎恩，也因著信。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "For by ______ you have been saved through faith.",
            quizSentenceKor = "너희는 ______에 의하여 믿음으로 말미암아 구원을 받았으니",
            answerEng = "grace",
            answerKor = "은혜",
            translationKor = "너희는 그 은혜에 의하여 믿음으로 말미암아 구원을 받았으니",
            translationEng = "For by grace you have been saved through faith.",
            translationJpn = "あなたがたは、恵みにより信仰によって救われた。",
            translationZhTw = "你們得救是本乎恩，也因著信。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The ______ of God, which surpasses all understanding, will guard your hearts.",
            quizSentenceKor = "모든 지각에 뛰어난 하나님의 ______이 너희 마음을 지키시리라",
            answerEng = "peace",
            answerKor = "평화",
            translationKor = "모든 지각에 뛰어난 하나님의 평강이 너희 마음을 지키시리라",
            translationEng = "The peace of God, which surpasses all understanding, will guard your hearts.",
            translationJpn = "すべての知恵を超えた神の平和があなたの心を守る。",
            translationZhTw = "神那超越人所能明白的平安，必在基督耶穌裡保守你們的心。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "God is ______; and whoever abides in love abides in God.",
            quizSentenceKor = "하나님은 ______이시라 ______안에 거하는 자는 하나님 안에 거하고",
            answerEng = "love",
            answerKor = "사랑",
            translationKor = "하나님은 사랑이시라 사랑 안에 거하는 자는 하나님 안에 거하고",
            translationEng = "God is love, and whoever abides in love abides in God.",
            translationJpn = "神は愛です。愛のうちにいる者は神のうちにおり。",
            translationZhTw = "神就是愛。住在愛裡面的，就是住在神裡面，神也住在他裡面。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "We have this ______ as an anchor for the soul, firm and secure.",
            quizSentenceKor = "우리에게는 영혼의 닻 같아서 튼튼하고 견고한 ______이 있으니",
            answerEng = "hope",
            answerKor = "소망",
            translationKor = "우리에게 소망이 있으니 이것이 영혼의 닻 같아서 튼튼하고 견고하여",
            translationEng = "We have this hope as an anchor for the soul, firm and secure.",
            translationJpn = "私たちには魂の錨のように、確かで堅固な望みがある。",
            translationZhTw = "這盼望是我們靈魂的錨，既堅固又牢靠。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Do not be anxious about anything, but in everything by ______ make your requests known.",
            quizSentenceKor = "아무것도 염려하지 말고 ______과 간구로 너희 구할 것을 하나님께 아뢰라",
            answerEng = "prayer",
            answerKor = "기도",
            translationKor = "아무것도 염려하지 말고 오직 모든 일에 기도와 간구로 너희 구할 것을 하나님께 아뢰라",
            translationEng = "Do not be anxious about anything, but in everything by prayer make your requests known to God.",
            translationJpn = "何事も思い煩わず、ただ、祈りと願いをもって神に申し上げなさい。",
            translationZhTw = "應當一無掛慮，只要凡事藉著禱告、祈求，將你們所要的告訴神。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "In my Father's house are many rooms; I go to prepare a place in ______.",
            quizSentenceKor = "내 아버지 집에 거할 곳이 많도다 내가 ______에 너희를 위한 곳을 예비하러 가노니",
            answerEng = "heaven",
            answerKor = "천국",
            translationKor = "내 아버지 집에 거할 곳이 많도다 내가 너희를 위하여 거처를 예비하러 가노니",
            translationEng = "In my Father's house are many rooms; I go to prepare a place for you in heaven.",
            translationJpn = "わたしの父の家には住む所がたくさんある。あなたがたのために場所を用意しに行く。",
            translationZhTw = "在我父的家裡，有許多住處……我去是為你們預備地方。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The ______ of the Lord encamps around those who fear him.",
            quizSentenceKor = "주의 ______이 주를 경외하는 자를 둘러 진 치고 그들을 건지시는도다",
            answerEng = "angel",
            answerKor = "천사",
            translationKor = "여호와의 천사가 주를 경외하는 자를 둘러 진 치고 그들을 건지시는도다",
            translationEng = "The angel of the Lord encamps around those who fear him, and delivers them.",
            translationJpn = "主の使いは主を恐れる者の周りに陣を張り、彼らを救い出される。",
            translationZhTw = "耶和華的使者在敬畏他的人四圍安營，搭救他們。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "We preach Christ crucified, the power of God and the wisdom of God through the ______.",
            quizSentenceKor = "우리는 ______에 못 박힌 그리스도를 전하니 이는 하나님의 능력이요 하나님의 지혜니라",
            answerEng = "cross",
            answerKor = "십자가",
            translationKor = "우리는 십자가에 못 박힌 그리스도를 전하니 이는 하나님의 능력이요",
            translationEng = "We preach Christ crucified, the power of God and the wisdom of God.",
            translationJpn = "私たちは十字架につけられたキリストを宣べ伝えます。",
            translationZhTw = "我們卻是傳釘十字架的基督，這是神的能力，神的智慧。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "This ______ of the kingdom will be proclaimed throughout the whole world.",
            quizSentenceKor = "이 천국 ______이 모든 민족에게 증언되기 위하여 온 세상에 전파되리니",
            answerEng = "gospel",
            answerKor = "복음",
            translationKor = "이 천국 복음이 모든 민족에게 증언되기 위하여 온 세상에 전파되리니",
            translationEng = "This gospel of the kingdom will be proclaimed throughout the whole world.",
            translationJpn = "御国のこの福音は、全世界に宣べ伝えられる。",
            translationZhTw = "這天國的福音要傳遍天下，對萬民作見證。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus drove out all who were selling and buying in the ______.",
            quizSentenceKor = "예수께서 ______에서 매매하는 모든 자를 내쫓으시며",
            answerEng = "temple",
            answerKor = "성전",
            translationKor = "예수께서 성전 안에서 매매하는 모든 자들을 내쫓으시며",
            translationEng = "Jesus drove out all who were selling and buying in the temple.",
            translationJpn = "イエスは神殿の中で売り買いしていた者たちを皆追い出された。",
            translationZhTw = "耶穌進了神的殿，趕出殿裡一切做買賣的人。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Lord said: I knew you before I formed you; I appointed you as a ______.",
            quizSentenceKor = "여호와의 말씀이니라 내가 너를 복중에 짓기 전에 너를 알았고 너를 ______으로 세웠노라",
            answerEng = "prophet",
            answerKor = "선지자",
            translationKor = "내가 너를 복중에 짓기 전에 너를 알았고 네가 배에서 나오기 전에 너를 성별하였고 너를 여러 나라의 선지자로 세웠노라",
            translationEng = "Before I formed you in the womb I knew you, I appointed you as a prophet to the nations.",
            translationJpn = "わたしはあなたを母の胎内に造る前からあなたを知り、あなたを国々への預言者として定めた。",
            translationZhTw = "我未將你造在腹中，我已曉得你；你未出母胎，我已分別你為聖，我已派你作列國的先知。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "John the Baptist preached a ______ of repentance for the forgiveness of sins.",
            quizSentenceKor = "요한은 죄 사함을 받게 하는 회개의 ______을 전파하니",
            answerEng = "baptism",
            answerKor = "세례",
            translationKor = "요한이 죄 사함을 받게 하는 회개의 세례를 전파하니",
            translationEng = "John the Baptist preached a baptism of repentance for the forgiveness of sins.",
            translationJpn = "バプテスマのヨハネは罪の赦しのための悔い改めのバプテスマを宣べ伝えた。",
            translationZhTw = "約翰來了，在曠野施洗，傳悔改的洗禮，使罪得赦。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Behold the ______ of God, who takes away the sin of the world!",
            quizSentenceKor = "보라 세상 죄를 지고 가는 하나님의 ______이로다",
            answerEng = "lamb",
            answerKor = "어린양",
            translationKor = "보라 세상 죄를 지고 가는 하나님의 어린 양이로다",
            translationEng = "Behold the Lamb of God, who takes away the sin of the world!",
            translationJpn = "見よ、世の罪を取り除く神の小羊。",
            translationZhTw = "看哪，神的羔羊，除去世人罪孽的！"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "God made a ______ with Abraham: all nations will be blessed through you.",
            quizSentenceKor = "하나님이 아브라함과 ______을 맺으사 모든 민족이 너로 말미암아 복을 받으리라 하셨으니",
            answerEng = "covenant",
            answerKor = "언약",
            translationKor = "하나님이 아브라함과 언약을 맺어 이르시되 네 자손으로 말미암아 천하 만민이 복을 받으리라",
            translationEng = "God made a covenant with Abraham, saying, In your offspring shall all the nations be blessed.",
            translationJpn = "神はアブラハムと契約を結ばれ、あなたの子孫によってすべての民族が祝福される、と言われた。",
            translationZhTw = "神曾與亞伯拉罕立約，說：你的後裔必叫地上萬族都得福。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus performed this ______ at Cana and revealed his glory.",
            quizSentenceKor = "예수께서 이 ______을 행하여 그의 영광을 나타내시매",
            answerEng = "miracle",
            answerKor = "기적",
            translationKor = "예수께서 이 첫 표적을 갈릴리 가나에서 행하여 그의 영광을 나타내시매",
            translationEng = "Jesus performed this miracle at Cana in Galilee and revealed his glory.",
            translationJpn = "イエスはこの最初のしるしをガリラヤのカナで行われ、ご自分の栄光を現された。",
            translationZhTw = "這是耶穌所行的第一件神蹟，是在加利利的迦拿行的，顯出他的榮耀來。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The fear of the Lord is the beginning of ______; fools despise it.",
            quizSentenceKor = "여호와를 경외하는 것이 ______의 근본이거늘 미련한 자는 이를 멸시하느니라",
            answerEng = "wisdom",
            answerKor = "지혜",
            translationKor = "여호와를 경외하는 것이 지식의 근본이거늘 미련한 자는 지혜와 훈계를 멸시하느니라",
            translationEng = "The fear of the Lord is the beginning of wisdom; fools despise wisdom and instruction.",
            translationJpn = "主を恐れることは知恵の初め。愚かな者は知恵と訓戒を侮る。",
            translationZhTw = "敬畏耶和華是智慧的開端；愚妄人藐視智慧和訓誨。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus said, I am the ______ of life; whoever comes to me shall not hunger.",
            quizSentenceKor = "예수께서 이르시되 나는 생명의 ______이니 내게 오는 자는 결코 주리지 아니할 것이요",
            answerEng = "bread",
            answerKor = "떡",
            translationKor = "예수께서 이르시되 나는 생명의 떡이니 내게 오는 자는 결코 주리지 아니할 것이요",
            translationEng = "I am the bread of life; whoever comes to me shall not hunger.",
            translationJpn = "わたしはいのちのパンです。わたしに来る者は決して飢えることがなく。",
            translationZhTw = "耶穌說：我就是生命的糧；到我這裡來的，必定不餓。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Whoever drinks of the ______ that I give him will never be thirsty again.",
            quizSentenceKor = "내가 주는 ______을 마시는 자는 영원히 목마르지 아니하리니",
            answerEng = "water",
            answerKor = "물",
            translationKor = "내가 주는 물을 마시는 자는 영원히 목마르지 아니하리니",
            translationEng = "Whoever drinks of the water that I give him will never be thirsty again.",
            translationJpn = "わたしが与える水を飲む者は、いつまでも渇くことがない。",
            translationZhTw = "凡喝我所賜之水的，必永遠不渴。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Our God is a consuming ______; he is holy and just.",
            quizSentenceKor = "우리 하나님은 소멸하는 ______이심이라",
            answerEng = "fire",
            answerKor = "불",
            translationKor = "우리 하나님은 소멸하는 불이심이라",
            translationEng = "For our God is a consuming fire.",
            translationJpn = "私たちの神は焼き尽くす火です。",
            translationZhTw = "因為我們的神乃是烈火。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The ______ that the builders rejected has become the cornerstone.",
            quizSentenceKor = "건축자들이 버린 ______이 모퉁이의 머릿돌이 되었나니",
            answerEng = "stone",
            answerKor = "돌",
            translationKor = "건축자들이 버린 돌이 모퉁이의 머릿돌이 되었나니",
            translationEng = "The stone that the builders rejected has become the cornerstone.",
            translationJpn = "家を建てる者たちの捨てた石、それが礎の石となった。",
            translationZhTw = "匠人所棄的石頭，已作了房角的頭塊石頭。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The word of God is sharper than any two-edged ______, piercing to the soul and spirit.",
            quizSentenceKor = "하나님의 말씀은 어떤 두 날 가진 ______보다도 예리하여 혼과 영을 찌르고",
            answerEng = "sword",
            answerKor = "검",
            translationKor = "하나님의 말씀은 살아 있고 활력이 있어 어떤 두 날 가진 검보다도 예리하여",
            translationEng = "The word of God is living and active, sharper than any two-edged sword.",
            translationJpn = "神の言葉は生きていて、力があり、両刃の剣よりも鋭い。",
            translationZhTw = "神的道是活潑的，是有功效的，比一切兩刃的劍更快。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Who is this ______ of glory? The Lord of hosts, he is the King of glory!",
            quizSentenceKor = "영광의 ______이 누구시냐 만군의 여호와께서 곧 영광의 왕이시로다",
            answerEng = "king",
            answerKor = "왕",
            translationKor = "영광의 왕이 누구시냐 만군의 여호와께서 곧 영광의 왕이시로다",
            translationEng = "Who is this King of glory? The Lord of hosts, he is the King of glory!",
            translationJpn = "栄光の王とはだれか。万軍の主、これが栄光の王。",
            translationZhTw = "榮耀的王是誰呢？萬軍之耶和華，他是榮耀的王。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Well done, good and faithful ______! You have been faithful over a little.",
            quizSentenceKor = "잘하였도다 착하고 충성된 ______아 네가 적은 일에 충성하였으매",
            answerEng = "servant",
            answerKor = "종",
            translationKor = "잘하였도다 착하고 충성된 종아 네가 적은 일에 충성하였으매 내가 많은 것을 네게 맡기리니",
            translationEng = "Well done, good and faithful servant! You have been faithful over a little; I will set you over much.",
            translationJpn = "よくやった、良い忠実なしもべ。あなたはわずかなものに忠実だったから。",
            translationZhTw = "好，你這又良善又忠心的僕人，你在不多的事上有忠心。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The good shepherd lays down his life for the ______.",
            quizSentenceKor = "선한 목자는 ______을 위하여 목숨을 버리거니와",
            answerEng = "sheep",
            answerKor = "양",
            translationKor = "나는 선한 목자라 선한 목자는 양을 위하여 목숨을 버리거니와",
            translationEng = "I am the good shepherd. The good shepherd lays down his life for the sheep.",
            translationJpn = "わたしは良い羊飼いです。良い羊飼いは羊のために命を捨てます。",
            translationZhTw = "我是好牧人；好牧人為羊捨命。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Lord is my ______; I shall not want.",
            quizSentenceKor = "여호와는 나의 ______이시니 내게 부족함이 없으리로다",
            answerEng = "shepherd",
            answerKor = "목자",
            translationKor = "여호와는 나의 목자시니 내게 부족함이 없으리로다",
            translationEng = "The Lord is my shepherd; I shall not want.",
            translationJpn = "主は私の羊飼い。私は乏しいことがない。",
            translationZhTw = "耶和華是我的牧者，我必不至缺乏。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "I am the ______; you are the branches. Whoever abides in me bears much fruit.",
            quizSentenceKor = "나는 ______이요 너희는 가지라 내 안에 거하면 사람이 열매를 많이 맺나니",
            answerEng = "vine",
            answerKor = "포도나무",
            translationKor = "나는 포도나무요 너희는 가지라 그가 내 안에 내가 그 안에 거하면 사람이 열매를 많이 맺나니",
            translationEng = "I am the vine; you are the branches. Whoever abides in me bears much fruit.",
            translationJpn = "わたしはぶどうの木、あなたがたは枝です。わたしにとどまる人は多くの実を結びます。",
            translationZhTw = "我是葡萄樹，你們是枝子。常在我裡面的，我也常在他裡面，這人就多結果子。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "I am the ______. If anyone enters by me, he will be saved and will find pasture.",
            quizSentenceKor = "나는 ______이니 누구든지 나로 말미암아 들어가면 구원을 받고",
            answerEng = "door",
            answerKor = "문",
            translationKor = "나는 문이니 누구든지 나로 말미암아 들어가면 구원을 받고",
            translationEng = "I am the door. If anyone enters by me, he will be saved and will find pasture.",
            translationJpn = "わたしは門です。だれでもわたしを通って入るなら、救われます。",
            translationZhTw = "我就是門；凡從我進來的，必然得救。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus said, I am the ______, and the truth, and the life.",
            quizSentenceKor = "예수께서 이르시되 내가 곧 ______이요 진리요 생명이니",
            answerEng = "way",
            answerKor = "길",
            translationKor = "예수께서 이르시되 내가 곧 길이요 진리요 생명이니 나로 말미암지 않고는 아버지께로 올 자가 없느니라",
            translationEng = "I am the way, and the truth, and the life. No one comes to the Father except through me.",
            translationJpn = "わたしは道であり、真理であり、いのちです。",
            translationZhTw = "我就是道路、真理、生命；若不藉著我，沒有人能到父那裡去。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "You will know the ______, and the truth will set you free.",
            quizSentenceKor = "______을 알지니 ______이 너희를 자유롭게 하리라",
            answerEng = "truth",
            answerKor = "진리",
            translationKor = "진리를 알지니 진리가 너희를 자유롭게 하리라",
            translationEng = "You will know the truth, and the truth will set you free.",
            translationJpn = "真理はあなたがたを自由にします。",
            translationZhTw = "你們必曉得真理，真理必叫你們得以自由。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "In him was ______; and the life was the light of men.",
            quizSentenceKor = "그 안에 ______이 있었으니 이 생명은 사람들의 빛이라",
            answerEng = "life",
            answerKor = "생명",
            translationKor = "그 안에 생명이 있었으니 이 생명은 사람들의 빛이라",
            translationEng = "In him was life, and the life was the light of men.",
            translationJpn = "その中にいのちがあった。そのいのちは人の光であった。",
            translationZhTw = "在他裡頭有生命，這生命就是人的光。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus said, I am the ______ and the life. Whoever believes in me, though he die, yet shall he live.",
            quizSentenceKor = "예수께서 이르시되 나는 ______이요 생명이니 나를 믿는 자는 죽어도 살겠고",
            answerEng = "resurrection",
            answerKor = "부활",
            translationKor = "예수께서 이르시되 나는 부활이요 생명이니 나를 믿는 자는 죽어도 살겠고",
            translationEng = "I am the resurrection and the life. Whoever believes in me, though he die, yet shall he live.",
            translationJpn = "わたしは復活であり、いのちです。わたしを信じる者は、死んでも生きるのです。",
            translationZhTw = "我就是復活，我就是生命。信我的人，雖然死了，也必復活。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "For the wages of ______ is death, but the free gift of God is eternal life.",
            quizSentenceKor = "______의 삯은 사망이요 하나님의 은사는 그리스도 예수 안에 있는 영생이니라",
            answerEng = "sin",
            answerKor = "죄",
            translationKor = "죄의 삯은 사망이요 하나님의 은사는 그리스도 예수 우리 주 안에 있는 영생이니라",
            translationEng = "For the wages of sin is death, but the free gift of God is eternal life.",
            translationJpn = "罪の報酬は死です。しかし神の賜物は、永遠のいのちです。",
            translationZhTw = "因為罪的工價乃是死；惟有神的恩賜，在我們的主基督耶穌裡，乃是永生。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "There is ______ in no one else, for there is no other name under heaven by which we must be saved.",
            quizSentenceKor = "다른 이로써는 ______을 받을 수 없나니 천하 사람 중에 구원을 받을 만한 다른 이름을 주신 일이 없음이라",
            answerEng = "salvation",
            answerKor = "구원",
            translationKor = "다른 이로써는 구원을 받을 수 없나니 천하 사람 중에 구원을 받을 만한 다른 이름을 우리에게 주신 일이 없음이라",
            translationEng = "There is salvation in no one else, for there is no other name under heaven by which we must be saved.",
            translationJpn = "ほかのだれによっても救いはありません。私たちが救われるべき名は与えられていないのです。",
            translationZhTw = "除他以外，別無拯救；因為在天下人間，沒有賜下別的名，我們可以靠著得救。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus came not to call the righteous, but sinners to ______.",
            quizSentenceKor = "나는 의인을 부르러 온 것이 아니요 죄인을 불러 ______시키러 왔노라",
            answerEng = "repentance",
            answerKor = "회개",
            translationKor = "나는 의인을 부르러 온 것이 아니요 죄인을 불러 회개시키러 왔노라",
            translationEng = "I came not to call the righteous, but sinners to repentance.",
            translationJpn = "わたしが来たのは、正しい人を招くためではなく、罪人を招いて悔い改めさせるためです。",
            translationZhTw = "我來本不是召義人悔改，乃是召罪人悔改。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "In him we have redemption through his blood, the ______ of our trespasses.",
            quizSentenceKor = "우리는 그리스도 안에서 그의 피로 말미암아 속량 곧 죄 ______을 받았느니라",
            answerEng = "forgiveness",
            answerKor = "용서",
            translationKor = "우리는 그리스도 안에서 그의 은혜의 풍성함을 따라 그의 피로 말미암아 속량 곧 죄 사함을 받았느니라",
            translationEng = "In him we have redemption through his blood, the forgiveness of our trespasses.",
            translationJpn = "私たちはこの方にあって、その血による贖い、罪の赦しを受けています。",
            translationZhTw = "我們藉這愛子的血得蒙救贖，過犯得以赦免。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Lord bless you and keep you — this is the ______ God gives to his people.",
            quizSentenceKor = "여호와는 네게 복을 주시고 너를 지키시기를 원하노라 이것이 하나님이 주시는 ______이니라",
            answerEng = "blessing",
            answerKor = "축복",
            translationKor = "여호와는 네게 복을 주시고 너를 지키시기를 원하며",
            translationEng = "The Lord bless you and keep you; the Lord make his face shine on you and be gracious to you.",
            translationJpn = "主があなたを祝福し、あなたを守られますように。",
            translationZhTw = "願耶和華賜福給你，保護你。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Let everything that has breath ______ the Lord!",
            quizSentenceKor = "호흡이 있는 자마다 여호와를 ______할지어다",
            answerEng = "praise",
            answerKor = "찬양",
            translationKor = "호흡이 있는 자마다 여호와를 찬양할지어다 할렐루야",
            translationEng = "Let everything that has breath praise the Lord! Praise the Lord!",
            translationJpn = "息のあるものはみな、主を賛美せよ。ハレルヤ。",
            translationZhTw = "凡有氣息的都要讚美耶和華！你們要讚美耶和華！"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "God is spirit, and those who ______ him must worship in spirit and truth.",
            quizSentenceKor = "하나님은 영이시니 ______하는 자가 영과 진리로 예배할지니라",
            answerEng = "worship",
            answerKor = "예배",
            translationKor = "하나님은 영이시니 예배하는 자가 영과 진리로 예배할지니라",
            translationEng = "God is spirit, and those who worship him must worship in spirit and truth.",
            translationJpn = "神は霊ですから、神を礼拝する人は、霊と真理によって礼拝しなければなりません。",
            translationZhTw = "神是個靈，所以拜他的必須用心靈和誠實拜他。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Present your bodies as a living ______, holy and acceptable to God.",
            quizSentenceKor = "너희 몸을 하나님이 기뻐하시는 거룩한 산 ______으로 드리라 이는 너희가 드릴 영적 예배니라",
            answerEng = "sacrifice",
            answerKor = "희생",
            translationKor = "너희 몸을 하나님이 기뻐하시는 거룩한 산 제물로 드리라 이는 너희가 드릴 영적 예배니라",
            translationEng = "Present your bodies as a living sacrifice, holy and acceptable to God, which is your spiritual worship.",
            translationJpn = "自分の体を、神に喜ばれる聖なる生きたいけにえとして献げなさい。",
            translationZhTw = "將身體獻上，當作活祭，是聖潔的，是神所喜悅的；你們如此事奉乃是理所當然的。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "A new ______ I give to you, that you love one another: just as I have loved you.",
            quizSentenceKor = "새 ______을 너희에게 주노니 서로 사랑하라 내가 너희를 사랑한 것 같이 너희도 서로 사랑하라",
            answerEng = "commandment",
            answerKor = "계명",
            translationKor = "새 계명을 너희에게 주노니 서로 사랑하라 내가 너희를 사랑한 것 같이 너희도 서로 사랑하라",
            translationEng = "A new commandment I give to you, that you love one another: just as I have loved you.",
            translationJpn = "わたしはあなたがたに新しい命令を与えます。互いに愛し合いなさい。",
            translationZhTw = "我賜給你們一條新命令，乃是叫你們彼此相愛；我怎樣愛你們，你們也要怎樣相愛。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Lord is not slow to fulfill his ______, but is patient, not wishing that any should perish.",
            quizSentenceKor = "주께서 ______하신 것을 더디 이루는 것이 아니라 아무도 멸망하지 아니하고 다 회개하기를 원하사",
            answerEng = "promise",
            answerKor = "약속",
            translationKor = "주께서 어떤 이들이 더디다고 생각하는 것 같이 약속을 더디 이루는 것이 아니라",
            translationEng = "The Lord is not slow to fulfill his promise, but is patient toward you, not wishing that any should perish.",
            translationJpn = "主は約束したことを遅らせているのではありません。ひとりも滅びることなく、全員が悔い改めに至ることを望んでおられます。",
            translationZhTw = "主所應許的尚未成就，有人以為他是耽延，其實他是寬容你們，不願有一人沉淪。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Unless one is born of water and the ______, he cannot enter the kingdom of God.",
            quizSentenceKor = "사람이 물과 ______으로 나지 아니하면 하나님의 나라에 들어갈 수 없느니라",
            answerEng = "spirit",
            answerKor = "영",
            translationKor = "사람이 물과 성령으로 나지 아니하면 하나님의 나라에 들어갈 수 없느니라",
            translationEng = "Unless one is born of water and the Spirit, he cannot enter the kingdom of God.",
            translationJpn = "人は、水と御霊によって生まれなければ、神の国に入ることができません。",
            translationZhTw = "人若不是從水和聖靈生的，就不能進神的國。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "What will it profit a man if he gains the whole world and forfeits his ______?",
            quizSentenceKor = "사람이 만일 온 천하를 얻고도 제 ______을 잃으면 무엇이 유익하리요",
            answerEng = "soul",
            answerKor = "영혼",
            translationKor = "사람이 만일 온 천하를 얻고도 제 목숨을 잃으면 무엇이 유익하리요",
            translationEng = "What will it profit a man if he gains the whole world and forfeits his soul?",
            translationJpn = "人は、たとえ全世界を手に入れても、自分の命を失ったら、何の益があるでしょうか。",
            translationZhTw = "人若賺得全世界，賠上自己的生命，有什麼益處呢？"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Lord went before them in a pillar of ______ to lead them along the way.",
            quizSentenceKor = "여호와께서 낮에는 ______ 기둥으로 그들의 길을 인도하시고",
            answerEng = "cloud",
            answerKor = "구름",
            translationKor = "여호와께서 그들 앞에서 가시며 낮에는 구름 기둥으로 그들의 길을 인도하시고",
            translationEng = "The Lord went before them by day in a pillar of cloud to lead them along the way.",
            translationJpn = "主は昼は雲の柱の中に、夜は火の柱の中にあって、彼らを導かれた。",
            translationZhTw = "日間，耶和華在雲柱中領他們的路；夜間，在火柱中光照他們。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The ______ is plentiful, but the laborers are few; pray to the Lord to send laborers.",
            quizSentenceKor = "______할 것은 많되 일꾼이 적으니 그러므로 ______하는 주인에게 일꾼을 보내 달라고 청하라",
            answerEng = "harvest",
            answerKor = "추수",
            translationKor = "추수할 것은 많되 일꾼이 적으니 그러므로 추수하는 주인에게 청하여 일꾼들을 보내 주소서 하라",
            translationEng = "The harvest is plentiful, but the laborers are few; therefore pray earnestly to the Lord of the harvest.",
            translationJpn = "収穫は多いが、働き手が少ない。だから、収穫の主に、働き手を収穫に遣わしてくださるよう祈りなさい。",
            translationZhTw = "要收的莊稼多，做工的人少，所以要求莊稼的主打發工人出去收他的莊稼。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The kingdom of heaven is like a mustard ______ that a man planted in his field.",
            quizSentenceKor = "천국은 마치 사람이 자기 밭에 갖다 심은 겨자 ______한 알 같으니",
            answerEng = "seed",
            answerKor = "씨앗",
            translationKor = "천국은 마치 사람이 자기 밭에 갖다 심은 겨자씨 한 알 같으니",
            translationEng = "The kingdom of heaven is like a grain of mustard seed that a man took and sowed in his field.",
            translationJpn = "天の御国はからし種のようなものです。人がそれを畑に蒔くと。",
            translationZhTw = "天國好像一粒芥菜種，有人拿去種在田裡。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "By this my Father is glorified, that you bear much ______ and so prove to be my disciples.",
            quizSentenceKor = "너희가 ______을 많이 맺으면 내 아버지께서 영광을 받으실 것이요 너희는 내 제자가 되리라",
            answerEng = "fruit",
            answerKor = "열매",
            translationKor = "너희가 열매를 많이 맺으면 내 아버지께서 영광을 받으실 것이요 너희는 내 제자가 되리라",
            translationEng = "By this my Father is glorified, that you bear much fruit and so prove to be my disciples.",
            translationJpn = "あなたがたが多くの実を結ぶなら、それによって、わたしの父は栄光をお受けになります。",
            translationZhTw = "你們多結果子，我父就因此得榮耀，你們也就是我的門徒了。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "If you have faith like a mustard seed, you will say to this ______, Move, and it will move.",
            quizSentenceKor = "믿음이 겨자씨 한 알 만큼만 있어도 이 ______더러 여기서 저기로 옮겨지라 하면 옮겨질 것이요",
            answerEng = "mountain",
            answerKor = "산",
            translationKor = "너희에게 믿음이 겨자씨 한 알 만큼만 있어도 이 산을 명하여 여기서 저기로 옮겨지라 하면 옮겨질 것이요",
            translationEng = "If you have faith like a grain of mustard seed, you will say to this mountain, Move, and it will move.",
            translationJpn = "からし種一粒ほどの信仰があるなら、この山に「ここからあそこに移れ」と言えば、移るのです。",
            translationZhTw = "你們若有信心像一粒芥菜種，就是對這座山說，你從這裡移到那裡，它也必移去。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The angel showed me the ______ of the water of life, bright as crystal, from the throne of God.",
            quizSentenceKor = "수정 같이 맑은 생명수의 ______을 내게 보이니 하나님과 어린 양의 보좌로부터 나와서",
            answerEng = "river",
            answerKor = "강",
            translationKor = "천사가 수정 같이 맑은 생명수의 강을 내게 보이니 하나님과 및 어린 양의 보좌로부터 나와서",
            translationEng = "Then the angel showed me the river of the water of life, bright as crystal, flowing from the throne of God.",
            translationJpn = "御使いは、神と小羊の御座から流れ出る、水晶のように輝く命の水の川を私に見せた。",
            translationZhTw = "天使又指示我在城內街道當中一道生命水的河，明亮如水晶，從神和羔羊的寶座流出來。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "He awoke and rebuked the wind, and said to the ______, Peace! Be still!",
            quizSentenceKor = "예수께서 깨어 바람을 꾸짖으시며 ______더러 이르시되 잠잠하라 고요하라 하시니",
            answerEng = "sea",
            answerKor = "바다",
            translationKor = "예수께서 깨어 바람을 꾸짖으시며 바다더러 이르시되 잠잠하라 고요하라 하시니 바람이 그치고",
            translationEng = "He awoke and rebuked the wind and said to the sea, Peace! Be still! And the wind ceased.",
            translationJpn = "イエスは起き上がって風を叱りつけ、湖に「静まれ、黙れ」と言われた。",
            translationZhTw = "耶穌醒了，斥責風，向海說：住了吧！靜了吧！風就止住，大大平靜了。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "I am the bright morning ______; the one who guides you in all truth.",
            quizSentenceKor = "나는 빛나고 새벽 ______이라 하시더라",
            answerEng = "star",
            answerKor = "별",
            translationKor = "나는 다윗의 뿌리요 자손이니 곧 빛나고 새벽 별이라 하시더라",
            translationEng = "I am the root and the descendant of David, the bright morning star.",
            translationJpn = "わたしはダビデの根、また子孫、輝く明けの明星です。",
            translationZhTw = "我是大衛的根，又是他的後裔。我是明亮的晨星。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Blessed is the man who remains steadfast under trial; he will receive the ______ of life.",
            quizSentenceKor = "시험을 참는 자는 복이 있나니 시련을 견디어 낸 자가 생명의 ______을 얻을 것이기 때문이라",
            answerEng = "crown",
            answerKor = "면류관",
            translationKor = "시험을 참는 자는 복이 있나니 이는 시련을 견디어 낸 자가 주께서 자기를 사랑하는 자들에게 약속하신 생명의 면류관을 얻을 것이기 때문이라",
            translationEng = "Blessed is the man who remains steadfast under trial, for he will receive the crown of life.",
            translationJpn = "試練に耐える者は幸いです。その人は、命の冠を受けるからです。",
            translationZhTw = "忍受試探的人是有福的，因為他經過試驗以後，必得生命的冠冕。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Behold, a ______ stood in heaven, with one seated on it whose appearance was like jasper.",
            quizSentenceKor = "하늘에 ______을 베풀었고 그 ______위에 앉으신 이가 있는데",
            answerEng = "throne",
            answerKor = "보좌",
            translationKor = "이 일 후에 내가 보니 하늘에 열린 문이 있는데 내가 들으니 처음에 내게 말하던 나팔 소리 같은 그 음성이",
            translationEng = "Behold, a throne stood in heaven, with one seated on the throne.",
            translationJpn = "見よ、天に一つの御座が設けられ、その御座に座っている方がいた。",
            translationZhTw = "我看見天上有一個寶座，有一位坐在寶座上。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "All have sinned and fall short of the ______ of God, but are justified by his grace.",
            quizSentenceKor = "모든 사람이 죄를 범하였으매 하나님의 ______에 이르지 못하더니",
            answerEng = "glory",
            answerKor = "영광",
            translationKor = "모든 사람이 죄를 범하였으매 하나님의 영광에 이르지 못하더니 그리스도 예수 안에 있는 속량으로 말미암아",
            translationEng = "For all have sinned and fall short of the glory of God, and are justified by his grace.",
            translationJpn = "すべての人は罪を犯し、神の栄光を受けられなくなっています。",
            translationZhTw = "因為世人都犯了罪，虧缺了神的榮耀。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "You will receive ______ when the Holy Spirit has come upon you, and you will be my witnesses.",
            quizSentenceKor = "오직 성령이 너희에게 임하시면 너희가 ______을 받고 땅 끝까지 이르러 내 증인이 되리라",
            answerEng = "power",
            answerKor = "권능",
            translationKor = "오직 성령이 너희에게 임하시면 너희가 권능을 받고 예루살렘과 온 유대와 사마리아와 땅 끝까지 이르러 내 증인이 되리라",
            translationEng = "You will receive power when the Holy Spirit has come upon you, and you will be my witnesses.",
            translationJpn = "聖霊があなたがたの上に臨むとき、あなたがたは力を受けます。そして、わたしの証人となります。",
            translationZhTw = "但聖靈降臨在你們身上，你們就必得著能力，並要在耶路撒冷……直到地極，作我的見證。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The Father has given all ______ to the Son, that all may honor the Son as they honor the Father.",
            quizSentenceKor = "아버지께서 아무도 ______하지 아니하시고 ______을 다 아들에게 맡기셨으니",
            answerEng = "judgment",
            answerKor = "심판",
            translationKor = "아버지께서 아무도 심판하지 아니하시고 심판을 다 아들에게 맡기셨으니",
            translationEng = "The Father judges no one, but has given all judgment to the Son.",
            translationJpn = "父はだれをも裁かず、裁きはすべて子に委ねられました。",
            translationZhTw = "父不審判什麼人，乃將審判的事全交與子。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The steadfast love of the Lord never ceases; his ______ never come to an end; they are new every morning.",
            quizSentenceKor = "여호와의 인자와 ______이 무궁하시므로 우리가 진멸되지 아니함이니이다 이것들이 아침마다 새로우니",
            answerEng = "mercy",
            answerKor = "자비",
            translationKor = "여호와의 인자와 자비가 무궁하시므로 우리가 진멸되지 아니함이니이다 이것들이 아침마다 새로우니",
            translationEng = "The steadfast love of the Lord never ceases; his mercies never come to an end; they are new every morning.",
            translationJpn = "主の恵みは尽きない。主のあわれみは絶えない。それは朝ごとに新しい。",
            translationZhTw = "這是因耶和華諸般的慈愛，我們未至消滅；這是因他的憐憫不致斷絕，每早晨這都是新的。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Samuel said: ______ is better than sacrifice, and to listen than the fat of rams.",
            quizSentenceKor = "사무엘이 이르되 ______이 제사보다 낫고 듣는 것이 숫양의 기름보다 나으니",
            answerEng = "obedience",
            answerKor = "순종",
            translationKor = "사무엘이 이르되 여호와께서 번제와 다른 제사를 그의 목소리를 청종하는 것을 좋아하심 같이 좋아하시겠나이까",
            translationEng = "To obey is better than sacrifice, and to listen than the fat of rams.",
            translationJpn = "主は全焼のいけにえや、その他のいけにえと同じくらい、主の御声に聞き従うことを喜ばれるだろうか。聞き従うことはいけにえにまさり。",
            translationZhTw = "耶和華喜悅燔祭和平安祭，豈如喜悅人聽從他的話呢？聽命勝於獻祭。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "The reward for ______ and fear of the Lord is riches and honor and life.",
            quizSentenceKor = "______과 여호와를 경외함의 보응은 재물과 영광과 생명이니라",
            answerEng = "humility",
            answerKor = "겸손",
            translationKor = "겸손과 여호와를 경외함의 보응은 재물과 영광과 생명이니라",
            translationEng = "The reward for humility and fear of the Lord is riches and honor and life.",
            translationJpn = "謙遜と主への恐れの報いは、富と栄光とたましいのいのちである。",
            translationZhTw = "敬畏耶和華心存謙卑，就得富有、尊榮、生命為賞賜。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Blessed are those who hunger and thirst for ______, for they shall be satisfied.",
            quizSentenceKor = "______에 주리고 목마른 자는 복이 있나니 그들이 배부를 것임이요",
            answerEng = "righteousness",
            answerKor = "의",
            translationKor = "의에 주리고 목마른 자는 복이 있나니 그들이 배부를 것임이요",
            translationEng = "Blessed are those who hunger and thirst for righteousness, for they shall be satisfied.",
            translationJpn = "義に飢え渇く者は幸いです。その人たちは満ち足りるからです。",
            translationZhTw = "飢渴慕義的人有福了！因為他們必得飽足。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "No one can lay a ______ other than that which is laid, which is Jesus Christ.",
            quizSentenceKor = "이 닦아 둔 것 외에 능히 다른 ______을 닦아 둘 자가 없으니 이 ______은 곧 예수 그리스도라",
            answerEng = "foundation",
            answerKor = "기초",
            translationKor = "이 닦아 둔 것 외에 능히 다른 터를 닦아 둘 자가 없으니 이 터는 곧 예수 그리스도라",
            translationEng = "For no one can lay a foundation other than that which is laid, which is Jesus Christ.",
            translationJpn = "すでに据えられている土台以外に、だれも別の土台を据えることはできません。その土台とはイエス・キリストです。",
            translationZhTw = "因為那已經立好的根基就是耶穌基督，此外沒有人能立別的根基。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Love your ______, and pray for those who persecute you.",
            quizSentenceKor = "나는 너희에게 이르노니 너희 ______을 사랑하며 너희를 박해하는 자를 위하여 기도하라",
            answerEng = "enemy",
            answerKor = "원수",
            translationKor = "나는 너희에게 이르노니 너희 원수를 사랑하며 너희를 박해하는 자를 위하여 기도하라",
            translationEng = "But I say to you, Love your enemies and pray for those who persecute you.",
            translationJpn = "しかし、わたしはあなたがたに言います。自分の敵を愛し、自分を迫害する者のために祈りなさい。",
            translationZhTw = "只是我告訴你們，要愛你們的仇敵，為那逼迫你們的禱告。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus was led by the Spirit into the ______ for forty days, to be tempted by the devil.",
            quizSentenceKor = "그때에 예수께서 성령에게 이끌리어 ______으로 가사 마귀에게 시험을 받으시려 하신지라",
            answerEng = "desert",
            answerKor = "광야",
            translationKor = "그때에 예수께서 성령에게 이끌리어 마귀에게 시험을 받으러 광야로 가사",
            translationEng = "Then Jesus was led up by the Spirit into the wilderness to be tempted by the devil.",
            translationJpn = "それからイエスは悪魔の試みを受けるために、御霊に導かれて荒野に行かれた。",
            translationZhTw = "當時，耶穌被聖靈引到曠野，受魔鬼的試探。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Jesus did many other ______s that are not written in this book, so that you may believe.",
            quizSentenceKor = "예수께서 제자들 앞에서 이 책에 기록되지 아니한 다른 ______도 많이 행하셨으나",
            answerEng = "sign",
            answerKor = "표적",
            translationKor = "예수께서 제자들 앞에서 이 책에 기록되지 아니한 다른 표적도 많이 행하셨으나",
            translationEng = "Jesus did many other signs in the presence of the disciples, which are not written in this book.",
            translationJpn = "イエスはほかにも多くのしるしを弟子たちの前でされたが、この書には記されていない。",
            translationZhTw = "耶穌在門徒面前另外行了許多神蹟，沒有記在這書上的。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "And the Word became ______ and dwelt among us, and we have seen his glory.",
            quizSentenceKor = "말씀이 ______이 되어 우리 가운데 거하시매 우리가 그의 영광을 보니",
            answerEng = "flesh",
            answerKor = "육신",
            translationKor = "말씀이 육신이 되어 우리 가운데 거하시매 우리가 그의 영광을 보니",
            translationEng = "And the Word became flesh and dwelt among us, and we have seen his glory.",
            translationJpn = "言は肉となって、私たちの間に宿られた。私たちはその栄光を見た。",
            translationZhTw = "道成了肉身，住在我們中間，我們也見過他的榮光。"
        });
        wordQuizList.Add(new WordQuiz {
            quizSentenceEng = "Go therefore and make disciples of all ______s, baptizing them in the name of the Father.",
            quizSentenceKor = "너희는 가서 모든 ______으로 제자를 삼아 아버지와 아들과 성령의 이름으로 세례를 베풀고",
            answerEng = "nation",
            answerKor = "민족",
            translationKor = "너희는 가서 모든 민족을 제자로 삼아 아버지와 아들과 성령의 이름으로 세례를 베풀고",
            translationEng = "Go therefore and make disciples of all nations, baptizing them in the name of the Father and of the Son.",
            translationJpn = "それゆえ、あなたがたは行って、あらゆる国の人々を弟子としなさい。",
            translationZhTw = "所以，你們要去，使萬民作我的門徒，奉父、子、聖靈的名給他們施洗。"
        });
    }
    // void SetNonseQuizList()
    // {
    //     NonSenseQuiz node = new NonSenseQuiz();
    //     node.quizStr = "초인종이 없는 것을 두글자로?";
    //     node.answerStr = "노벨";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "여성의 이름으로 된 성경은 총 3권 입니다. " +
    //         "에스더, 룻기 그리고 ...";
    //     node.answerStr = "민숙이";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "예수님께서 제자가 해오신 볶음밥을 드시고 맛이 없어서 말씀하셨습니다. " +
    //         "\"이거...";
    //     node.answerStr = "누가볶음";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "부부가 함께 등산하면?";
    //     node.answerStr = "쁏";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "에스더, 에스라, 에스겔이 모여 결성한 걸그룹은?";
    //     node.answerStr = "트리플에스";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "반성문을 영어로 하면?";
    //     node.answerStr = "글로벌";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "죽은 아몬드를 뭐라고 할까?";
    //     node.answerStr = "다이아몬드";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "일본인이 카레를 먹고 하는 말은?";
    //     node.answerStr = "와카레마시따";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "사람이 죽지 않는 산맥은?";
    //     node.answerStr = "안데스산맥";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "예술가가 타는 버스는?";
    //     node.answerStr = "캔버스";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "자동차가 놀라면?";
    //     node.answerStr = "카놀라유";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "9명만 탈 수 있는 보트는?";
    //     node.answerStr = "구명보트";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "조선시대에 태어난 바울은 뭐라고 부르면 좋을까?";
    //     node.answerStr = "사또바울";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "소가 공 위에 올라가면?";
    //     node.answerStr = "송";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "알파벳이 이쁘면?";
    //     node.answerStr = "이예쁘지";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "오래된 닭다리는?";
    //     node.answerStr = "구닥다리";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "엄청 센 아빠를 뭐라고 할까?";
    //     node.answerStr = "부가세";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "1부터 8까지의 숫자를 네글자로?";
    //     node.answerStr = "영구없다";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "김밥이 경찰서에 간 이유는?";
    //     node.answerStr = "참기름이고소해서";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "다이하드를 한글로 하면?";
    //     node.answerStr = "사후경직";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "아이스크림이 죽으면?";
    //     node.answerStr = "다이하드";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "우주는 어디에 있을까?";
    //     node.answerStr = "숲에있으";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "공기만 마셔도 살이 찌는 것은?";
    //     node.answerStr = "풍선";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "다윗의 아버지는 몇 세일까?";
    //     node.answerStr = "이세";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "따뜻한 우유는?";
    //     node.answerStr = "온유";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "시력이 좋은 사슴은?";
    //     node.answerStr = "굿아이디어";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "고치기 힘든 집은?";
    //     node.answerStr = "고집";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "이삭이 가장 좋아하는 음식은?";
    //     node.answerStr = "토스트";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "성경에서 제일 마지막으로 일어난 사람은?";
    //     node.answerStr = "유다";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "할머니, 할아버지를 끌어당기는 자석은?";
    //     node.answerStr = "노약자석";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "소문자 c를 세글자로?";
    //     node.answerStr = "아가씨";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "아무도 모르는 파티는?";
    //     node.answerStr = "아모르파티";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "입었을 때 부드러운 옷을 영어로 하면?";
    //     node.answerStr = "소프트웨어";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "사서를 거꾸로 뒤집으면?";
    //     node.answerStr = "역사서";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "프랑스 경찰이 심문할 때 쓰는 말은?";
    //     node.answerStr = "불어";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "꽁꽁 언 오리를 두 글자로 하면?";
    //     node.answerStr = "언덕";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "오리가 안전벨트를 멜 때 부탁하는 말은?";
    //     node.answerStr = "꽉";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "일식당에서 고민하는 손님에게 가게주인이 하는 말은?";
    //     node.answerStr = "사무라이";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "커피에 설탕을 누가 넣었을까?";
    //     node.answerStr = "엔젤이너쓰";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "포브스는 누구의 딸일까?";
    //     node.answerStr = "선정";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "비 오는 날 쏘는 활은?";
    //     node.answerStr = "레인보우";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "먹을 수 있는 총은?";
    //     node.answerStr = "샤인머스켓";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "아름다운 소를 두 글자로?";
    //     node.answerStr = "미소";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "양 옆에 왕이 있으면?";
    //     node.answerStr = "우왕좌왕";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "높은 곳에서 애를 낳으면?";
    //     node.answerStr = "하이에나";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "익힌 밥을 세 글자로?";
    //     node.answerStr = "바비킴";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "먹는 동안 방구를 뀌면 안되는 음식은?";
    //     node.answerStr = "돈까스";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "10대에 전문가가 된 사람을 영어로?";
    //     node.answerStr = "프로틴";
    //     nonSenseQuizList.Add(node);

    //     node = new NonSenseQuiz();
    //     node.quizStr = "부자가 의류매장에 가서 하는 말은?";
    //     node.answerStr = "올마이티";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "소가 먹는 물은?";
    //     node.answerStr = "우물";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "강력한 풀을 영어로?";
    //     node.answerStr = "파워풀";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "매일 카레만 찾는 직업은?";
    //     node.answerStr = "카레이서";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "성경에 손이 세 개인 사람은?";
    //     node.answerStr = "삼손";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "팔을 사용해 애교를 부리면?";
    //     node.answerStr = "팔로잉";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "손수 제작한 총은?";
    //     node.answerStr = "손수건";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "3월에 수술을 많이 하는 이유는?";
    //     node.answerStr = "마취";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "옆집 주민이 매일 입는 옷은?";
    //     node.answerStr = "네이버후드";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "교회가 위기에 처하면?";
    //     node.answerStr = "응급처치";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "교회에 들어올 수 없는 벌레는?";
    //     node.answerStr = "무당벌레";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "프랑스에 사는 고양이가 내는 소리는?";
    //     node.answerStr = "나폴레옹";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "독재를 다른 말로?";
    //     node.answerStr = "나홀로지배";

    //     node = new NonSenseQuiz();
    //     node.quizStr = "오늘 이탈리아의 날씨는 어떨 것 같아? :)";
    //     node.answerStr = "습하게띠";


    //     nonSenseQuizList.Add(node);
    //     Debug.LogWarning(nonSenseQuizList.Count);
    // }

    IEnumerator IRequestUpdateMissionResult()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_Id", GlobalValue.userData.id);

        form.AddField("Input_EarnTalent", earnTalent);
        form.AddField("Input_EarnHeart", earnHeart);
        form.AddField("Input_EarnExp", earnExp);
        form.AddField("Input_EarnScore", earnScore);
        form.AddField("Input_Mission", Mission.Nonsense.ToString());

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.UpdateMissionResultUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                int level = N["data"]["level"].AsInt;
                GlobalValue.userData.level = level;
                GlobalValue.userData.exp = N["data"]["exp"].AsInt;
                GlobalValue.userData.talent = N["data"]["talent"].AsInt;
                GlobalValue.userData.heart = N["data"]["heart"].AsInt;

                GlobalValue.userData.dailyScore = N["data"]["dailyScore"].AsInt;
                GlobalValue.userData.weeklyScore = N["data"]["weeklyScore"].AsInt;
                GlobalValue.userData.totalScore = N["data"]["totalScore"].AsInt;

                GlobalValue.userData.totalScore = N["data"]["dailyGetTalent"].AsInt;
                GlobalValue.userData.totalScore = N["data"]["dailyGetHeart"].AsInt;

                GlobalValue.userData.isNonsense = true;
                ShowResultPopup();
            }
            else
            {
                StartCoroutine(IRequestUpdateMissionResult());
            }
        }
        else
        {
            Debug.LogWarning("실패2");
            StartCoroutine(IRequestUpdateMissionResult());
        }
    }

    //string allKeyword = "가나다라";
    string allKeywordEng = "abcdefghijklmnopqrstuvwxyz";
    string allKeywordKor = "가각간갈감갑값갓갔강같갚개객갠갤갭갯갱거걱건걸검" +
        "               겁것겅겉겊게겠겨견경계고곡곤곧골곪곰곱곳공" +
        "               과관광괜괴교구국군굳굴굵굶굼굽굿궁" +
        "               궤귀귓규균귤그극근글긁금급긍기긱긴길김깁깃깊까깍깎깐깔깜깝깡" +
        "               깨깩깻꺼껌껴꼬꼭꼰꼼꽁꽃" +
        "               꽤꽥꾀꾸꾹꾼꿀꿈뀨끄" +
        "               끝끼나낙낚난날남납낮낳내냄냇냉냠냥너넌" +
        "               널넓넙넝넣네녁년노녹논놀놈농높놓뇌" +
        "               누눈늑늙늪" +
        "               다단달닭담당대더덜덤덥" +
        "               덩덫덮데도독돈돌돗동두" +
        "               둥뒤뒷드득든들디따딱딴딸" +
        "               때땡떡떨또똘똥" +
        "               뚱뛰뜨띠띵라란랄래" +
        "               러럼레렌렐렘례로록론롬롯" +
        "               뢰료루룰류륜르를" +
        "               리린림립마막만많맏말맘맙맛망맞맡매머" +
        "               멋멍면멸명몇모목몫몸못몽묘" +
        "               무묵문묻물뭐뮤므미민밀밈밑" +
        "               바박밖반밤밥방밭배뱀뱌버번벌범법벗벚베벤벧벨" +
        "               벼변별볍볏보복볶본볼봄봇봉부북분불붉붓붕" +
        "               뷰브비빅빈빔빙빚빛빠빰빵빼" +
        "               뺨뻥뼈뼘뽀뽕뾰뿅뿌뿔뿡쀼쁘" +
        "               쁨삐사삭삯산살삶삼삽샀상새샘생샤서석" +
        "               선설섬섭성세셈셉셋셔소속솎손솔솜솝솟송솥" +
        "               쇄쇠쇼수숙순숟술숨숫숭숯숲숴쉬쉰쉼" +
        "               쉿슈스슥슨슬시식신실심십싱싸싹쌀쌍쌔" +
        "               써썰쏘쑈쑤쑥쓰" +
        "               쓸씨씩아악안앉알앎암압았애액앨야" +
        "               얍양어억언얼엄엉엎에여연열염엽" +
        "               영옆예옛오옥온올옴옷와왕왜외왼요" +
        "               용우욱운울웃워원월위윈윗유육윤율" +
        "               으윽은을음응의이익인일읽임입있잎자작잔잘잠잡잣장" +
        "               재쟈쟤저적전절젊점접정제져조" +
        "               졸종좌죄죠주죽준줄줘쥐" +
        "               쥬즈즐즙증지직진짊짐집징짜짝짬째쨔" +
        "               쩌쪼쭈쭤쮸쯔" +
        "               찌찢차착찬참창채챠처천철첫청체" +
        "               쳐초최추축춘춤충" +
        "               츠측층치칙칠침카칸칼캄캐" +
        "               커컵케켜코콩콰쾌쿄쿠" +
        "               퀴퀵퀸크큰킁키타탁탄탈탐" +
        "               탕태터턱테토톰통퇴" +
        "               투튀튜트튼틈틔티" +
        "               팅파팍판팔팡팥패팽퍼펑페편평" +
        "               폐포폭퐁표푸풋풍프" +
        "               피핍핑하학한할함합해햇행허헉헌헐헤헬" +
        "               혀혜호혹혼홍화환황횃회횟횡효후" +
        "               훈휘휴흉흐흙흥흩희흰" +
        "               히힌힐힘";
}