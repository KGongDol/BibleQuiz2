using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hyemin : FriendController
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
        startScript = new string[] { "시작해 볼까?", "우리 함께 힘내봐!", "파이팅!"};
        quizIntroScript = new string[] { "알 거 같은데?", "앗? 나 자신있어", "왠지 익숙한 문제" };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런!", "앗 실수!", "고민이네.", "어려워.", "헷갈려.", "막힌다.", "으으", "안풀려~" };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "마치 딸기맛!", "쫄깃~", "오!", "재밌어!", "하나만 더", "할만한걸?", "좋은걸?", "이 느낌!", "역시" }; // 소거 성공
                                                                                                          // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은", "확실해", "이거야", "이게 내 킥이야!" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "애매해", "맞을까?", "불안한데", "바꿀까?" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "모르겠어", "운에 맡길게", "제발!" }; // 찍을 때
                                                                        // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "쉬웠지?", "재밌었어", "좋았어", "할만한데?", "파이팅!", "이븐하게 구워졌어" };        // 맞췄을 때
                                                                        // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!", "타버렸어..." };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "와~ 축하해!", "환상적인 맛!", "나도 기쁜걸!", "완벽했어!", "최고의 맛!" };
        successScript = new string[] { "잘했어", "수고했어", "이거지~", "자, 부드러운 빵이야!" };
        failScript = new string[] { "미안해!", "아쉬웠어", "힘내", "기운내", "오버쿡이야...", "빵이 다 탔네..." };

        hellowScript = new string[] { "어서와!", "안녕?", "오늘도 잘 부탁해!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "새로운 빵을 고안중이야!",
                                     "빵 속에 뭘 넣을까? 잼? 크림?",
                                     "만나는 기름에 튀긴 과자 맛이었대!\n어떤 맛일지 궁금하지 않아?",
                                     "사람이 떡으로만 살 수는 없는 법!\n내 빵은 어때?",
                                     "나는 제빵사야! 맛있는 빵을 만들지!",
                                     "내 빵으로 사람들을 행복하게 할거야!",
                                     "네 꿈은 뭐야?",
                                     "아차! 빵에 밀가루를 안넣었네~",
                                     "그거 알아? 친구의 레벨을 올릴 수 있다는 사실!",
                                     "친구의 레벨을 올리면 퀴즈를 잘 풀게 되거나\n특수능력을 사용할 수 있게 된대!",
                                     "도전레벨은 몇까지 있을까... 궁금하지 않아?",
                                     "테마 레벨을 올리면 교실을 이쁘게 꾸밀 수 있대!",
                                     "어려운 퀴즈를 풀수록 더 많은 보상을 얻을 수 있대!"
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "오! 반가워~ 갓 구운 빵 냄새가 솔솔 나지?!", "지금 막 37번째 시그니처 크로와상 완성!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "뭐? 왜 이렇게 많이 굽냐고?", "연습도 연습이고... 먹으려고~ 히히", "빵은... 사랑이니까!!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "앗 잠깐!!", "(쿵!) …으아악!!! 밀가루 폭발!!!", "괘, 괜찮아~! 원래 빵집은 약간의 모험이 필요한 법이지~" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "근데 말야… 가끔 빵 반죽한 다음에…", "(소근소근) … 내가 반죽이랑 얘기해~", "‘오늘도 쫄깃하게 잘 부탁해~’ 하고 말이야! 헤헤" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "너도 먹어볼래?", "내 빵을 먹으면 기운이 UP! 기분도 UP!", "단, 한 입 먹으면... 빠져든다구?!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "어이쿠 시간이 벌써~!", "오븐에 남은 마늘빵들이 날 기다리고 있어!!", "빵이 식기 전에 또 놀러와~ 약속!" };
        interactScriptList.Add(tempStr);

        tempStr = new string[] {"두둥~ 오늘도 빵 굽는 하루 시작~!","…어라? 오늘 빵 주문이 왜 이렇게 많지?!"};
        interactScriptList.Add(tempStr);
        tempStr = new string[] {"이 정도 양으론 부족할 텐데… 흐음…", "잠깐! 오병이어의 기적, 기억나지 않아?!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] {"그때 예수님이 물고기 두 마리랑 보리떡 다섯 개로…","수많은 사람들을 배불리 먹이셨잖아!","그, 그런 기적… 오늘 내 빵에서도 일어나라~!!! 얍!!!"};
        interactScriptList.Add(tempStr);
        tempStr = new string[] {"(오븐 속을 빤히…) …어?! 진짜 늘어난 것 같은데?!", "…는 착각인가? ㅎㅎ;; 뭐 어때~ 열심히 구우면 되지!!"};
        interactScriptList.Add(tempStr);
        tempStr = new string[] {"중요한 건 마음이야~ 사랑을 듬뿍 담으면…", "작은 빵 한 조각도 큰 기쁨이 된다구~"};
        interactScriptList.Add(tempStr);
        tempStr = new string[] {"자자~ 방금 구운 빵 받아가세요~!","오늘도 모두 배부르고 행복한 하루 되길~!","…혹시 또 기적이 일어날지도? 히히!"};
        interactScriptList.Add(tempStr);
    }
}
