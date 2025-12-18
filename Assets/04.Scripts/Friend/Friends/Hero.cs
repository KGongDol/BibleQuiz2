using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hero : FriendController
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
        startScript = new string[] { "어려울 땐 나를 믿으라구!", "어디 한 번 해볼까?", "할 수 있어!", "좋아, 가보는 거야!" };
        quizIntroScript = new string[] { "내가 도와줄게!", "내가 도움이 될거야!", "이건 할 수 있겠는걸?" };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런!", "실수했다!", "고민 돼...", "어렵네!", "헷갈려!", "막힌다!", "으으", "머리가 띵~" };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "오!", "재밌어!", "하나만 더!", "이 흐름이야!", "역시!", "이 느낌!", "술술~" }; // 소거 성공
                                                                                                  // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은 이거!", "짜잔!", "나만 믿어!", "느낌이 와!", "확실해!" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "으 애매해!", "맞을까?", "이건가?", "불안해!", "바꿀까?", "확률은 절반이야!" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "모르겠어!", "뭔가 미안!", "운에 맡기자!", "찍을게!!" }; // 찍을 때
                                                                       // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "쉬웠지?!", "재밌다!", "좋았어!", "자신감 상승!", "파이팅!" };        // 맞췄을 때
                                                                                     // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!" };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "와~ 축하해!", "환상적이야!", "나도 기쁜걸!", "완벽했어!" };
        successScript = new string[] { "잘했어!", "수고했어!", "이거지!", "앞으로도 힘내보자!" };
        failScript = new string[] { "미안해!", "내가 더 열심히 할게!", "힘내!", "기운내!", "다음엔 할 수 있어!", "희망을 잃지마!" };

        hellowScript = new string[] { "어서와!", "반가워!", "힘내자!", "가보자!", "하이!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "나는 10레벨이 되면 특수한 능력을 쓸 수 있어!",
                                                                         
                                     "다른 사람들에게 도움이 되고 싶어!",
                                     "영웅은 스스로를 낮추는거야!",
                                     "우리 이웃을 돕는 사람이 되자!",
                                     "오늘도 너를 위해 기도할게!",
                                     "예수님은 겸손의 왕이셔!",
                                     "하하! 난 주인공은 아니야!"
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "어려울 땐 나를 탭해봐!", "단 내가 10레벨이 되어야 해!", "한 번은 도움이 될 수 있어!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "크리스천은 다른 사람을 위해 살아가는 사람들이야!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "예수님께서 보이셨던 리더십은 모든 크리스천이 따라야할 덕목이지!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "모세는 백성들의 불평을 들어도", "항상 그들을 위해 기도했어!", "그는 정말 온유한 사람이야!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "뭐? 주인공은 항상 마지막에 등장하는 법이라구?", "내가 아는 주인공은 그러지 않았는걸?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "세상에 진짜 영웅은 많아!", "남들 눈에 띄지 않을 뿐이지!", "난 그들을 존경해!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "우리 모두의 히어로가 누구냐고?", "딱 한 분 있지!" };
        interactScriptList.Add(tempStr);
    }
}
