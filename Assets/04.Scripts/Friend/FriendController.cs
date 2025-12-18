using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using KoreanTyper;
using TMPro;

// 성격
public enum CharacType
{
    Careful,            // 신중함       5페이즈
    Bold,               // 대담함       5페이즈
    Irresolution,       // 우유부단     6페이즈
    Detailed,           // 꼼꼼함       5페이즈
    Fast,               // 성급한       4페이즈(30퍼센트 확률로 두 번 계산)
    Impromptu           // 즉흥적인     5페이즈
}

public enum CharacTypeKor
{
    신중한,            // 신중함       5페이즈
    대담한,            // 대담함       5페이즈
    우유부단,          // 우유부단     6페이즈
    꼼꼼한,            // 꼼꼼함       5페이즈
    성급한,            // 성급한       4페이즈(30퍼센트 확률로 두 번 계산)
    즉흥적인           // 즉흥적인     5페이즈
}

public struct QuizScript
{
    internal string[] scripts;
    internal bool isAnswer;

    public QuizScript(string[] scripts, bool isAnswer)
    {
        this.scripts = scripts;
        this.isAnswer = isAnswer;
    }
}

public abstract class FriendController : MonoBehaviour
{
    public int no;
    public GameObject dialogueBox;
    public UserFriend userFriend;
    public Friend friend;
    public CharacType characType;

    internal float thinkTimer = 0; // 생각 시간 (성격에 따라 달라질 수 있음)
    GameManager gameManager;

    internal int maxPhase;
    internal int curPhase = 1;
    internal float thinkItv = 0;

    internal int level = 0;
    internal int findAnswer = 4;
    internal bool isTalking = false;
    internal bool startThink = false;
    List<QuizScript> quizScript = new List<QuizScript>();
    
    internal TextMeshProUGUI myText;

    // 상황별 대사 모음
    // 퀴즈 시작할 때 출력할 대사 (능력치 관련해서)
    // 흥미(관심있는 분야), 꼼꼼(푼 적 있는 퀴즈에 대한 대사)
    // 성급 (두 번 발생 이벤트)

    internal string[] startScript;          // 퀴즈 시작할 때 나오는 대사

    internal string[] quizIntroScript;      // 각 퀴즈 등장할 때 나오는 대사 (자신의 특정분야에 맞을 때, 혹은 성격에 따라)

    internal string[] considerScript;       // 퀴즈 푸는 동안 추임새
                                                    // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

    internal string[] erasureFailScript;    // 소거 실패
                                                    // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)
    internal string[] erasureSuccessScript; // 소거 성공
                                                    // (이건가?, 오!?, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

    internal string[] confidenceScript;     // 확실한 정답을 외칠때
                                                    // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)
    internal string[] uncertainScript;      // 불확실한 정답을 외칠때
                                                    // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 
    internal string[] randomScript;         // 찍을 때
                                                    // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

    internal string[] correctScript;        // 맞췄을 때
                                                    // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )
    internal string[] incorrectScript;      // 틀렸을 때
                                            // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

    internal string[] perfectScript;        // 퀴즈 퍼펙트시
    internal string[] successScript;        // 퀴즈 일반 통과시
    internal string[] failScript;           // 퀴즈 실패시

    internal List<string[]> interactScriptList;      // 상호작용 대사 리스트

    internal string[] dailyScript;         // 일상 대사
    internal string[] hellowScript;         // 유저 접속시 대사
    Coroutine scriptCo;
    float offsetTime = 3.0f;
    int myAnswer = -1;

    Coroutine interactCo;
    Coroutine dailyCo;
    float dailyTimer = 0.0f;
    int minValue = 20; // 일상대화 최소 시간
    int maxValue = 60; // 일상대화 최대 시간

    bool usebuttinsky = false; // 퀴즈당 한 번 ( 확률에 의거 )
    bool userHero     = false; // 도전당 한 번
    bool useThinEar   = false; // 퀴즈당 한 번 ( 확률에 의거 )

    int[] impromptuRandAbility;
    bool isImpromptu = false; // 능력치에 해당한다면
    bool isDetail = false;
    string myAnswer_SA = "";

    public void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        InitMaxPhase();
        myText = GetComponentInChildren<TextMeshProUGUI>();
        level = userFriend.level;

        //for(int i =0; i< GlobalValue.friendList.Count; i++)
        //{
        //    if (GlobalValue.friendList[i].no == userFriend.friendId)
        //        friend = GlobalValue.friendList[i];
        //}

        int assignedCount = FriendManager.assignedList.Count;
        int rand = Random.Range(0, assignedCount);

        maxValue += (assignedCount * 10);
        minValue = (int)(maxValue * 0.25f);
        dailyTimer = Random.Range(8, minValue);

