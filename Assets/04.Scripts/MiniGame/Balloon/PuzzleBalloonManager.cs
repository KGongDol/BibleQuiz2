using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using System.Collections.Generic;
using UnityEngine.Networking;
using System.Collections;
using SimpleJSON;

public class NonSenseQuiz
{
    public string quizStr;
    public string answerStr;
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

    public GameObject       puzzleQuizPanel;        // ½ÃÀÛ 3ÃÊ Å¸ÀÌ¸Ó°¡ ³¡³ª¸é ¿ÀÇÂ
    public Transform        answerPanelTr;          // Á¤´ä Å°¿öµå ³ëµå ¿©±â´Ù°¡
    public TextMeshProUGUI  puzzleText;             // ÄûÁî ÅØ½ºÆ®
    public TextMeshProUGUI  puzzleTimerText;        // ÄûÁî Å¸ÀÌ¸Ó ÅØ½ºÆ®
    public GameObject       guidePanel;
    public TextMeshProUGUI  timerText;              // ÆÛÁñ ÀÚÃ¼ ½ÃÀÛÇÏ´Â Å¸ÀÌ¸Ó ÅØ½ºÆ®
    public GameObject       answerKeywordPrefab;    // Á¤´ä Å°¿öµå ÇÁ¸®ÆË
    public GameObject[]     keywordBalloonPrefab;   // Å°¿öµå Ç³¼± ÇÁ¸®ÆË
    public TouchCamera      touchCam;
    public GameObject       msgPrefab;
    public UIButton         skipQuizBtn;            // ÄûÁî ½ºÅµ ¹öÆ°
    List<NonSenseQuiz>      nonSenseQuizList    = new List<NonSenseQuiz>();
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
    int             answerValuePer = 80; // Á¤´ä Å°¿öµå »ý»êÇÒ È®·ü
    int             correctCount = 0;       // ¸ÂÃá ¹®Á¦ ¼ö
    int earnTalent = 0;
    int earnHeart  = 0;
    int earnScore  = 0;
    int earnExp    = 0;

    // ÄûÁî ¹æ½ÄÀº ¾î¶»°Ô ÇÒ °ÍÀÎ°¡? (¸î ¹®Á¦?) or (°í½ºÅ¾?) or (Å¸ÀÌ¸Ó°¡ ´Ù µÉ¶§±îÁö?)
    // Å¸ÀÌ¸Ó°¡ ´Ù µÉ¶§±îÁö ¹æ½ÄÀº -> ÄûÁî¸¦ ¸ÂÃß¸é Å¸ÀÌ¸Ó Á¶±Ý Ãß°¡?
    // º¸»óÀº ¾î¶»°Ô?

    public GameManager gameManager;
    float skipBtnCoolTime = 0.0f;
    // ÄûÁî ³Ñ¾î°¡±â ¹öÆ° ¸¸µé±â (´ë½Å ÆÐ³ÎÆ¼ ºÎ°ú) (½Ã°£ -20)


