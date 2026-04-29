using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Beat : FriendController
{
    void Start()
    {
        InitScript();
        base.Start();
    }

    void Update()
    {
        base.Update();
    }

    void InitScript()
    {
        // 퀴즈 시작
        startScript = new string[] { "Yo! 시작해 볼까!", "가보자구!", "커먼요!", "레츠 비트!!" };

        // 각 퀴즈 시작시
        quizIntroScript = new string[] { "이번껀 나만 믿으라구!", "오! 익숙한 리듬인데?", "와썹!" };

        /*
        // 구버전
        considerScript = new string[] { "흠...", "생각중...", "음...", "끄적끄적...", "이건...", "이렇게 해서...", "암 띵킹..." };
        erasureFailScript = new string[] { "노옵!", "절었다...", "이런~", "박자가 틀렸어", "아니야...", "앗 실수"};
        erasureSuccessScript = new string[] { "요!", "역시!", "캐치!", "이거다!", "오?!", "유후~!", "히야!", "찾았다고 베이비!", "예아~", "좋았어!", "완벽한 리듬!" };
        confidenceScript = new string[] { "후후", "이지 베이베", "가보자!", "자신 있다고~", "레츠 고~!", "암 뤠디!" };
        uncertainScript = new string[] { "그루브가 부족해", "오우 뭔가 아쉬운걸", "약간 엇박인걸" };
        randomScript = new string[] { "리듬이 이끄는 대로~", "찍는닷!!", "운에 맡겨보자구~" };
        correctScript = new string[] { "이건 너무 이지, 답은 여기 있지", "이게 바로 Perfect", "그게 바로 진리지~", "나는 만점~ 모든게 다 만점~" };
        incorrectScript = new string[] { "오우 언럭키...", "아까웠다고~", "오우 오우 아쉬운걸?"};
        dailyScript = new string[] { "다음 경연의 우승은 내꺼!", "Yo! 가사에 쓸 말이 너무 많아",
                                     "Yo! 아임 플로우 머신 Yeah", "우리 모두 리듬에 몸을 맡겨~",
                                     "책은 마음의 양식, 말씀은 영혼의 양식~", "두 손 모아 기도~ thank you, Lord",
                                     "더 높은 시련에 도전! 더 많은 보상을 얻어!", "성장시켜 우리를, 이끌어내 능력을",
                                     "No Pain, No Gain~", "의문은 죽이는 것! 영은 살리는 것!"};
        */

        considerScript = new string[] { "비트 찾는 중~", "암 띵킹...", "라임이 안 맞아...", "리듬 타는 중~", "플로우 계산중..." };
        erasureFailScript = new string[] { "박자가 어긋났어.", "노옵~", "미스 비트...", "리듬 손실.", "틀린 음이야." };
        erasureSuccessScript = new string[] { "유후~ 이거잖아!", "베이비 이게 리듬이지!", "히야~ 찾았어!", "캐치 했어!", "예아~ 좋은데?" };
        confidenceScript = new string[] { "암 레디. 이 답이야.", "이건 내 파트. 무조건 맞아.", "비트처럼 확실해.", "정답은 요기~ 레츠 고!", "플로우가 이쪽이야. 확신해." };
        uncertainScript = new string[] { "그루브가 살짝 부족한데...", "약간 엇박인 느낌이야.", "100%는 아니야. 근데 가보자.", "오우. 좀 불안한걸?", "맞는 것 같긴 한데... 음." };
        randomScript = new string[] { "리듬이 이끄는 대로~", "이거일 것 같아. 아마도.", "찍는다! 제발 맞아줘!", "운도 실력이라고 했어.", "모르겠다. 신께 맡길게!" };

        correctScript = new string[] { "이건 너무 이지, 답은 여기 있지", "이게 바로 Perfect", "그게 바로 진리지~", "나는 만점~ 모든게 다 만점~" };
        incorrectScript = new string[] { "오우 언럭키...", "아까웠다고~", "오우 오우 아쉬운걸?", "다음엔 꼭 맞춰줄게.", "리듬이 흔들렸어." };

        perfectScript = new string[] { "넌 너무 멋져~", "머리부터 발끝까지 완벽해", "예쓰 예쓰!!" };
        successScript = new string[] { "쏘 이지", "수고했다고 친구~", "나이스!", "친구 꽤 힙한걸?" };
        failScript = new string[] { "힙하지 않았어...", "힘내라고 친구!", "다음엔 힙하게 가보자" };

        hellowScript = new string[] { "왓썹 맨!", "헤이 브로!", "Hi, Guy~!" };

        // 일상 대사
        dailyScript = new string[] {
            "오늘 새 가사를 썼는데, 제목이 '창세기 랩소디'야. Yo!",
            "말씀이 내 가사의 원천이야. 성경이 없었으면 쓸 말이 없었을걸?",
            "라임을 맞추다 보면 어느새 진심이 나와. 하나님도 그렇게 나를 쓰시는 거 아닐까?",
            "No Pain, No Gain~ 이건 잠언에도 있는 이야기야.",
            "내 랩에서 제일 중요한 건 메시지야. 비트보다 가사가 먼저지.",
            "나 요즘 시편을 래핑해보고 있어. 다윗은 진짜 리릭 갓이야.",
            "Yo! 골리앗은 컸지만 다윗의 믿음은 더 컸지. 그게 레알 피지컬이야.",
            "사람들이 힙합은 세속적이라고 해. 근데 복음이야말로 가장 핫한 메시지 아냐?",
            "두 손 들고 예배하는 거, 나한테는 그게 진짜 콘서트야.",
            "아직 무대에 서본 적은 없지만, 언젠간 꼭 크리스천 공연을 열거야.",
            "연습도 연습이지만, 기도하고 나서 쓴 가사가 제일 잘 써져.",
            "Repeat after me: 말씀은 내 발의 등, 내 길의 빛!",
            "실력도 좋아야 하지만 태도가 더 중요해. 그게 진짜 스웩이지.",
            "비트만 잘 타는 게 아니라 삶도 리듬 있게 살고 싶어.",
            "오늘도 한 소절 더~ 포기하면 플로우가 끊기는 법이야."
        };
                  
        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "Romans!! Sixteen! Nineteen! Says!!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "나는 달려가네 높은 벽을 향해", "눈 앞에 서 있는 골리앗을 향해" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "외로운 내 영혼의 영원한 친구 되신 분", "주님 광대하심을 난 영원히 찬양할 뿐" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "별 하나에 추억과 별 하나에 사랑과", "별 하나에 시와 별 하나의 어머니" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "악인의 길을 쫓지 않는~ 죄인의 길에 서지 않는~", "오만한 자리에 앉지 않는~ 너는 복 있는 사람!" };
        interactScriptList.Add(tempStr);
    }
}