        // 3명 정도면 무조건 인사
        // 이상부터는 확률에 기댐.
        if (rand <= 3)
        {
            if(hellowScript != null)
            { 
                int randIdx = Random.Range(0, hellowScript.Length);
                float randDelay = Random.Range(0.5f, 1.0f);
                dailyCo = StartCoroutine(TypingTimerScript(hellowScript[randIdx], myText, 1.0f, randDelay));
            }
        }
    }

    // 생각을 시작하고 결단을 내리는 시간 3~27초 (24초간)

    public void Update()
    {
        if (string.IsNullOrEmpty(myText.text))
            dialogueBox.SetActive(false);
        else
            dialogueBox.SetActive(true);

        // 40초 타이머가 작동하는 동안만

        if(gameManager.quizState == QuizState.Ongoing && gameManager.prevQuizState == gameManager.quizState)
        {
            if(gameManager.quizTimer > 0)
            {
                if (gameManager.quizTimer <= (gameManager.maxTime - offsetTime - (thinkItv * (curPhase - 1))) &&
                gameManager.quizTimer > (gameManager.maxTime - offsetTime - (thinkItv * curPhase)))
                {
                    if (curPhase <= maxPhase)
                    {
                        if (findAnswer > 1)
                        {
                            SetRandomTime();
                            startThink = true;
                            curPhase++;
                        }
                    }
                }

                // 타이머가 0보다 크면 퀴즈 풀기
                ThinkTimer();
            }
        }

        OutputScript();

        // 일상 대화
        if(dailyTimer > 0 && gameManager.gameState == GameState.Ready)
        {
            dailyTimer -= Time.deltaTime;
        }
        else if(dailyTimer <= 0 && gameManager.gameState == GameState.Ready)
        {
            if (dailyScript == null)
                return;
            if (dailyScript.Length < 1)
                return;
            // 일상 대화출력시키기(그냥 랜덤으로)
            int randIdx = Random.Range(0, dailyScript.Length);
            if(isTalking == false)
                dailyCo = StartCoroutine(TypingTimerScript(dailyScript[randIdx], myText, 1.0f));

            dailyTimer = Random.Range(minValue, maxValue);
        }
    }

    // 평소엔 대사치기 & 이펙트(애니메이션), 퀴즈중엔 특수능력으로...
    int interactIdx = 0;
    public void Interacting()
    {
        //if (gameManager.gameState != GameState.Ready)
        //    return;

        //if (interactScript == null)
        //    return;

        // 상호작용 대사 && 만약 일상 대사 중이었다면 일상대사 코루틴 정지시키기.
        if (interactCo == null)
        {
            if(gameManager.gameState == GameState.Ready)
            {
                if (dailyCo != null)
                    StopCoroutine(dailyCo);

                if (interactScriptList == null)
                    return;

                if (interactScriptList.Count < 1)
                    return;

                interactCo = StartCoroutine(TypingScript(interactScriptList[interactIdx], myText, false));
                interactIdx++;
                if (interactIdx >= interactScriptList.Count)
                    interactIdx = 0;

                // 이펙트 있다면 이펙트 동작시키기

                if (HeartGenerator.isLobby == true)
                {
                    GlobalValue.HapticVibration();
                }
            }
            else
            {
                if (HeartGenerator.isLobby == true)
                {
                    GlobalValue.HapticVibration();
                }

                ActiveSpecialAbility();

                // 이펙트 있다면 이펙트 동작시키기
            }
        }
        else
            return;
    }

    // 퀴즈에 대한 액티브 특수능력
    public void ActiveSpecialAbility()
    {
        // 퀴즈 중이 아니라면...
        if (gameManager.gameState != GameState.Playing)
            return;

        // 퀴즈 타이머가 작동중이 아니라면 (5초는 필요한 최소시간)
        if (gameManager.quizTimer <= 5.0f)
            return;

        // 특수 능력이 없다면...
        if (friend.specialAbility == global::SpecialAbility.None)
            return;

        switch(friend.specialAbility)
        {
            case global::SpecialAbility.Hero:       // 영웅
                Debug.Log("능력발동!");
                // 퀴즈시에 단 한 번만
                if (userHero)
                    return;

                //if (userFriend.level != 10) // 영웅 능력은 레벨이 10에 도달했을 때만 발현가능
                //    return;

                // 모든 대화 중지하기.
                quizScript.Clear();
                if (scriptCo != null)
                {
                    StopCoroutine(scriptCo);
                    isTalking = false;
                }

                // 동작중인 생각이 있다면 계산 안함. 페이즈 낭비가 없게 하기 위해 페이즈를 하나 줄여줌.
                if (startThink)
                {
                    startThink = false;
                }

                // 생각하고 있는거 있다면 멈추기

                userHero = true;
                if(gameManager.curQuizList[gameManager.quizIndex].quizType == false)
                {
                    myAnswer = gameManager.curQuizList[gameManager.quizIndex].answer;
                    myAnswer_SA = gameManager.curQuizList[gameManager.quizIndex].objective[myAnswer - 1];
                }
                else
                {
                    int randIdx = Random.Range(0, gameManager.curQuizList[gameManager.quizIndex].saAnswers.Length);
                    myAnswer_SA = gameManager.curQuizList[gameManager.quizIndex].saAnswers[randIdx];
                }
                string[] tempStr = new string[] { "좋아! 나에게 맡겨!", "흐아아아압!!!", "정답은 바로!", myAnswer_SA + "야!" };
                StartCoroutine(TypingScript(tempStr, myText, true));
                // 더 이상 페이즈 작동하지 않게 하기.
                curPhase = maxPhase + 2;
                break;
        }
    }

    // 퀴즈에 대한 패시브 특수능력 (2~3초 정도의 주기적인 호출)
    public void PassiveSpecialAbilityQuiz_Periodic()
    {
        // 퀴즈 중이 아니라면...
        if (gameManager.gameState != GameState.Playing)
            return;

        // 퀴즈 타이머가 작동중이 아니라면 (5초는 필요한 최소시간)
        if (gameManager.quizTimer <= 5.0f)
            return;

        // 특수 능력이 없다면...
        if (friend.specialAbility == SpecialAbility.None)
            return;

        switch (friend.specialAbility)
        {
            case SpecialAbility.ThinEar:        // 팔랑귀

                if (myAnswer == -1)
                    return;
                if (useThinEar == true)
                    return;

                // 자신의 답이 결정된 후, 감시대상의 답이 결정됐다면 호출

                // 자신의 선택지가 2개인 경우에 50% 확률로 호출 (자신이 맞았을 수도 있으므로)
                // 감시 대상과 자신의 답이 같은 경우엔 행동하지 않음. (다른 경우에만)
                // 교실에 배치된 친구들중 현재 퀴즈에 대한 능력치가 가장 큰 친구의 답을 따라함.

                if (findAnswer > 2 && gameManager.curQuizList[gameManager.quizIndex].quizType == false)
                    return;

                if (findAnswer > 4 && gameManager.curQuizList[gameManager.quizIndex].quizType == true)
                    return;

                float maxValue = 0;

                FriendController monitored = null; // 주시 대상자(능력치 가장 높은 친구)

                // 1. 가장 능력치가 높은 친구가 누구인지 우선 파악하기
                for (int i =0; i < FriendManager.assignedList.Count; i++)
                {
                    FriendController node = FriendManager.assignedList[i];
                    if(node.friend.bibleAbilitiy != null)
                    { 
                        for (int j = 0; j < node.friend.bibleAbilitiy.Length; j++)
                        {
                            if (node.friend.bibleAbilitiy[j].sectionIdx == gameManager.curQuizList[gameManager.quizIndex].section)
                            {
                                float curValue = node.friend.bibleAbilitiy[j].startValue + (((node.friend.bibleAbilitiy[j].endValue - node.friend.bibleAbilitiy[j].startValue) / 9) * (node.userFriend.level - 1));
                                if (curValue > maxValue)
                                { 
                                    maxValue = curValue;
                                    monitored = node;
                                }
                            }
                        }
                    }
                }
                
                //monitored = FriendManager.assignedList[3];
                //Debug.Log(monitored.friend.name + " 따라하기!!");

                if (monitored != null)
                {
                    if(monitored.myAnswer != -1) // 대상의 답안이 결정됐다면...
                    {
                        useThinEar = true;

                        if (monitored.myAnswer != myAnswer)
                        {
                            // 감시대상과 자신의 결론이 다르다면 50%의 확률로 상대의 답안을 따라간다.
                            int rand = Random.Range(0, 2);
                            if(rand == 1)
                            {
                                myAnswer = monitored.myAnswer;
                                string[] tempStr = new string[] { "쫑긋!", monitored.friend.name +"의 정답이 맞는거 같아!", gameManager.curQuizList[gameManager.quizIndex].objective[myAnswer-1] + " !!" };
                                QuizScript quizScript = new QuizScript(tempStr, true);
                                AddQuizScriptQueue(quizScript);
                            }
                            else
                            {
                                string[] tempStr = new string[] { "쫑긋!", "흠... 내가 맞는거 같아.", gameManager.curQuizList[gameManager.quizIndex].objective[myAnswer - 1] + " !!" };
                                QuizScript quizScript = new QuizScript(tempStr, true);
                                AddQuizScriptQueue(quizScript);
                            }
                        }
                        else // 정답이 같은 경우엔 별다른 조치를 취하지 않는다.
                            return;
                    }
                }
                else
                    break;

                break;
        }
    }

    // 자신의 정답이 나온 후 한 번 호출
    bool PassiveSpecialAbilityQuiz_GuessMaster()
    {
        // 퀴즈 중이 아니라면...
        if (gameManager.gameState != GameState.Playing)
            return false;

        // 퀴즈 타이머가 작동중이 아니라면 (5초는 필요한 최소시간)
        if (gameManager.quizTimer <= 5.0f)
            return false;

        // 특수 능력이 없다면...
        if (friend.specialAbility == SpecialAbility.None)
            return false;


        switch (friend.specialAbility)
        {
            case SpecialAbility.GuessMaster:    // 찍기고수
                // 모든 페이즈가 끝나고 답을 외치기 전 선택지가 4개 남았을 경우
                // 일정확률로 발동되며 50%의 확률로 정답을 맞춘다.

                // 발동될 확률은 10 * Level 이며 10 레벨을 달성한 후 발동확률은 100% 다.

                // 현재 작동하고 있는 스크립트가 있다면 어쩔건지?? -> 이것도 대기열로 추가?(굿)
                // 정답 스크립트가 추가될 걱정은 ㄴㄴ 이 스킬이 작동된다면 return 시키는 방식으로 ㄱㄱ
                
                if (findAnswer < 4 && gameManager.curQuizList[gameManager.quizIndex].quizType == false) // 단답식에선 이거보다 더 커야함
                    return false;

                if (findAnswer < 6 && gameManager.curQuizList[gameManager.quizIndex].quizType == true)
                    return false;

                int chance = 10 * level;
                int randValue = Random.Range(1,101);

                if(randValue <= chance) // randValue <= chance
                {
                    // 능력발동
                    int guessValue = Random.Range(1, 101);

                    if(guessValue <= 50)
                    {
                        // 정답 맞추기
                        myAnswer = gameManager.curQuizList[gameManager.quizIndex].answer;
                        string[] script = new string[4];
                        script[0] = "어느것을 고를까요...";
                        script[1] = "오 느낌이 왔어!";
                        script[2] = "정답은 바로!!";
                        if(gameManager.curQuizList[gameManager.quizIndex].quizType == false)
                            script[3] = gameManager.curQuizList[gameManager.quizIndex].objective[myAnswer - 1] + " !!";
                        else
                        {
                            int a_RandIdx = Random.Range(0, gameManager.curQuizList[gameManager.quizIndex].saAnswers.Length);
                            script[3] = gameManager.curQuizList[gameManager.quizIndex].saAnswers[a_RandIdx] + " !!";
                        }

                        QuizScript quizScript = new QuizScript(script, true);
                        AddQuizScriptQueue(quizScript);
                        
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                break;
        }
        return false;
    }

    // 객관식 버튼을 누를 때 호출되는 패시브 특수 능력
    public void PassiveSpecialAbility_ByObjectiveBtn()
    {
        // 퀴즈 중이 아니라면...
        if (gameManager.gameState != GameState.Playing)
            return;

        // 특수 능력이 없다면...
        if (friend.specialAbility == SpecialAbility.None)
            return;

        switch (friend.specialAbility)
        {
            case SpecialAbility.Buttinsky:  // 참견쟁이
                
                if (usebuttinsky)
                    return;

                usebuttinsky = true;

                // 반응 확률 = 레벨 * 1.5% (레벨 10 도달시 15%)
                float value = userFriend.level * 1.5f;
                int randValue = Random.Range(0, 101);

                if(randValue <= value) // randValue <= value
                {
                    // 정답 발동시
                    if((gameManager.mySelAnswer != gameManager.curQuizList[gameManager.quizIndex].answer-1 && gameManager.curQuizList[gameManager.quizIndex].quizType == false))
                    {
                        // 하던 대화 잠깐 멈추기.
                        if (scriptCo != null)
                        {
                            StopCoroutine(scriptCo);
                            isTalking = false;
                        }

                        // 만약 다르다면 참견 (정답이라면 참견 안함)
                        string[] tempStr = new string[] { "앗! 그거 아닌거 같은데?" };
                        StartCoroutine(TypingScript(tempStr, myText, false, 0.5f));
                        // 참견에 성공하면 해당 친구 또한 하나 소거 성공
                        findAnswer--;
                        if (findAnswer < 1)
                            findAnswer = 1;

                        // 만약 이미 정답을 말한 상태였다면...??
                        if (curPhase > maxPhase)
                        {
                            // 두 번 정답 말할 수도 있으니 스크립트 지우기
                            quizScript.Clear();

                            // 정답만 다시 도출
                            GuessAnswer(curPhase);
                        }
                    }
                }
                // 유저가 정답 버튼을 누를 시 반응
                // 한 도전에 몇 번의 기회 ? (2~3번?) 틀렸을 때만
                break;
        }
    }

    // 일상 패시브 특수능력
    void PassiveSpecialAbility()
    {
        // 퀴즈 중이 아니라면...
        if (gameManager.gameState != GameState.Ready)
            return;

        // 특수 능력이 없다면...
        if (friend.specialAbility == global::SpecialAbility.None)
            return; 

        switch (friend.specialAbility)
        {
            case global::SpecialAbility.HeartCollector:       // 하트 수집가
                // 이것은 FriendManager.cs와 HeartBalloon에서 해결봄. (isHeartCollector변수에 의해 영향을 받음)
                break;
        }
    }

    // 랜덤 타이머 설정
    public void SetRandomTime()
    {
        float maxValue = (thinkItv / 3) * 2;
        thinkTimer = Random.Range(0.5f, maxValue);
    }

    // 퀴즈 풀 때 대사 하나씩 빼기 (Update에서 호출)
    public void OutputScript()
    {
        if (quizScript.Count > 0 && !isTalking)
        {
            scriptCo = StartCoroutine(TypingScript(quizScript[0].scripts, myText, quizScript[0].isAnswer));
            quizScript.RemoveAt(0);
        }
    }

    // 퀴즈 문제풀기 (Update에서 호출)
    public void ThinkTimer()
    {
        if (startThink)
        {
            if (thinkTimer <= 0)
            {
                StartPhase(gameManager.curQuizList[gameManager.quizIndex], curPhase);
                startThink = false;
            }
            thinkTimer -= Time.deltaTime;
        }
    }

    // 능력과 확률에 따라 퀴즈 소거하기 (QuizThink에서 호출)
    public void StartPhase(Quiz quiz, int curPhase, bool isSkip = false)
    {
        int roulette = 0;
        float value = -1;

        // 성경퀴즈 능력이 있다면
        if (friend.bibleAbilitiy != null)
        {
            // 성경퀴즈 능력중
            for (int i = 0; i < friend.bibleAbilitiy.Length; i++)
            {
                // 해당 퀴즈와 부합하는 성경퀴즈 능력이 있다면
                if (quiz.section == friend.bibleAbilitiy[i].sectionIdx)
                {
                    value = friend.bibleAbilitiy[i].startValue + (((friend.bibleAbilitiy[i].endValue - friend.bibleAbilitiy[i].startValue) / 9) * (level - 1));

                    // 꼼꼼한 친구들은 풀어본 경험이 있다면
                    if (characType == CharacType.Detailed && isDetail)
                    {
                        value *= 2;
                    }

                    // 즉흥적인 친구들은 흥미가 생긴 분야라면
                    if (characType == CharacType.Impromptu && isImpromptu)
                    {
                        value *= 2;
                    }
                }
                else // 해당 퀴즈와 부합하는 능력이 없다면 기본능력치로
                {
                    value = 1 + (level - 1); // 최대치 10
                }

                // 퀴즈의 난이도에 따라 보정 들어감 [float]3.0f-(quiz.level-1)
                if(quiz.level <= 5)
                {
                    value *= 20f;
                }
                else if(quiz.level >= 5 && quiz.level < 10)
                {
                    value *= 10f;
                }
                else if(quiz.level >= 10 && quiz.level < 15)
                {
                    value *= 5f;
                }
                else if(quiz.level >= 15 && quiz.level < 20)
                {
                    value *= 2.2f;
                }
                else if(quiz.level >= 20 && quiz.level < 25)
                {
                    value *= 1.5f;
                }
                else if(quiz.level >= 25 && quiz.level < 30)
                {
                    value *= 1.2f;
                }
            }
        }

        // 확률 생성
        roulette = Random.Range(1, 101);

        // 상황에 관련된 대사 배열 변수 선언은 여기서하고 내용물들은 각 하위 클래스에서 설정
        if (roulette <= value)
        {
            // 소거 성공
            findAnswer--; // 정답 범위 하나 소거

            if (characType == CharacType.Fast) // 성급한 친구들은 30%의 확률로 두 번 소거
            {
                int randChance = Random.Range(0, 3);
                if(randChance == 1)
                {
                    findAnswer--; // 정답 범위 하나 소거
                }
            }

            // 대사 추가 (현재 페이즈와 캐릭터(성격반영)에 따라 랜덤으로...)
            if (considerScript != null && erasureSuccessScript != null)
            {
                if(characType == CharacType.Irresolution) // 우유부단 친구들은 성공과 실패를 말하지 않음.
                {
                    string[] script = new string[1];
                    script[0] = considerScript[Random.Range(0, considerScript.Length)];
                }
                else
                {
                    string[] script = new string[2];

                    if (quiz.quizType == false)
                    {
                        // 객관식의 경우
                        script[0] = considerScript[Random.Range(0, considerScript.Length)];
                        script[1] = "<color=blue>" + erasureSuccessScript[Random.Range(0, erasureSuccessScript.Length)] + "</color>";
                    }
                    else
                    {

                        // 단답식의 경우
                        if (findAnswer > 4)
                        {
                            string[] strList = new string[quiz.saAnswers.Length + quiz.objective.Length];
                            
                            for(int i= 0; i < quiz.saAnswers.Length; i++)
                            {
                                strList[i] = quiz.saAnswers[i];
                            }
                            for(int i = quiz.saAnswers.Length; i < quiz.saAnswers.Length + quiz.objective.Length; i++)
                            {
                                strList[i] = quiz.objective[i - quiz.saAnswers.Length];
                            }

                            int randIdx = Random.Range(quiz.saAnswers.Length, quiz.saAnswers.Length + quiz.objective.Length);

                            script = new string[3];
                            script[0] = considerScript[Random.Range(0, considerScript.Length)];

                            int length = strList[randIdx].Length;
                            length = (int)(length * 0.3f);
                            if (length < 1)
                                length = 1;
                            
                            string randStr = strList[randIdx].Substring(0,length);
                            randStr = randStr.Trim();

                            script[1] = "<color=blue>" + randStr + "</color>...??";
                            script[2] = "아닌가...";
                        }
                        else if(findAnswer > 2)
                        {
                            string[] strList = new string[quiz.saAnswers.Length + quiz.objective.Length];
                            for (int i = 0; i < quiz.saAnswers.Length; i++)
                            {
                                strList[i] = quiz.saAnswers[i];
                            }
                            for (int i = quiz.saAnswers.Length; i < quiz.saAnswers.Length + quiz.objective.Length; i++)
                            {
                                strList[i] = quiz.objective[i - quiz.saAnswers.Length];
                            }

                            int randIdx = Random.Range(0, quiz.saAnswers.Length + quiz.objective.Length);

                            int length = strList[randIdx].Length;
                            length = (int)(length * 0.7f);
                            if (length < 2)
                            {
                                if (strList[randIdx].Length >= 2)
                                    length = 2;
                                else
                                    length = 1;
                            }

                            string randStr = strList[randIdx].Substring(0, length);
                            randStr = randStr.Trim();

                            script = new string[3];
                            script[0] = considerScript[Random.Range(0, considerScript.Length)];
                            script[1] = "<color=blue>" + randStr + "</color>...??";
                            script[2] = "헷갈리네...";
                        }
                        else
                        {
                            string[] strList = new string[quiz.saAnswers.Length + quiz.objective.Length];
                            for (int i = 0; i < quiz.saAnswers.Length; i++)
                            {
                                strList[i] = quiz.saAnswers[i];
                            }
                            for (int i = quiz.saAnswers.Length; i < quiz.saAnswers.Length + quiz.objective.Length; i++)
                            {
                                strList[i] = quiz.objective[i - quiz.saAnswers.Length];
                            }

                            int randIdx = Random.Range(0, quiz.saAnswers.Length + quiz.objective.Length);

                            int aVal = Random.Range(0, 100);
                            if(aVal > 70)
                            {
                                randIdx = 0;
                            }

                            script = new string[3];
                            script[0] = considerScript[Random.Range(0, considerScript.Length)];
                            script[1] = "설마...";
                            script[2] = "<color=blue>" + strList[randIdx] + "</color>...??";
                        }
                    }

                    if (!isSkip)
                    {
                        AddQuizScriptQueue(new QuizScript(script, false));
                    }
                }
            }
        }
        else
        {
            // 소거 실패

            // 대사 추가
            if (considerScript != null && erasureFailScript != null)
            {
                string[] script = new string[2];

                script[0] = considerScript[Random.Range(0, considerScript.Length)];
                script[1] = "<color=red>" + erasureFailScript[Random.Range(0, erasureFailScript.Length)] + "</color>";
                if (!isSkip)
                {
                    AddQuizScriptQueue(new QuizScript(script, false));
                }
            }
        }

        //--------------------------------------------------------------------------------------------------
        GuessAnswer(curPhase, isSkip);
    }

    void GuessAnswer(int curPhase, bool isSkip = false)
    {
        Quiz quiz = gameManager.curQuizList[gameManager.quizIndex];
        // 정답을 찾았거나 마지막 페이즈라면...
        if (findAnswer == 1 || curPhase > maxPhase)
        {
            // 마지막 페이즈이며 정답을 완전히 찾지 못한 경우
            if (findAnswer == 2)
            {
                // 불확실한 정답 대사 & 찍기
                if (characType == CharacType.Bold) // 대담한 친구들은 50%확률로 자신감있는 대답
                {
                    int rand = Random.Range(0, 2);
                    string[] script = new string[2];

                    if (rand == 0)
                    {
                        // 자신감 없는 대답
                        script[0] = uncertainScript[Random.Range(0, uncertainScript.Length)];
                    }
                    else
                    {
                        // 자신감 있는 대답
                        script[0] = confidenceScript[Random.Range(0, confidenceScript.Length)];
                    }

                    int randAnswer = Random.Range(0, 2);
                    if (randAnswer == 0)
                    {
                        // 정답 말하기
                        if(quiz.quizType == false)
                        {
                            myAnswer = quiz.answer;
                            script[1] = quiz.objective[myAnswer - 1] + " !!";
                        }
                        else
                        {
                            int randIdx = Random.Range(0, quiz.saAnswers.Length);
                            myAnswer_SA = quiz.saAnswers[randIdx];
                            //myAnswer = gameManager.curQuizList[gameManager.quizIndex].answer;
                            script[1] = myAnswer_SA + " !!";
                        }

                        if (!isSkip)
                            AddQuizScriptQueue(new QuizScript(script, true));
                        else
                        {
                            float delay = Random.Range(0, 0.5f);
                            StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                        }
                    }
                    else
                    {
                        // 오답 말하기
                        if(quiz.quizType == false)
                        {
                            int answerIdx = quiz.answer;
                            int randomAns = Random.Range(1, quiz.objective.Length);
                            if (randomAns == answerIdx)
                                randomAns++;
                            if (randomAns > quiz.objective.Length)
                                randomAns = 1;
                            myAnswer = randomAns;
                            script[1] = quiz.objective[myAnswer - 1] + " !!";
                        }
                        else
                        {
                            int randIdx = Random.Range(0, quiz.objective.Length);
                            myAnswer_SA = quiz.objective[randIdx];
                            script[1] = myAnswer_SA + " !!";
                        }

                        if (!isSkip)
                            AddQuizScriptQueue(new QuizScript(script, true));
                        else
                        {
                            float delay = Random.Range(0, 0.5f);
                            StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                        }
                    }
                }
                else // 선택지가 2개 남아있는 경우이면서 대담한 친구들이 아닌 경우
                {
                    string[] script = new string[2];

                    // 자신감 없는 대답
                    script[0] = uncertainScript[Random.Range(0, uncertainScript.Length)];

                    int randAnswer = Random.Range(0, 2);
                    if (randAnswer == 0)
                    {
                        // 정답 말하기
                        if(quiz.quizType == false)
                        {
                            myAnswer = quiz.answer;
                            script[1] = quiz.objective[myAnswer - 1] + " !!";
                        }
                        else
                        {
                            int randIdx = Random.Range(0, quiz.saAnswers.Length);
                            myAnswer_SA = quiz.saAnswers[randIdx];
                            //myAnswer = gameManager.curQuizList[gameManager.quizIndex].answer;
                            script[1] = myAnswer_SA + " !!";
                        }
                        
                        if (!isSkip)
                            AddQuizScriptQueue(new QuizScript(script, true));
                        else
                        {
                            float delay = Random.Range(0, 0.5f);
                            StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                        }
                    }
                    else
                    {
                        // 오답 말하기
                        if (quiz.quizType == false)
                        {
                            int answerIdx = quiz.answer;
                            int randomAns = Random.Range(1, quiz.objective.Length);
                            if (randomAns == answerIdx)
                                randomAns++;
                            if (randomAns > quiz.objective.Length)
                                randomAns = 1;
                            myAnswer = randomAns;
                            script[1] = quiz.objective[myAnswer - 1] + " !!";
                        }
                        else
                        {
                            int randIdx = Random.Range(0, quiz.objective.Length);
                            myAnswer_SA = quiz.objective[randIdx];
                            script[1] = myAnswer_SA + " !!";
                        }
                        
                        if (!isSkip)
                            AddQuizScriptQueue(new QuizScript(script, true));
                        else
                        {
                            float delay = Random.Range(0, 0.5f);
                            StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                        }
                    }
                }
            }
            // 마지막 페이즈이며 아예 정답에 근접하지 못한 경우
            else if (findAnswer > 2)
            {
                if ((findAnswer == 4 && !isSkip && quiz.quizType== false) || 
                    (findAnswer == 6 && !isSkip && quiz.quizType== true))
                {     
                    if(PassiveSpecialAbilityQuiz_GuessMaster())
                    {
                        return;
                    }
                }

                // 찍기대사 & 찍기
                string[] script = new string[2];
                script[0] = randomScript[Random.Range(0, randomScript.Length)];

                if(quiz.quizType == false)
                {
                    int randomAns = Random.Range(1, quiz.objective.Length);
                    myAnswer = randomAns;
                    script[1] = quiz.objective[myAnswer - 1] + " !!";
                }
                else
                {
                    string[] strList = new string[quiz.saAnswers.Length + quiz.objective.Length];

                    for (int i = 0; i < quiz.saAnswers.Length; i++)
                    {
                        strList[i] = quiz.saAnswers[i];
                    }
                    for (int i = quiz.saAnswers.Length; i < quiz.saAnswers.Length + quiz.objective.Length; i++)
                    {
                        strList[i] = quiz.objective[i - quiz.saAnswers.Length];
                    }

                    if (findAnswer > 4)
                    {
                        int randIdx = Random.Range(0, quiz.saAnswers.Length + quiz.objective.Length);

                        myAnswer_SA = strList[randIdx];
                        script[1] = myAnswer_SA + " !!";
                    }
                    else
                    {
                        int randIdx = Random.Range(0, quiz.saAnswers.Length + (int)(quiz.objective.Length * 0.7f));

                        myAnswer_SA = strList[randIdx];
                        script[1] = myAnswer_SA + " !!";
                    }
                }
                
                if (!isSkip)
                    AddQuizScriptQueue(new QuizScript(script, true));
                else
                {
                    float delay = Random.Range(0, 0.5f);
                    StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                }
            }

            // 정답을 마지막 페이즈에 찾았다면...
            if (findAnswer == 1 && curPhase > maxPhase)
            {
                // 신중한 친구들은 여기서 확률에 따라 조심스럽게 말하기
                if (characType == CharacType.Careful)
                {
                    int rand = Random.Range(0, 2);
                    string[] script = new string[2];
                    if (rand == 0)
                    {
                        // 자신감 없는 대답
                        script[0] = uncertainScript[Random.Range(0, uncertainScript.Length)];
                    }
                    else
                    {
                        // 자신감 있는 대답
                        script[0] = confidenceScript[Random.Range(0, confidenceScript.Length)];
                    }
                    // 정답 말하기
                    if(quiz.quizType == false)
                    {
                        myAnswer = quiz.answer;
                        script[1] = quiz.objective[myAnswer - 1] + " !!";
                    }
                    else
                    {
                        int randIdx = Random.Range(0, quiz.saAnswers.Length);
                        myAnswer_SA = quiz.saAnswers[randIdx];
                        script[1] = myAnswer_SA + " !!";
                    }
                    
                    if (!isSkip)
                        AddQuizScriptQueue(new QuizScript(script, true));
                    else
                    {
                        float delay = Random.Range(0, 0.5f);
                        StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                    }
                }
                else // 자신있게 대답하는 성격 유형
                {
                    string[] script = new string[2];
                    script[0] = confidenceScript[Random.Range(0, confidenceScript.Length)];
                    // 정답 외치기
                    if(quiz.quizType == false)
                    {
                        myAnswer = quiz.answer;
                        script[1] = quiz.objective[myAnswer - 1] + " !!";
                    }
                    else
                    {
                        int randIdx = Random.Range(0, quiz.saAnswers.Length);
                        myAnswer_SA = quiz.saAnswers[randIdx];
                        script[1] = myAnswer_SA + " !!";
                    }
                    
                    if (!isSkip)
                        AddQuizScriptQueue(new QuizScript(script, true));
                    else
                    {
                        float delay = Random.Range(0, 0.5f);
                        StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                    }
                    // 모든 scriptQueue 클리어하고 동작하던 script 코루틴 정지
                }
            }
            // 정답을 일찍 찾았다면...
            else if (findAnswer == 1 && curPhase <= maxPhase)
            {
                string[] script = new string[2];

                script[0] = uncertainScript[Random.Range(0, uncertainScript.Length)];
                // 정답 외치기
                if(quiz.quizType == false)
                {
                    myAnswer = quiz.answer;
                    script[1] = quiz.objective[myAnswer - 1] + "!";
                }
                else
                {
                    int randIdx = Random.Range(0, quiz.saAnswers.Length);
                    myAnswer_SA = quiz.saAnswers[randIdx];
                    script[1] = myAnswer_SA + " !!";
                }

                if (!isSkip)
                    AddQuizScriptQueue(new QuizScript(script, true));
                else
                {
                    float delay = Random.Range(0, 0.5f);
                    StartCoroutine(TypingScript(new string[] { script[1] }, myText, true, delay));
                }
            }
        }
    }

    public void AddQuizScriptQueue(QuizScript scripts)
    {
        quizScript.Add(scripts);
    }

    // 맥스 페이즈 설정
    public void InitMaxPhase()
    {
        if (characType == CharacType.Irresolution)
            maxPhase = 6;
        else if (characType == CharacType.Fast)
            maxPhase = 4;
        else
            maxPhase = 5;

        thinkItv = (gameManager.maxTime - 8 - offsetTime) / maxPhase;
    }

    // 유저가 스킵을 눌렀을 때
    public void UserTimerSkip()
    {
        // 모든 스크립트 제거
        quizScript.Clear();

        if (scriptCo != null)
        { 
            if(curPhase < maxPhase+1)
            { 
                StopCoroutine(scriptCo);
                isTalking = false;
            }
        }

        int a_CurPhase = curPhase;

        // 동작중인 생각이 있다면 계산 안함. 페이즈 낭비가 없게 하기 위해 페이즈를 하나 줄여줌.
        if(startThink)
        {
            a_CurPhase--;
            if (a_CurPhase < 1)
                a_CurPhase = 1;

            startThink = false;
        }

        // 남은 페이즈 자동계산(단 말은 안함)
        for (int i = a_CurPhase+1; i <= maxPhase+1; i++)
        {
            if (findAnswer == 1)
                return;

            //Debug.Log("스킵페이즈 : " + i);
            StartPhase(gameManager.curQuizList[gameManager.quizIndex], i, true);
        }
    }

    public void CorrectColor()
    {
        if (gameManager.curQuizList[gameManager.quizIndex].quizType == false)
        {
            // 객관식 채점
            if (myAnswer == gameManager.curQuizList[gameManager.quizIndex].answer)
            {
                myText.color = new Color(2f / 255f, 149f / 255f, 89f / 255f);
                myText.fontStyle = FontStyles.Bold;
            }
            else
            {
                myText.color = Color.red;
            }
        }
        else
        {
            bool isAnswer = false;
            // 단답식 채점
            for (int i = 0; i < gameManager.curQuizList[gameManager.quizIndex].saAnswers.Length; i++)
            {
                if (myAnswer_SA.Trim() == gameManager.curQuizList[gameManager.quizIndex].saAnswers[i].Trim())
                {
                    isAnswer = true;
                }
            }

            if(isAnswer)
            {
                myText.color = new Color(2f / 255.0f, 149.0f / 255.0f, 89.0f / 255f);
                myText.fontStyle = FontStyles.Bold;
            }
            else
            {
                myText.color = Color.red;
            }
        }
    }

    // 정답이 공개됐을 때 정답 여부에 따라 -> 아싸, 아이고 && 초기화 시켜야할 것들 초기화
    public int OpenAnswer() // 정답공개
    {
        float randDelay = Random.Range(0, 0.7f);
        int reward = 0;
        myText.color = Color.black;
        myText.fontStyle = FontStyles.Normal;
        if(gameManager.curQuizList[gameManager.quizIndex].quizType == false)
        {
            // 객관식 채점
            if(myAnswer == gameManager.curQuizList[gameManager.quizIndex].answer)
            {
                reward = 1;
            }
        }
        else
        {
            // 단답식 채점
            for(int i =0; i < gameManager.curQuizList[gameManager.quizIndex].saAnswers.Length; i++)
            {
                if(myAnswer_SA.Trim() == gameManager.curQuizList[gameManager.quizIndex].saAnswers[i].Trim())
                {
                    reward = 1;
                }
            }
        }

        if(reward == 1)
        {
            // 정답대사
            int randIdx = Random.Range(0, correctScript.Length);
            if (scriptCo != null)
            {
                isTalking = false;
                StopCoroutine(scriptCo);
            }
            scriptCo = StartCoroutine(TypingTimerScript(correctScript[randIdx], myText, 3.0f, randDelay));
        }
        else
        {
            // 오답대사
            int randIdx = Random.Range(0, incorrectScript.Length);
            if (scriptCo != null)
            {
                isTalking = false;
                StopCoroutine(scriptCo);
            }
            scriptCo = StartCoroutine(TypingTimerScript(incorrectScript[randIdx], myText, 3.0f, randDelay));
        }

        curPhase   = 1;
        findAnswer = 4;
        myAnswer   = -1;
        startThink = false;
        myAnswer_SA = "";
        // 퀴즈당 능력 사용 초기화
        usebuttinsky = false;
        useThinEar = false;

        return reward;
    }
    public void EmptyDialogue()
    {
        if (scriptCo != null)
        {
            isTalking = false;
            StopCoroutine(scriptCo);
        }
        myText.text = "";
    }

    // 퀴즈가 모두 끝났을 때 -> 마무리멘트 && 초기화 시켜야할 것들 초기화
    public void EndQuiz(int isSuccess) // 0 : 퍼펙트, 1 : 통과, 2 : 실패
    {
        // 능력 사용 초기화
        userHero = false;
        usebuttinsky = false;

        curPhase = 1;
        findAnswer = 4;
        myAnswer = -1;
        startThink = false;
        isImpromptu = false;
        isDetail = false;
        isTalking = false;

        int rand = Random.Range(0, 3);
        if (rand < 1)
            return;

        if (isSuccess == 0)
        {
            int index = Random.Range(0, perfectScript.Length);
            StartCoroutine(TypingTimerScript(perfectScript[index], myText, 3.0f));
        }
        else if(isSuccess == 1)
        {
            int index = Random.Range(0, successScript.Length);
            StartCoroutine(TypingTimerScript(successScript[index], myText, 3.0f));
        }
        else if(isSuccess == 2)
        {
            int index = Random.Range(0, failScript.Length);
            StartCoroutine(TypingTimerScript(failScript[index], myText, 3.0f));
        }
    }

    // 대사 내뱉기 (정답 말하는 건 따로 [해당 퀴즈의 타이머가 종료될 때까지 유지되어야 하기 때문에])
    public IEnumerator TypingScript(string[] strs, TextMeshProUGUI textUI, bool Remain = false, float delay = 0.0f)
    {
        isTalking = true;

        while (delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < strs.Length; i++)
        {
            string tempStr = strs[i];
            int strTypingLength = tempStr.GetTypingLength();

            textUI.text = "";

            int lineLength = tempStr.Length; // 앞으로 남은 문자열
            int emptyIdx = 0;                // 현재 줄의 쓰인 문자열

            if(tempStr.Length > 17 && Remain) // 너무 긴 객관식 정답 외칠때는 줄임말을 넣기
            {
                for (int j =0; j< tempStr.Length; j++)
                {
                    if (tempStr[j] == ' ' && j > 10)
                    {
                        tempStr = tempStr.Substring(0, j-1) + "...";
                        strTypingLength = tempStr.GetTypingLength();
                        break;
                    }
                }
            }

            if(!Remain)
            { 
                for(int j =0; j < tempStr.Length; j++)
                {
                    if(lineLength - j > 10 && emptyIdx > 15)
                    { 
                        if(tempStr[j] == ' ')
                        {
                            tempStr = tempStr.Remove(j, 1);     // 띄어쓰기 삭제
                            tempStr = tempStr.Insert(j, "\n");  // 띄어쓰기 대신 줄내림
                            emptyIdx = 0;                       
                        }
                    }
                    emptyIdx++;
                }
            }

            bool isTag = false;

            // 텍스트 넣기
            for (int j = 0; j <= strTypingLength; j++)
            {
                if (strs[i].Typing(j).Length > 0)
                {
                    if (strs[i].Typing(j).Substring(strs[i].Typing(j).Length - 1, 1) == "<")
                        isTag = true;
                    if (strs[i].Typing(j).Substring(strs[i].Typing(j).Length - 1, 1) == ">")
                        isTag = false;
                }

                if (isTag == false)
                {
                    textUI.text = tempStr.Typing(j);
                }
                yield return new WaitForSeconds(0.03f);
            }

            yield return new WaitForSeconds(1.0f);
        }

        if (!Remain)
            textUI.text = "";

        isTalking = false;

        if (interactCo != null)
            interactCo = null;
    }

    // 일정 타이머가 지난 후, 대화상자가 비워지는 함수
    public IEnumerator TypingTimerScript(string str, TextMeshProUGUI textUI, float timer, float delay = 0.0f)
    {
        isTalking = true;

        while(delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }

        int strTypingLength = str.GetTypingLength();
        textUI.text = "";

        string tempStr = str;
        int lineLength = tempStr.Length;
        int emptyIdx = 0; // 현재 줄에서 출력한 텍스트 길이

        for (int j = 0; j < tempStr.Length; j++)
        {
            if (lineLength - j > 6 && emptyIdx > 10)
            {
                if (tempStr[j] == ' ')
                {
                    tempStr = tempStr.Remove(j, 1);
                    tempStr = tempStr.Insert(j, "\n");
                    emptyIdx = 0;
                }
            }
            emptyIdx++;
        }

        // 텍스트 넣기
        for (int j = 0; j <= strTypingLength; j++)
        {
            textUI.text = str.Typing(j);
            yield return new WaitForSeconds(0.03f);
        }

        yield return new WaitForSeconds(timer);
        textUI.text = "";
        isTalking = false;

        if (interactCo != null)
            interactCo = null;
    }

    // 퀴즈 시작시
    public void StartQuiz()
    {
        isTalking = false;

        int randEvent = Random.Range(0, 2);
        
        if(randEvent == 0)
        {
            // 대사 출력
            if(startScript == null)
            {
                Debug.LogWarning(friend.name);
            }
            int index = Random.Range(0, startScript.Length);
            float randDelay = Random.Range(0, 1.5f);
            StartCoroutine(TypingTimerScript(startScript[index], myText, 2.0f, randDelay));
        }

        // 즉흥적인 친구는 퀴즈수의 1/4만큼 랜덤 능력 뽑기
        if(characType == CharacType.Impromptu)
        {
            int count = gameManager.curQuizList.Count / 4;
            impromptuRandAbility = new int[count];

            for (int i =0; i < count; i++)
            {
                int randIdx = Random.Range(1, GlobalValue.totalTestamentsEng.Length);
                impromptuRandAbility[i] = randIdx;
            }
        }
    }

    // 능력과 관련된 문제 또는 능력치(30이상)가 높은 문제
    public void QuizEvent(Quiz quiz)
    {
        isDetail = false;
        isImpromptu = false;

        // 성격 우선 (꼼꼼함, 즉흥적)
        if (characType == CharacType.Detailed)
        {
            foreach (UserQuizData node in GlobalValue.userQuizDataList)
            {
                if(node.sectionName == GlobalValue.totalTestamentsEng[quiz.section])
                {
                    for (int i = 0; i < node.quizIdArray.Length; i++)
                    {
                        // 이미 풀어본 문제라면...
                        if (quiz.id == node.quizIdArray[i])
                        {
                            int randIdx = Random.Range(0, quizIntroScript.Length);
                            float randDelay = Random.Range(0, 0.7f);
                            StartCoroutine(TypingTimerScript(quizIntroScript[randIdx], myText, 1.0f, randDelay));
                            isDetail = true;
                            return;
                        }
                    }
                }
            }
        }
        else if(characType == CharacType.Impromptu) // 랜덤으로 할당받은 능력치에 해당한다면
        {
            for (int i =0; i < impromptuRandAbility.Length; i++)
            {
                if(impromptuRandAbility[i] == quiz.section)
                {
                    isImpromptu = true;
                    int randIdx = Random.Range(0, quizIntroScript.Length);
                    float randDelay = Random.Range(0, 0.7f);
                    StartCoroutine(TypingTimerScript(quizIntroScript[randIdx], myText, 1.0f, randDelay));
                    return;
                }
            }
        }

        // 퀴즈 능력 (30이상이라면)
        if(friend.bibleAbilitiy != null)
        { 
            for(int i =0; i< friend.bibleAbilitiy.Length; i++ )
            {
                if(friend.bibleAbilitiy[i].sectionName == GlobalValue.totalTestamentsEng[quiz.section])
                {
                    float curVal = friend.bibleAbilitiy[i].startValue + (((friend.bibleAbilitiy[i].endValue - friend.bibleAbilitiy[i].startValue) / 9) * (level - 1));

                    if(curVal > 30)
                    {
                        int randIdx = Random.Range(0, quizIntroScript.Length);
                        float randDelay = Random.Range(0, 0.7f);
                        StartCoroutine(TypingTimerScript(quizIntroScript[randIdx], myText, 1.0f, randDelay));
                        return;
                    }
                }
            }
        }
    }

    public void SetFindAnswer(bool isSA) // isSA가 true면 단답식 false면 객관식 
    {
        if(isSA == false)
        {
            findAnswer = 4;
        }
        else
        {
            findAnswer = 6;
        }
    }
    // 일상 대화는 캐릭터의 개성에 맞게

    // 문제는 공통으로 하고 싶은데...
    // 말투가 다른건 어떻게??
    // 성격에 따라?? (소심한 사람, 확신을 가진 사람)

    // 일정 시간 마다 함수 발생
    // 일정 확률로 한 번에 맞추기
    // 확률에 따라 소거법으로 ㄱ
    // 한 퀴즈당 많이 하면 6번?


    // 유저가 시간 스킵을 눌렀을 땐 ?

    // ex) 창세기가 나왔고 창세기 문제에 대한 능력이 5%라면...
    // - 0~5초, 5~10초, 10~15초, 15~20초, 20~25초 마다 소거법 이벤트 발생
    // - 모든 소거를 성공하고 정답만 남았다면 바로 정답을 외친다.
    // - 마지막에 2개이상 남았다면 그 중 찍는다.
    // - 마지막에 남는 개수별로 말하는 대사가 다르다.
    // - 개개인의 성격으로 인해 친구들이 말한 정답중 헷갈릴 수 있도록 하는 대사 (단, 전조 대사로 알아챌 수 있게 만들기)

    // 문제 이벤트
    // 1개 정답을 외침 ( 남은 시간(20~25에 성공하면...)과 성격에 따라... 2개일 때와 비슷 )
    // 2개 헷갈리는 듯한 멘트
    // 3개 어려워하는 듯한 멘트
    // 4개 에라 모르겠다 찍기신공!

    // 특수능력
    // - 영웅      : 아무도 문제를 맞추지 못했다면 20%확률로 정답을 맞춘다. (퀴즈당 1회 발동)
    // - 참견쟁이  : 일정확률로 플레이어가 오답을 누를 때 힌트를 준다.
    // - 팔랑귀    : 선택지가 2개 남았을 경우, 50%의 확률로 해당 퀴즈에 대한 능력치가 가장 높은 친구의 답을 따라함. (본인이 맞았을 수도 있으므로)
    // - 찍기고수  : 마지막 페이즈에 선택지가 4개 남았을 때 40%의 확률로 정답

    //   성격

    // - 신중함 (마지막 페이즈에 정답을 맞추면 일정 확률로 자신없어 함) *             마지막 전 페이즈 확신은 100% 정답 (마지막 페이즈에 정답을 맞춰도 불확신 대사 출력, 그 전까지 맞추면 확신 대사 출력)
    //              "신중함은 때로 소심함이 되어 자신없는 대답을 할 때도 있습니다. 하지만 끝까지 신중한 만큼 그들의 자신있는 대답은 신뢰할만 합니다."

    // - 대담함 (마지막 페이즈에 두 개 남으면 일정확률로 마치 정답인양 말함) *          
    //              "가끔은 과도한 자신감으로 인해 확신이 없어도 정답인양 말하곤 합니다."

    // - 우유부단 (끝까지 말 안하다가 마지막에 말함 [페이즈가 더 많음]) **                   
    //              "그들은 쉽게 결정하지 못하는 성격으로 인해 자신의 생각을 잘 표현하지 않지만 그들이 내린 결정은 다른 친구들보다 더 많은 과정을 거친 결과입니다."              

    // - 꼼꼼함 (플레이어가 풀었던 문제들은 보정효과를 받음) ***
    //              "이 친구들은 당신이 풀었던 문제들을 기록하는 습관이 있습니다. 이미 풀었던 문제에서 이 친구들은 큰 도움이 될 것입니다."

    // - 성급한 (일정확률(30%)로 2번씩 계산함) **
    //              "이 친구들은 두뇌회전이 굉장히 빠릅니다. 누구보다 빠르게 결론에 도달할 가능성이 크죠!"

    // - 즉흥적 (퀴즈마다 랜덤으로 지정된 분야의 능력치가 두배가 됨) **
    //              "자주 기분이 변화하는 이 친구들은 기분에 따라 흥미도 변합니다. 흥미가 생긴 문제는 평소보다 잘 풀지도??"

    // 덤벙댐, 겁쟁이, 실수쟁이, 칠칠맞음, 
}
