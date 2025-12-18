using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minji : FriendController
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

        hellowScript = new string[] { "안녕!", "어서와~ ㅎㅎ", "별 일 없었어? ^^", "오늘은 어땠어?", "좋은 하루야." };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "저기, 지금 뭐하고 있어?",
                                    "막히는거 있으면 내가 도와줄까?",
                                    "오늘은 뭐할 계획이야?",
                                    "송아는 마라탕을 그렇게 좋아하더라. 난 잘 못먹겠던데.",
                                    "미안! 내가 좀 수다쟁이지?",
                                    "가끔 정답이 의심되면 나를 봐줘!",
                                    "뭐? 오늘 김치볶음밥을 만들었다구? 당근 햄은 넣었지?"
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "좋아하는 친구가 있어?", "엣헴 나에게 불어보시라!", "내가 바로 연애박사라네~" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "연애강의 챕터 원!!", "상대방을 부담스럽지 않게 할 것!", "처음부터 좋아하는 티를 내면 안 돼!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "연애강의 챕터 투!!", "상대방의 관심사에 대해 이야기를 할 것!", "대화 중에 어색한 공기가 돌면 안되겠지?", "상대방에 대한 리액션은 필수!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "연애강의 챕터 쓰리!!", "상대방에게 항상 환한 미소를 지을 것!", "아니 그렇게 음흉한 미소 말고!!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "아이고 벌써부터 걱정되네.", "그렇게 해서 연애할 수 있겠어?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "나부터 잘하라고?", "뭐? 내가 재우를 좋아한다구?", "누... 누가 그래!!", "으으... 정말~" };
        interactScriptList.Add(tempStr);
    }
}
