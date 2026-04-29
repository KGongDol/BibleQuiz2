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

        /*
        // 구버전
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        erasureFailScript = new string[] { "이런!", "앗 실수!", "고민이네.", "어려워.", "헷갈려.", "막힌다.", "으으", "안풀려~" };
        erasureSuccessScript = new string[] { "마치 딸기맛!", "쫄깃~", "오!", "재밌어!", "하나만 더", "할만한걸?", "좋은걸?", "이 느낌!", "역시" };
        confidenceScript = new string[] { "정답은", "확실해", "이거야", "이게 내 킥이야!" };
        uncertainScript = new string[] { "애매해", "맞을까?", "불안한데", "바꿀까?" };
        randomScript = new string[] { "모르겠어", "운에 맡길게", "제발!" };
        correctScript = new string[] { "쉬웠지?", "재밌었어", "좋았어", "할만한데?", "파이팅!", "이븐하게 구워졌어" };
        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!", "타버렸어..." };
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
                                     "어려운 퀴즈를 풀수록 더 많은 보상을 얻을 수 있대!" };
        */

        considerScript = new string[] { "반죽 중...", "레시피를 떠올려보면...", "이건 무슨 맛이지?", "오븐에 넣기 전에 생각해봐야지~", "흐음, 어떤 재료가 맞을까?" };
        erasureFailScript = new string[] { "오버쿡됐어!", "반죽이 풀렸어!", "재료가 틀렸나봐.", "이건 실패작이야...", "앗, 설탕을 너무 넣었나?" };
        erasureSuccessScript = new string[] { "딱 맞게 구워졌는데?", "이 냄새 맞아!", "맛있는 느낌!", "레시피가 맞았어!", "오, 이거잖아~!" };
        confidenceScript = new string[] { "이게 정답이야~!", "확실해! 제빵사 촉이야!", "오늘의 시그니처 답!", "무조건 이거!", "내 오감이 이쪽이야~" };
        uncertainScript = new string[] { "살짝 덜 구워진 느낌...", "재료가 맞는 건지...", "이거 맞을까? 모르겠어~", "반반인 것 같은데?", "불안하게 익은 것 같아..." };
        randomScript = new string[] { "에라이~ 찍는다!", "운에 맡길게~!", "오늘은 직감 오징어~!", "하나님 도와주세요!", "제발 이거이기를~!" };

        correctScript = new string[] { "쉬웠지?", "재밌었어", "좋았어", "이븐하게 구워졌어", "파이팅!" };
        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "타버렸어..." };

        perfectScript = new string[] { "와~ 축하해!", "환상적인 맛!", "나도 기쁜걸!", "완벽했어!", "최고의 맛!" };
        successScript = new string[] { "잘했어", "수고했어", "이거지~", "자, 부드러운 빵이야!" };
        failScript = new string[] { "미안해!", "아쉬웠어", "힘내", "기운내", "오버쿡이야...", "빵이 다 탔네..." };

        hellowScript = new string[] { "어서와!", "안녕?", "오늘도 잘 부탁해!" };

        // 일상 대사
        dailyScript = new string[] {
            "오늘도 빵 굽는 하루야! 사랑을 담아서~",
            "만나가 기름에 튀긴 과자 맛이었대! 어떤 맛일까, 진짜 궁금해!",
            "사람이 떡으로만 살 수 없다고 했지만... 내 빵은 좀 다르지 않을까? 히히",
            "오병이어의 기적이 제일 설레. 내 빵으로도 그런 기적이!",
            "크로와상은 몇 번을 접어야 맛있을까. 108번이라는 게 있어!",
            "빵에 기도를 담으면 더 맛있어지는 것 같아. 진심으로 하는 말이야.",
            "실패한 빵이 가끔 더 맛있게 느껴질 때가 있어. 하나님도 그러시지 않을까?",
            "새 레시피 고안중이야! 이름은... '은혜 머핀'? 히히",
            "아차, 오늘 반죽에 소금을 안 넣었어! 달기만 한 건 안 돼. 균형이 있어야지.",
            "빵은 기다림이야. 발효되고 구워지는 동안 기다릴 줄 알아야 해.",
            "우리도 마찬가지야. 하나님이 빚고 계신 중이라고 생각해.",
            "도전레벨이 높을수록 더 맛있는 빵처럼 더 큰 보상이 있어!",
            "친구의 레벨을 올리면 더 잘 도와준대! 나도 레벨 올려줄 거지?",
            "테마 꾸미는 거 너무 설레~ 교실을 빵집처럼 꾸미고 싶어!",
            "오늘도 같이 퀴즈 풀어보자~! 갓 구운 에너지 나눠줄게~"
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
