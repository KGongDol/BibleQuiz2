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
        quizIntroScript = new string[] { "이번껀 나만 믿으라구!", "오! 익숙한 리듬인데?", "와썹!"};

        considerScript = new string[] { "흠...", "생각중...", "음...", "끄적끄적...", "이건...", "이렇게 해서...", "암 띵킹..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "노옵!", "절었다...", "이런~", "박자가 틀렸어", "아니야...", "앗 실수"};
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "요!", "역시!", "캐치!", "이거다!", "오?!", "유후~!", "히야!", "찾았다고 베이비!", "예아~", "좋았어!", "완벽한 리듬!" }; // 소거 성공
                                                                                                                   // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "후후", "이지 베이베", "가보자!", "자신 있다고~", "레츠 고~!", "암 뤠디!" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "그루브가 부족해", "오우 뭔가 아쉬운걸", "약간 엇박인걸" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "리듬이 이끄는 대로~", "찍는닷!!", "운에 맡겨보자구~" };         // 찍을 때
                                                                                                                  // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "이건 너무 이지, 답은 여기 있지", "이게 바로 Perfect", "그게 바로 진리지~", "나는 만점~ 모든게 다 만점~" };        // 맞췄을 때
                                                                                                                                        // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "오우 언럭키...", "아까웠다고~", "오우 오우 아쉬운걸?"};
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "넌 너무 멋져~", "머리부터 발 끝까지 완벽해", "멋있어", "예쓰 예쓰!!" };
        successScript = new string[] { "쏘 이지", "수고했다고 친구~", "나이스!", "쏘 스웩~", "친구 꽤 힙한걸?" };
        failScript = new string[] { "어려워?", "힙하지 않았어...", "힘내라고 친구!", "다음엔 힙하게 가보자" };

        hellowScript = new string[] { "왓썹 맨!", "헤이 브로!", "Hi, Guy~!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] {    "다음 경연의 우승은 내꺼!", 
                                        "Yo! 가사에 쓸 말이 너무 많아", 
                                        "Yo! 아임 플로우 머신 Yeah", 
                                        "우리 모두 리듬에 몸을 맡겨~",
                                        "책은 마음의 양식, 말씀은 영혼의 양식~",
                                        "두 손 모아 기도~ thank you, Lord",
                                        "더 높은 시련에 도전! 더 많은 보상을 얻어!",
                                        "성장시켜 우리를, 이끌어내 능력을",
                                        "No Pain, No Gain~",
                                        "의문은 죽이는 것! 영은 살리는 것!"};
                  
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