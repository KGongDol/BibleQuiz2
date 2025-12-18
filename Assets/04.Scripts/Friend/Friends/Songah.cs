using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Songah : FriendController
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

        hellowScript = new string[] { "어서와!", "안녕?", "반가워~", "보고 싶었어!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "쫑긋쫑긋!",
                                     "민지도 마라탕을 좋아했으면 좋겠다.",
                                     "햇빛이가 뭘 좋아하냐구? 달달한 디저트!",
                                     "얘들아, 무슨 얘기중이야?",
                                     "다들 가지고 있는 달란트가 달라!",
                                     "너가 가진 달란트는 뭐야?",
                                     "철우는 도통 무슨 생각을 하는지 모르겠어.",
                                     "우주 말투는 처음에 어색했는데 이젠 오히려 은근 재밌다? 히히"
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();
        
        string[] tempStr = new string[] { "난 반 친구들의 관심사를 잘 알아!", "누가 궁금해?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "그거 알아?", "사실 재우랑 민지는 서로 좋아하는데", "둘만 그걸 몰라!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "영웅이는 항상 친구들을 도와줘!", "멋지지 않아?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "소문에 의하면...", "아이작 박사님 조수분들은 다들 눈가에 다크서클이 있대!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "어제 재밌는 TV 프로를 봤어!", "제목이... 현명한 의사생활?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "슬기쌤한테 다룰줄 아는 악기가 있으시냐고 물어봤더니", "벌써 20번째 들은 질문이래! 히히" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "혜민 언니가 구운 빵은 정말 맛있어!", "너도 한 번 먹어봐!" };
        interactScriptList.Add(tempStr);
    }
}
