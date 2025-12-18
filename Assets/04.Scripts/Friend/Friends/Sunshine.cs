using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sunshine : FriendController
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
        startScript = new string[] { "시작해 보자!", "우리 함께 힘내봐!", "파이팅!" };
        quizIntroScript = new string[] { "알 거 같은데?", "앗? 나 자신있어", "왠지 익숙한 문제" };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런!", "앗 실수", "고민되네.", "어려워.", "헷갈려.", "막힌다.", "으으", "애매해", "어떡하지?", "모르겠어.", "막히는걸.", "기억 안 나." };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "이건가?", "왠지 알 것 같아", "오?!", "재밌어!", "하나만 더", "할만한걸?", "좋은걸?", "이 느낌!", "역시!", "확실해", "어쩌면?", "오호라~", "이런 깊은 뜻이?" }; // 소거 성공
                                                                                                                                                                  // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은", "확실해", "이거야", "무조건 이거다!", "이건 바로", "자신 있어", "무조건 맞는다!", "역시 정답은!" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "애매한데", "확실하진 않아", "불안한데", "바꿀까?", "아마도...", "맞는거 같은데...", "확률 반반", "이거 같은데...", "시간이 살짝 부족해..." };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "모르겠어", "운에 맡길게", "제발!!", "에라 모르겠다!", "찍는닷!" }; // 찍을 때
                                                                                      // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "아싸", "쉽네", "좋았어", "할만한데?", "이거지!", "역시 나야!", "재밌어", "운이 좋았어", "식은 죽 먹기였어" };        // 맞췄을 때
                                                                                                                            // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!", "아깝다.", "다음엔 꼭!", "아쉬워", "운이 없었어" };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "정말 축하해!!", "훌륭한데??", "기쁜걸!!", "완벽했어!", "최고야!" };
        successScript = new string[] { "잘했어", "수고했어", "좋았어!", "도움이 됐어?" };
        failScript = new string[] { "미안!", "아쉬웠어", "힘내", "기운내" };

        hellowScript = new string[] { "어서와!", "안녕?", "반가워~", "보고 싶었어!", "별 일 없었지?", "오늘도 힘내보자!", "널 기다렸어!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "오늘 하루는 어땠어?",
                                     "항상 힘 내!",
                                     "매 일 너희들을 위해 기도하고 있어. 헤헤",
                                     "어려운 일이 있으면 서로 나누기!",
                                     "널 응원하고 있어!",
                                     "오늘도 고생했어!",
                                     "오늘 퀴즈도 함께 힘내서 풀어보자!",
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "안녕! 내 이름은 햇빛이야!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "어라? 너 좀 피곤해 보여~", "햇빛 충전이 필요한 건가?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "잠깐 여기 앉아봐~", "후우우~ 깊게 숨 쉬고, 햇살 가득한 기운을 느껴봐!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "응, 조금 나아졌어?", "사실 나도 가끔 기운이 빠질 때가 있는데…" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "그럴 땐 친구들이랑 웃으면서 이야기하면 금방 괜찮아져!", "너랑도 이렇게 이야기하니까 기분이 좋아~", "응, 그러니까 언제든지 나한테 와!", "햇살 같은 기운, 잔뜩 나눠줄게~!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "약속~ 다음엔 내가 먼저 찾아갈지도 몰라~ 히힛!", "오늘도 힘내자! 반짝반짝!" };
        interactScriptList.Add(tempStr);


    }
}