    void Awake()
    {
        if (null == instance)
        {
            //ÀÌ Å¬·¡½º ÀÎ½ºÅÏ½º°¡ Åº»ýÇßÀ» ¶§ Àü¿ªº¯¼ö instance¿¡ °ÔÀÓ¸Å´ÏÀú ÀÎ½ºÅÏ½º°¡ ´ã°ÜÀÖÁö ¾Ê´Ù¸é, ÀÚ½ÅÀ» ³Ö¾îÁØ´Ù.
            instance = this;
        }
        else
        {
            //¸¸¾à ¾À ÀÌµ¿ÀÌ µÇ¾ú´Âµ¥ ±× ¾À¿¡µµ Hierarchy¿¡ GameMgrÀÌ Á¸ÀçÇÒ ¼öµµ ÀÖ´Ù.
            //±×·² °æ¿ì¿£ ÀÌÀü ¾À¿¡¼­ »ç¿ëÇÏ´ø ÀÎ½ºÅÏ½º¸¦ °è¼Ó »ç¿ëÇØÁÖ´Â °æ¿ì°¡ ¸¹Àº °Í °°´Ù.
            //±×·¡¼­ ÀÌ¹Ì Àü¿ªº¯¼öÀÎ instance¿¡ ÀÎ½ºÅÏ½º°¡ Á¸ÀçÇÑ´Ù¸é ÀÚ½Å(»õ·Î¿î ¾ÀÀÇ GameMgr)À» »èÁ¦ÇØÁØ´Ù.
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

    // 1. ¿ì¼± ÄûÁî ÇÒ°Å³Ä°í ¹°¾îº¸±â
    //  - ½ÃÀÛÇÏ¸é 3ÃÊ Å¸ÀÌ¸Ó
    //  - ¾Æ´Ï¸é ·Îºñ È­¸éÀ¸·Î µ¹¾Æ°¡±â
    // 2. ½ÃÀÛÇÏ¸é 3ÃÊ ÈÄ ¹®Á¦¶û ´ä¾È ±ÛÀÚ ¼ö ÁÖ¾îÁü.
    // 3. °¡-ÆR Áß ·£´ýÀ¸·Î Ç³¼± ÁÖ±âÀûÀ¸·Î ¶ç¿ì±â
    // 4. ´ä¾È ±ÛÀÚ º°·Î ºÐ·ùÇØ¼­ Áö¼ÓÀûÀ¸·Î ¶ç¿ì±â.
    // 5. Ç³¼± ±âÈ¸´Â 3¹ø?
    void Start()
    {
        SetNonseQuizList(); // ³í¼¾½º ÄûÁî ¼¼ÆÃ

        skipQuizBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (puzzleTimer < 20f)
                return;
            skipQuizBtn.Interactable = false;
            skipBtnCoolTime = 3.0f;
            // ´ÙÀ½ ÄûÁî·Î...
            NextQuiz();
            // ½Ã°£ÃÊ ÆÐ³ÎÆ¼ ºÎ°ú

            WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 200.0f;
            int addVal = AddQuizTimer(-20);
            msg.warningMsg.text = "ÆÐ³ÎÆ¼ " + addVal + "ÃÊ!";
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

        PuzzleStartTimer(); // ½ÃÀÛ Å¸ÀÌ¸Ó
        PuzzleTimer();      // ÄûÁî Å¸ÀÌ¸Ó ÁøÇà
        QuizProcess();      // ÄûÁî ÇÁ·Î¼¼½º ÁøÇà
        BalloonSensor();    // Ç³¼± ÅÍÄ¡ °¨Áö
    }
    
    void QuizProcess() // ÄûÁî º»°ÝÀûÀ¸·Î ½ÃÀÛ
    {
        // 1. Display Quiz
        if (curQuizIndex < 0)
            return;
        
        DisplayQuiz();
        GenerateBalloon();
    }

    void BalloonSensor() // Ç³¼± ÅÍÄ¡ °¨Áö
    {
        // ÇÏÆ® Ç³¼± ÅÍÄ¡ °¨Áö
        if (Input.GetMouseButtonDown(0))
        {
            // UI¸¦ ÅÍÄ¡ÁßÀÌ ¾Æ´Ò ¶§ °¡´É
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
            // ¾ÆÁ÷ Á¤´äÃ³¸®°¡ ¾ÈµÈ Å°¿öµå°¡ ÀÖ´Ù¸é...
            if (!answerResult[i])
                return;
        }
        
        FindObjectOfType<GameManager>().CorrectEffect(true);

        // ¸ðµç Á¤´äÃ³¸®°¡ ¿Ï·áµÆ´Ù¸é...
        WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
        msg.GetComponent<RectTransform>().position -= Vector3.up * 200.0f;
        int addVal = AddQuizTimer(10);
        msg.warningMsg.text = "º¸³Ê½º +" + addVal + "ÃÊ!!";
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

        // 3¹øÂ° Á¤´ä½Ã => ÇÏÆ®10°³, 6¹øÂ° Á¤´ä½Ã => ÇÏÆ® 20°³, 10¹øÂ° Á¤´ä½Ã => ÇÏÆ® 30°³
        if (correctCount == 3 && GlobalValue.userData.isNonsense == false)
        {
            int heartReward = 10;
            earnHeart += heartReward;
            msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
            msg.warningMsg.text = "º¸»ó " + heartReward + " ÇÏÆ®!!";
            msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
            gameManager.GetQuizHeart(heartReward, gameManager.lobbyHeartImg.transform, gameManager.heartText, earnHeart, gameManager.quizTalentEmitterPos);
        }
        else if(correctCount == 6 && GlobalValue.userData.isNonsense == false)
        {
            int heartReward = 20;
            earnHeart += heartReward;
            msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
            msg.GetComponent<RectTransform>().position -= Vector3.up * 400.0f;
            msg.warningMsg.text = "º¸»ó " + heartReward + " ÇÏÆ®!!";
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
                msg.warningMsg.text = "º¸»ó " + heartReward + " ÇÏÆ®!!";
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
                gameManager.GetQuizHeart(heartReward, gameManager.lobbyHeartImg.transform, gameManager.heartText, earnHeart, gameManager.quizTalentEmitterPos);
            }

            // °ÔÀÓ ³¡³»±â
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
                msg.warningMsg.text = "º¸»ó " + talentReward + " ´Þ¶õÆ®!!";
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);
                gameManager.GetQuizTalent(talentReward, gameManager.lobbyTalentImg.transform, gameManager.talentText, earnTalent, gameManager.quizTalentEmitterPos);
            }
        }

        //¸ðµç Ç³¼± ÅÍ¶ß¸®±â
        AllExplosion();

        // ´ÙÀ½ ÄûÁî·Î ¤¡¤¡
        Invoke("NextQuiz", 1.0f);
    }
    bool CheckKeyword(KeywordBalloon keyword)
    {
        WarningMessageFade msg = Instantiate(msgPrefab, GameObject.Find("MasterCanvas").transform).GetComponent<WarningMessageFade>();
        msg.GetComponent<RectTransform>().position = Camera.main.WorldToScreenPoint(keyword.transform.position + (Vector3.up * 0.6f));
        // ÀÌ¹Ì Á¤´äÀ¸·Î Ã¼Å©µÈ Å°¿öµå´Â ¾î¶»°Ô ½ºÅµÇÒ °ÍÀÎ°¡?
        for (int i =0; i < answerKeywordList.Count; i++)
        {
            if(answerResult[i])
            {
                continue;
            }
            
            if(nonSenseQuizList[curQuizIndex].answerStr[i] == keyword.keyword)
            {
                // Á¤´äÀÏ °æ¿ì

                // Á¤´ä Ç³¼± ¸®½ºÆ®¿¡¼­ ÇØ´ç Ç³¼± Á¦°Å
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
                //answerKeywordList[i].gameObject.SetActive(true); // ÀÌ°Å´Â Å°¿öµå°¡ ui¿¡ µµÂøÇÏ°í ÇÏµµ·Ï ÇÏÀÚ.
                // answerKeywordList[i] ÀÇ WorldÀ§Ä¡¸¦ ¾ò¾î¼­ ExplosionÀÇ µÎ¹øÂ° ÀÎÀÚ·Î ³Ñ°ÜÁÖÀÚ.
                Vector3 tarPos = Camera.main.ScreenToWorldPoint(answerKeywordList[i].rectTransform.position);
                tarPos.z = 0;
                CorrectEffect();
                keyword.ExplosionCorrect(answerKeywordList[i]);

                int addVal = AddQuizTimer(3);
                msg.warningMsg.text = "+" + addVal + "ÃÊ";
                msg.warningMsg.color = new Color(0.1269135f, 0.8679245f, 0.5877138f);

                // Å°¿öµå º¸»ó
                int unitValue = 15;
                earnTalent += unitValue;
                gameManager.GetQuizTalent(unitValue, gameManager.lobbyTalentImg.transform, gameManager.talentText, earnTalent, keyword.transform);
                return true;
            }
        }

        // À§¿¡¼­ Á¤´äÀ¸·Î ¸®ÅÏµÇÁö ¾ÊÀ¸¸é ¿À´ä ( ¹úÄ¢À¸·Î 3ÃÊ °¨¼Ò )
        int addVal2 = AddQuizTimer(-5);
        msg.warningMsg.text = addVal2 + "ÃÊ";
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
        // ½Ã°¢Àû È¿°ú
        // ¼Ò¸® È¿°ú
    }
    void InCorrectEffect()
    {
        // ½Ã°¢Àû È¿°ú
        // ¼Ò¸® È¿°ú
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
        // Á¤´ä Ç³¼± È®·ü ÃøÁ¤
        KeywordBalloon keywordBalloon;
        int randVal = Random.Range(0, 100);
        // ±ÛÀÚ ¼ö¿¡ µû¶ó (±ÛÀÚ¼ö°¡ ¸¹À»¼ö·Ï È®·ü¾÷)
        //int keyNumRandVal = nonSenseQuizList[curQuizIndex].answerStr.Length * 10;
        //if (keyNumRandVal > 30)
        //    keyNumRandVal = 30;
        //// ½Ã°£¿¡ µû¶ó (½Ã°£ÀÌ ÃË¹ÚÇÒ ¼ö·Ï È®·ü¾÷)
        //int timerRandVal = ((int)(puzzleTimer - puzzleOriginTimer) * -1) / 10;
        //// ÄûÁî ÀÎµ¦½º¿¡ µû¶ó (ÄûÁî ÀÎµ¦½º°¡ ÀÛÀ» ¼ö·Ï È®·ü¾÷)
        //int indexRandVal = 50 - (curQuizIndex * 10);
        //if (indexRandVal < 0)
        //    indexRandVal = 0;

        //answerValuePer = indexRandVal + timerRandVal + keyNumRandVal;
      
        answerValuePer = 20;
        if(nonSenseQuizList[curQuizIndex].answerStr.Length > 2)
        {
            answerValuePer += (nonSenseQuizList[curQuizIndex].answerStr.Length - 2) * 5;
        }
        if (answerValuePer > 40)
            answerValuePer = 40;
        //Debug.LogWarning(answerValuePer);

        if (randVal < answerValuePer)
        {
            keywordBalloon = GenerateAnswerKeywordBalloon();
            //Debug.LogWarning("Á¤´äÅ°¿öµå!");
        }
        else
        {
            keywordBalloon = GenerateRandomKeywordBalloon();
            //Debug.LogWarning("·£´ýÅ°¿öµå!");
        }

        float size = Camera.main.orthographicSize;
        float offset = 0.8f;
        float minX = -size / 2 + offset;
        float maxX =  size / 2 - offset;

        float randX = Random.Range(minX, maxX);

        // ½Ã°£ÀÌ Áö³²¿¡ µû¶ó Ç³¼± ¼Óµµ°¡ »¡¶óÁü
        float addSpeed = ((puzzleOriginTimer - puzzleTimer) / 20) * 0.15f;
        addSpeed = Random.Range(addSpeed / 2, addSpeed * 1.5f) + 0.5f;
        keywordBalloon.speed += addSpeed;
        if (keywordBalloon.speed <= 0)
            keywordBalloon.speed = 0.5f;
        keywordBalloon.gameObject.transform.position = new Vector3(randX, -size - 1, 0);
    }
    KeywordBalloon GenerateRandomKeywordBalloon()
    {
        //Debug.LogWarning("·£´ý Å°¿öµå Ç³¼± »ý»ê!");
        // ·£´ý ÄðÅ¸ÀÓ ¸¶´Ù ·£´ý Ç³¼± »ý»ê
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

        // ÇöÀç ´ä¿¡ ´ëÇÑ Å°¿öµå Ç³¼± »ý»ê
        if (answerBalloon.Count < 1)
        {
            // ¸¸¾à ÇöÀç Á¸ÀçÇÏ´Â Á¤´ä Ç³¼±ÀÌ ¾ø´Ù¸é...
            // ·£´ýÀ¸·Î Á¤´ä Å°¿öµå Áß »ý»ê
            //int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
            //KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();

            // ÀÌ°Ô ¿À·ù¿´´ø ÀÌÀ¯... nonSenseQuizList[curQuizIndex].answerStr.Length ¸¦ »ç¿ëÇß¾î¾ß Çß´Âµ¥ nonSenseQuizList.Count¸¦ ½á¹ö·È´ÙÀ×...
            //while (true)
            //{
            //    int randAnswerKeyword = Random.Range(0, nonSenseQuizList[curQuizIndex].answerStr.Length);
            //    char keyword = nonSenseQuizList[curQuizIndex].answerStr[randAnswerKeyword];
            //    keywordBalloon.keyword = keyword;
            //    if(!answerResult[randAnswerKeyword])
            //    {
            //        break;
            //    }
            //}

            int randIdx = Random.Range(0, nonSenseQuizList[curQuizIndex].answerStr.Length);
            for(int i =0; i < nonSenseQuizList[curQuizIndex].answerStr.Length; i++)
            {
                int randAnswerKeyword = i + randIdx;
                if (randAnswerKeyword >= nonSenseQuizList[curQuizIndex].answerStr.Length)
                {
                    randAnswerKeyword -= nonSenseQuizList[curQuizIndex].answerStr.Length;
                }

                if (!answerResult[randAnswerKeyword])
                {
                    int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
                    KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();

                    char keyword = nonSenseQuizList[curQuizIndex].answerStr[randAnswerKeyword];
                    keywordBalloon.keyword = keyword;
                    answerBalloon.Add(keywordBalloon.gameObject);
                    return keywordBalloon;
                }

                // Á¤´ä ¸ÂÃß°í ´ÙÀ½ ÄûÁî·Î ³Ñ¾î°¡´Â ¼ø°£¿¡ ÇãÁ¡ÀÌ ÀÖÀ½
                if (i == nonSenseQuizList[curQuizIndex].answerStr.Length - 1)
                {
                    Debug.LogWarning("Çæ ¸øÃ£À½...");
                    //char keyword = nonSenseQuizList[curQuizIndex].answerStr[randAnswerKeyword];
                    //keywordBalloon.keyword = keyword;
                }
            }

            //answerBalloon.Add(keywordBalloon.gameObject);
            //Debug.LogWarning("¾ø¾î¼­ Á¤´ä Å°¿öµå »õ·Î »ý»ê!");
            return GenerateRandomKeywordBalloon();
        }
        else
        {
            // ±âÁ¸¿¡ »ý»êÇÑ ÀÌ·ÂÀÌ ÀÖ´Ù¸é
            for(int i =0; i < nonSenseQuizList[curQuizIndex].answerStr.Length; i++)
            {
                char keyword = nonSenseQuizList[curQuizIndex].answerStr[i];

                // ÇöÀç ÇØ´ç Å°¿öµå°¡ Á¤´äÃ³¸® µÇ¾ú´ÂÁö È®ÀÎ
                if(answerResult[i])
                {
                    // ÀÌ¹Ì Á¤´ä Ã³¸®µÈ Å°¿öµå¶ó¸é...
                    //Debug.LogWarning("ÀÌ¹Ì Á¤´ä Ã³¸®µÈ Å°¿öµå!");
                    continue;
                }
                else
                {
                    bool isExist = false;
                    // ÀÌ¹Ì »ý»êµÇ¾î ÀÖ´Â Ç³¼±ÀÎÁö °Ë»ç
                    for(int j =0; j < answerBalloon.Count; j++)
                    {
                        if(answerBalloon[j] == null)
                        {
                            continue;
                        }

                        string keywordStr = answerBalloon[j].GetComponentInChildren<TextMeshProUGUI>().text;
                        if(keywordStr == keyword.ToString())
                        {
                            // ÀÌ¹Ì »ý»êµÇ¾î ÀÖ´Â Ç³¼±ÀÌ¶ó¸é...
                            //Debug.LogWarning("ÀÌ¹Ì Á¸ÀçÇÏ´Â Á¤´ä Å°¿öµå!");
                            isExist = true;
                            break;
                        }
                    }

                    if(isExist == false)
                    { 
                        int randBalloon = Random.Range(0, keywordBalloonPrefab.Length);
                        KeywordBalloon keywordBalloon = Instantiate(keywordBalloonPrefab[randBalloon]).GetComponent<KeywordBalloon>();
                        keywordBalloon.keyword = keyword;
                        //Debug.LogWarning("ÇöÀç ¾ø´Â Á¤´äÅ°¿öµå »õ·Î »ý»ê!");
                        answerBalloon.Add(keywordBalloon.gameObject);
                        return keywordBalloon;
                    }
                }
            }
        }

        // »ý»êÇÒ Á¤´ä Å°¿öµå°¡ ¾ø´Ù¸é ·£´ý Å°¿öµå »ý»ê
        //Debug.LogWarning("·£´ý Å°¿öµå Ç³¼± »ý»ê!");
        return GenerateRandomKeywordBalloon();
    }
    // Ç³¼±À» ÅÍ¶ß¸®¸é Á¤´ä Ã¼Å©
    // Á¤´äÀÌ¸é ±â·ÏÇÏ°í ÇØ´ç Å°¿öµå´Â ´õ ÀÌ»ó »ý»êx
    // ¾ÆÁ÷ ´ä¾ÈÀ¸·Î Ã¼Å©µÇÁö ¾ÊÀº ÇöÀç Å°¿öµå°¡ Á¸Àç ÇÏÁö ¾ÊÀ¸¸é »ý»ê
    char GetKeyword()
    {
        int randKeyword = Random.Range(0, allKeyword.Length);
        if (string.IsNullOrEmpty(allKeyword[randKeyword].ToString()) || string.IsNullOrWhiteSpace(allKeyword[randKeyword].ToString()))
            return GetKeyword();
        else
            return allKeyword[randKeyword];
    }
    void DisplayQuiz()
    {
        if (!nextQuiz)
            return;

        //Debug.Log("´ÙÀ½¹®Á¦!!");

        puzzleText.text = nonSenseQuizList[curQuizIndex].quizStr;
        answerKeywordList.Clear();
        // ±âÁ¸ Å°¿öµå ´ä¾È ¸ðµÎ »èÁ¦
        int childCount = answerPanelTr.childCount;
        for (int i =0; i < childCount; i++)
        {
            Destroy(answerPanelTr.GetChild(i).gameObject);
        }

        for (int i = 0; i < nonSenseQuizList[curQuizIndex].answerStr.Length; i++)
        {
            GameObject answerKeyword = Instantiate(answerKeywordPrefab, answerPanelTr);
            TextMeshProUGUI keywordText = answerKeyword.GetComponentInChildren<TextMeshProUGUI>();
            keywordText.text = nonSenseQuizList[curQuizIndex].answerStr[i].ToString();
            keywordText.gameObject.SetActive(false);
            answerKeywordList.Add(keywordText);

            if(nonSenseQuizList[curQuizIndex].answerStr.Length > 6 && nonSenseQuizList[curQuizIndex].answerStr.Length < 9)
            {
                answerKeyword.GetComponent<RectTransform>().sizeDelta = new Vector2(85f, 85f);
                keywordText.fontSize = 75;
            }
        }
        answerResult = new bool[answerKeywordList.Count];
        nextQuiz = false;
    }
    void PuzzleInit()
    {
        puzzleQuizPanel.SetActive(false);
        guidePanel.SetActive(true);
        timerText.gameObject.SetActive(true);
        timer = 4;
        quizState = QuizState.Ready;
        earnScore = 0;
        earnHeart = 0;
        earnScore = 0;
        earnExp = 0;
        puzzleTimer = puzzleOriginTimer;
    }
    void PuzzleStartTimer()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if(timerText.text != ((int)timer).ToString())
            {
                SoundManager.instance.PlaySFXSound(SFX.timerChallenge);
                timerText.text = ((int)timer).ToString();
            }
        }
        else
        {
            // ¾ÆÁ÷ ½ÃÀÛÇÏÁö ¾ÊÀº »óÅÂ¶ó¸é...
            if(quizState == QuizState.Ready)
            {
                SoundManager.instance.PlaySFXSound(SFX.challengeStart);
                // Å¸ÀÌ¸Ó ÅØ½ºÆ® ²ô±â
                timerText.gameObject.SetActive(false);
                // °¡ÀÌµå ÅØ½ºÆ® ²ô±â
                guidePanel.SetActive(false);
                // ÄûÁî Ä¥ÆÇ ÄÑ±â
                puzzleQuizPanel.SetActive(true);
                // ÄûÁî ½ÃÀÛÇÏ±â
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
    void StartQuiz() // 3ÃÊ Å¸ÀÌ¸Ó ³¡³ª¸é ÄûÁî ½ÃÀÛÇÏ±â
    {
        ShuffleQuiz();
        quizState  = QuizState.Playing;
        earnHeart  = 0;
        earnTalent = 0;
        earnScore  = 0;
        earnExp    = 0;

        NextQuiz();
        // ÇÃ·¹ÀÌ¾î ¾É±â
        StartCoroutine(FindObjectOfType<PlayerController>().AvatarMode(false));
    }
    void NextQuiz()
    {
        nextQuiz = true;

        if (curQuizIndex < nonSenseQuizList.Count - 1)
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
    } // ÄûÁî¸¦ Ç® ¼ö ÀÖ´Â ½Ã°£ Å¸ÀÌ¸Ó(¸¸·áµÇ¸é Á¾·á)
    void TimeOver() // ÄûÁî¸¦ Çª´Â ½Ã°£ÀÌ ¿À¹öµÇ¸é È£Ãâ
    {
        AllExplosion();
        EndGame(); // ÄûÁî ³¡³»±â
    }
    void ShuffleQuiz() // ÄûÁî ¼ÅÇÃ -> 3ÃÊ Å¸ÀÌ¸Ó ³¡³ª°í StartQuiz()¿¡¼­ È£Ãâ
    {
        for(int i =0; i < nonSenseQuizList.Count; i++)
        {
            int rand = Random.Range(0, nonSenseQuizList.Count);
            NonSenseQuiz temp       = nonSenseQuizList[rand];
            nonSenseQuizList[rand]  = nonSenseQuizList[i];
            nonSenseQuizList[i]     = temp;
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
    void EndGame() // °ÔÀÓ ³¡³»±â
    {
        // Á¤»ê
        AllExplosion();
        quizState = QuizState.End;
        puzzleTimer = 0;
        // ¸ÂÀº ÄûÁî ¼ö¿¡ ºñ·ÊÇØ¼­ ¹öÇÁ ÁÖ±â
        if(GlobalValue.userData.isNonsense == false)
        {
            float effect = correctCount * 0.1f;
            int chance = 3;
            // ¸ÂÀº ÄûÁî ¼ö * 10% ¸¸Å­ ÄûÁî 3È¸µ¿¾È Áõ°¡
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
    void SetNonseQuizList()
    {
        NonSenseQuiz node = new NonSenseQuiz();
        node.quizStr = "ÃÊÀÎÁ¾ÀÌ ¾ø´Â °ÍÀ» µÎ±ÛÀÚ·Î?";
        node.answerStr = "³ëº§";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿©¼ºÀÇ ÀÌ¸§À¸·Î µÈ ¼º°æÀº ÃÑ 3±Ç ÀÔ´Ï´Ù. " +
            "¿¡½º´õ, ·í±â ±×¸®°í ...";
        node.answerStr = "¹Î¼÷ÀÌ";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿¹¼ö´Ô²²¼­ Á¦ÀÚ°¡ ÇØ¿À½Å ººÀ½¹äÀ» µå½Ã°í ¸ÀÀÌ ¾ø¾î¼­ ¸»¾¸ÇÏ¼Ì½À´Ï´Ù. " +
            "\"ÀÌ°Å...";
        node.answerStr = "´©°¡ººÀ½";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ºÎºÎ°¡ ÇÔ²² µî»êÇÏ¸é?";
        node.answerStr = "˜P";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿¡½º´õ, ¿¡½º¶ó, ¿¡½º°ÖÀÌ ¸ð¿© °á¼ºÇÑ °É±×·ìÀº?";
        node.answerStr = "Æ®¸®ÇÃ¿¡½º";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¹Ý¼º¹®À» ¿µ¾î·Î ÇÏ¸é?";
        node.answerStr = "±Û·Î¹ú";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "Á×Àº ¾Æ¸óµå¸¦ ¹¹¶ó°í ÇÒ±î?";
        node.answerStr = "´ÙÀÌ¾Æ¸óµå";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÏº»ÀÎÀÌ Ä«·¹¸¦ ¸Ô°í ÇÏ´Â ¸»Àº?";
        node.answerStr = "¿ÍÄ«·¹¸¶½Ãµû";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "»ç¶÷ÀÌ Á×Áö ¾Ê´Â »ê¸ÆÀº?";
        node.answerStr = "¾Èµ¥½º»ê¸Æ";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿¹¼ú°¡°¡ Å¸´Â ¹ö½º´Â?";
        node.answerStr = "Äµ¹ö½º";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÚµ¿Â÷°¡ ³î¶ó¸é?";
        node.answerStr = "Ä«³î¶óÀ¯";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "9¸í¸¸ Å» ¼ö ÀÖ´Â º¸Æ®´Â?";
        node.answerStr = "±¸¸íº¸Æ®";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "Á¶¼±½Ã´ë¿¡ ÅÂ¾î³­ ¹Ù¿ïÀº ¹¹¶ó°í ºÎ¸£¸é ÁÁÀ»±î?";
        node.answerStr = "»ç¶Ç¹Ù¿ï";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¼Ò°¡ °ø À§¿¡ ¿Ã¶ó°¡¸é?";
        node.answerStr = "¼Û";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¾ËÆÄºªÀÌ ÀÌ»Ú¸é?";
        node.answerStr = "ÀÌ¿¹»ÚÁö";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿À·¡µÈ ´ß´Ù¸®´Â?";
        node.answerStr = "±¸´Ú´Ù¸®";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¾öÃ» ¼¾ ¾Æºü¸¦ ¹¹¶ó°í ÇÒ±î?";
        node.answerStr = "ºÎ°¡¼¼";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "1ºÎÅÍ 8±îÁöÀÇ ¼ýÀÚ¸¦ ³×±ÛÀÚ·Î?";
        node.answerStr = "¿µ±¸¾ø´Ù";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "±è¹äÀÌ °æÂû¼­¿¡ °£ ÀÌÀ¯´Â?";
        node.answerStr = "Âü±â¸§ÀÌ°í¼ÒÇØ¼­";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "´ÙÀÌÇÏµå¸¦ ÇÑ±Û·Î ÇÏ¸é?";
        node.answerStr = "»çÈÄ°æÁ÷";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¾ÆÀÌ½ºÅ©¸²ÀÌ Á×À¸¸é?";
        node.answerStr = "´ÙÀÌÇÏµå";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿ìÁÖ´Â ¾îµð¿¡ ÀÖÀ»±î?";
        node.answerStr = "½£¿¡ÀÖÀ¸";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "°ø±â¸¸ ¸¶¼Åµµ »ìÀÌ Âî´Â °ÍÀº?";
        node.answerStr = "Ç³¼±";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "´ÙÀ­ÀÇ ¾Æ¹öÁö´Â ¸î ¼¼ÀÏ±î?";
        node.answerStr = "ÀÌ¼¼";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "µû¶æÇÑ ¿ìÀ¯´Â?";
        node.answerStr = "¿ÂÀ¯";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "½Ã·ÂÀÌ ÁÁÀº »ç½¿Àº?";
        node.answerStr = "±Â¾ÆÀÌµð¾î";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "°íÄ¡±â Èûµç ÁýÀº?";
        node.answerStr = "°íÁý";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÌ»èÀÌ °¡Àå ÁÁ¾ÆÇÏ´Â À½½ÄÀº?";
        node.answerStr = "Åä½ºÆ®";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¼º°æ¿¡¼­ Á¦ÀÏ ¸¶Áö¸·À¸·Î ÀÏ¾î³­ »ç¶÷Àº?";
        node.answerStr = "À¯´Ù";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÇÒ¸Ó´Ï, ÇÒ¾Æ¹öÁö¸¦ ²ø¾î´ç±â´Â ÀÚ¼®Àº?";
        node.answerStr = "³ë¾àÀÚ¼®";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¼Ò¹®ÀÚ c¸¦ ¼¼±ÛÀÚ·Î?";
        node.answerStr = "¾Æ°¡¾¾";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¾Æ¹«µµ ¸ð¸£´Â ÆÄÆ¼´Â?";
        node.answerStr = "¾Æ¸ð¸£ÆÄÆ¼";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÔ¾úÀ» ¶§ ºÎµå·¯¿î ¿ÊÀ» ¿µ¾î·Î ÇÏ¸é?";
        node.answerStr = "¼ÒÇÁÆ®¿þ¾î";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "»ç¼­¸¦ °Å²Ù·Î µÚÁýÀ¸¸é?";
        node.answerStr = "¿ª»ç¼­";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÇÁ¶û½º °æÂûÀÌ ½É¹®ÇÒ ¶§ ¾²´Â ¸»Àº?";
        node.answerStr = "ºÒ¾î";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "²Ç²Ç ¾ð ¿À¸®¸¦ µÎ ±ÛÀÚ·Î ÇÏ¸é?";
        node.answerStr = "¾ð´ö";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¿À¸®°¡ ¾ÈÀüº§Æ®¸¦ ¸á ¶§ ºÎÅ¹ÇÏ´Â ¸»Àº?";
        node.answerStr = "²Ë";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÏ½Ä´ç¿¡¼­ °í¹ÎÇÏ´Â ¼Õ´Ô¿¡°Ô °¡°ÔÁÖÀÎÀÌ ÇÏ´Â ¸»Àº?";
        node.answerStr = "»ç¹«¶óÀÌ";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "Ä¿ÇÇ¿¡ ¼³ÅÁÀ» ´©°¡ ³Ö¾úÀ»±î?";
        node.answerStr = "¿£Á©ÀÌ³Ê¾²";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "Æ÷ºê½º´Â ´©±¸ÀÇ µþÀÏ±î?";
        node.answerStr = "¼±Á¤";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ºñ ¿À´Â ³¯ ½î´Â È°Àº?";
        node.answerStr = "·¹ÀÎº¸¿ì";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¸ÔÀ» ¼ö ÀÖ´Â ÃÑÀº?";
        node.answerStr = "»þÀÎ¸Ó½ºÄÏ";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¾Æ¸§´Ù¿î ¼Ò¸¦ µÎ ±ÛÀÚ·Î?";
        node.answerStr = "¹Ì¼Ò";

        node = new NonSenseQuiz();
        node.quizStr = "¾ç ¿·¿¡ ¿ÕÀÌ ÀÖÀ¸¸é?";
        node.answerStr = "¿ì¿ÕÁÂ¿Õ";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "³ôÀº °÷¿¡¼­ ¾Ö¸¦ ³ºÀ¸¸é?";
        node.answerStr = "ÇÏÀÌ¿¡³ª";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ÀÍÈù ¹äÀ» ¼¼ ±ÛÀÚ·Î?";
        node.answerStr = "¹ÙºñÅ´";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "¸Ô´Â µ¿¾È ¹æ±¸¸¦ ²î¸é ¾ÈµÇ´Â À½½ÄÀº?";
        node.answerStr = "µ·±î½º";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "10´ë¿¡ Àü¹®°¡°¡ µÈ »ç¶÷À» ¿µ¾î·Î?";
        node.answerStr = "ÇÁ·ÎÆ¾";
        nonSenseQuizList.Add(node);

        node = new NonSenseQuiz();
        node.quizStr = "ºÎÀÚ°¡ ÀÇ·ù¸ÅÀå¿¡ °¡¼­ ÇÏ´Â ¸»Àº?";
        node.answerStr = "¿Ã¸¶ÀÌÆ¼";

        node = new NonSenseQuiz();
        node.quizStr = "¼Ò°¡ ¸Ô´Â ¹°Àº?";
        node.answerStr = "¿ì¹°";

        node = new NonSenseQuiz();
        node.quizStr = "°­·ÂÇÑ Ç®À» ¿µ¾î·Î?";
        node.answerStr = "ÆÄ¿öÇ®";

        node = new NonSenseQuiz();
        node.quizStr = "¸ÅÀÏ Ä«·¹¸¸ Ã£´Â Á÷¾÷Àº?";
        node.answerStr = "Ä«·¹ÀÌ¼­";

        node = new NonSenseQuiz();
        node.quizStr = "¼º°æ¿¡ ¼ÕÀÌ ¼¼ °³ÀÎ »ç¶÷Àº?";
        node.answerStr = "»ï¼Õ";

        node = new NonSenseQuiz();
        node.quizStr = "ÆÈÀ» »ç¿ëÇØ ¾Ö±³¸¦ ºÎ¸®¸é?";
        node.answerStr = "ÆÈ·ÎÀ×";

        node = new NonSenseQuiz();
        node.quizStr = "¼Õ¼ö Á¦ÀÛÇÑ ÃÑÀº?";
        node.answerStr = "¼Õ¼ö°Ç";

        node = new NonSenseQuiz();
        node.quizStr = "3¿ù¿¡ ¼ö¼úÀ» ¸¹ÀÌ ÇÏ´Â ÀÌÀ¯´Â?";
        node.answerStr = "¸¶Ãë";

        node = new NonSenseQuiz();
        node.quizStr = "¿·Áý ÁÖ¹ÎÀÌ ¸ÅÀÏ ÀÔ´Â ¿ÊÀº?";
        node.answerStr = "³×ÀÌ¹öÈÄµå";

        node = new NonSenseQuiz();
        node.quizStr = "±³È¸°¡ À§±â¿¡ Ã³ÇÏ¸é?";
        node.answerStr = "ÀÀ±ÞÃ³Ä¡";

        node = new NonSenseQuiz();
        node.quizStr = "±³È¸¿¡ µé¾î¿Ã ¼ö ¾ø´Â ¹ú·¹´Â?";
        node.answerStr = "¹«´ç¹ú·¹";

        node = new NonSenseQuiz();
        node.quizStr = "ÇÁ¶û½º¿¡ »ç´Â °í¾çÀÌ°¡ ³»´Â ¼Ò¸®´Â?";
        node.answerStr = "³ªÆú·¹¿Ë";

        node = new NonSenseQuiz();
        node.quizStr = "µ¶Àç¸¦ ´Ù¸¥ ¸»·Î?";
        node.answerStr = "³ªÈ¦·ÎÁö¹è";

        node = new NonSenseQuiz();
        node.quizStr = "¿À´Ã ÀÌÅ»¸®¾ÆÀÇ ³¯¾¾´Â ¾î¶³ °Í °°¾Æ? :)";
        node.answerStr = "½ÀÇÏ°Ô¶ì";


        nonSenseQuizList.Add(node);
        Debug.LogWarning(nonSenseQuizList.Count);
    }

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
            Debug.LogWarning("½ÇÆÐ2");
            StartCoroutine(IRequestUpdateMissionResult());
        }
    }

    //string allKeyword = "°¡³ª´Ù¶ó";
    string allKeyword = "°¡°¢°£°¥°¨°©°ª°«°¬°­°°°±°³°´°µ°¶°¸°¹°»°Å°Æ°Ç°É°Ë" +
        "               °Ì°Í°Ï°Ñ°Ò°Ô°Ú°Ü°ß°æ°è°í°î°ï°ð°ñ°ò°õ°ö°÷°ø" +
        "               °ú°ü±¤±¦±«±³±¸±¹±º±»±¼±½±¾±À±Á±Â±Ã" +
        "               ±Ë±Í±Ó±Ô±Õ±Ö±×±Ø±Ù±Û±Ü±Ý±Þ±à±â±ã±ä±æ±è±é±ê±í±î±ï±ð±ñ±ò±ô±õ±ø" +
        "               ±ú±û²¢²¨²­²¸²¿²À²Á²Ä²Ç²É" +
        "               ²Ï²Ð²Ò²Ù²Ú²Û²Ü²Þ²ó²ô" +
        "               ³¡³¢³ª³«³¬³­³¯³²³³³·³º³»³¿³Á³Ã³È³É³Ê³Í" +
        "               ³Î³Ð³Ò³Õ³Ö³×³á³â³ë³ì³í³î³ð³ó³ô³õ³ú" +
        "               ´©´«´Á´Ä´Ë" +
        "               ´Ù´Ü´Þ´ß´ã´ç´ë´õ´ú´ý´þ" +
        "               µ¢µ£µ¤µ¥µµµ¶µ·µ¹µ¾µ¿µÎ" +
        "               µÕµÚµÞµåµæµçµéµðµûµüµýµþ" +
        "               ¶§¶¯¶±¶³¶Ç¶Ê¶Ë" +
        "               ¶×¶Ù¶ß¶ì¶ò¶ó¶õ¶ö·¡" +
        "               ·¯·³·¹·»·¼·½·Ê·Î·Ï·Ð·Ò·Ô" +
        "               ·Ú·á·ç·ê·ù·û¸£¸¦" +
        "               ¸®¸°¸²¸³¸¶¸·¸¸¸¹¸º¸»¸¾¸¿¸À¸Á¸Â¸Ã¸Å¸Ó" +
        "               ¸Ú¸Û¸é¸ê¸í¸î¸ð¸ñ¸ò¸ö¸ø¸ù¹¦" +
        "               ¹«¹¬¹®¹¯¹°¹¹¹Â¹Ç¹Ì¹Î¹Ð¹Ò¹Ø" +
        "               ¹Ù¹Ú¹Û¹Ý¹ã¹ä¹æ¹ç¹è¹ì¹ò¹ö¹ø¹ú¹ü¹ý¹þº¢º£º¥º¦º§" +
        "               º­º¯º°º±º²º¸º¹ººº»º¼º½º¿ºÀºÎºÏºÐºÒºÓº×ºØ" +
        "               ºäºêºñºòºóºöºùºúºûºü»£»§»©" +
        "               »´»½»À»Â»Ç»Í»Ï»Ð»Ñ»Ô»×»Ø»Ú" +
        "               »Ý»ß»ç»è»é»ê»ì»î»ï»ð»ò»ó»õ»ù»ý»þ¼­¼®" +
        "               ¼±¼³¼¶¼·¼º¼¼¼À¼Á¼Â¼Å¼Ò¼Ó¼Ô¼Õ¼Ö¼Ø¼Ù¼Ú¼Û¼Ü" +
        "               ¼â¼è¼î¼ö¼÷¼ø¼ù¼ú¼û¼ý¼þ½¡½£½¤½¬½®½°" +
        "               ½²½´½º½»½¼½½½Ã½Ä½Å½Ç½É½Ê½Ì½Î½Ï½Ò½Ö½Ø" +
        "               ½á½ä½î¾¤¾¥¾¦¾²" +
        "               ¾µ¾¾¾¿¾Æ¾Ç¾È¾É¾Ë¾Í¾Ï¾Ð¾Ò¾Ö¾×¾Ù¾ß" +
        "               ¾å¾ç¾î¾ï¾ð¾ó¾ö¾û¾þ¿¡¿©¿¬¿­¿°¿±" +
        "               ¿µ¿·¿¹¿¾¿À¿Á¿Â¿Ã¿È¿Ê¿Í¿Õ¿Ö¿Ü¿Þ¿ä" +
        "               ¿ë¿ì¿í¿î¿ï¿ô¿ö¿ø¿ùÀ§À©À­À¯À°À±À²" +
        "               À¸À¹ÀºÀ»À½ÀÀÀÇÀÌÀÍÀÎÀÏÀÐÀÓÀÔÀÖÀÙÀÚÀÛÀÜÀßÀáÀâÀãÀå" +
        "               ÀçÀðÀ÷ÀúÀûÀüÀýÀþÁ¡Á¢Á¤Á¦Á®Á¶" +
        "               Á¹Á¾ÁÂÁËÁÒÁÖÁ×ÁØÁÙÁàÁã" +
        "               ÁêÁîÁñÁóÁõÁöÁ÷ÁøÁûÁüÁýÂ¡Â¥Â¦Â«Â°Â¹" +
        "               Â¼ÂÉÂÞÂåÂéÂê" +
        "               ÂîÂõÂ÷ÂøÂùÂüÃ¢Ã¤Ã­Ã³ÃµÃ¶Ã¹Ã»Ã¼" +
        "               ÃÄÃÊÃÖÃßÃàÃáÃãÃæ" +
        "               Ã÷ÃøÃþÄ¡Ä¢Ä¥Ä§Ä«Ä­Ä®Ä¯Ä³" +
        "               Ä¿ÄÅÄÉÄÑÄÚÄáÄâÄèÄìÄí" +
        "               ÄûÄüÄýÅ©Å«Å¯Å°Å¸Å¹ÅºÅ»Å½" +
        "               ÅÁÅÂÅÍÅÎÅ×ÅäÅèÅëÅð" +
        "               ÅõÆ¢Æ©Æ®Æ°Æ´Æ·Æ¼" +
        "               ÆÃÆÄÆÅÆÇÆÈÆÎÆÏÆÐÆØÆÛÆãÆäÆíÆò" +
        "               ÆóÆ÷ÆøÆþÇ¥ÇªÇ²Ç³ÇÁ" +
        "               ÇÇÇÌÇÎÇÏÇÐÇÑÇÒÇÔÇÕÇØÇÞÇàÇãÇäÇåÇæÇìÇï" +
        "               ÇôÇýÈ£È¤È¥È«È­È¯È²È¶È¸È½È¾È¿ÈÄ" +
        "               ÈÆÈÖÈÞÈäÈåÈëÈïÈðÈñÈò" +
        "               È÷ÈùÈúÈû";
}