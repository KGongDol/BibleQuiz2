using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Issac : FriendController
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
        startScript = new string[] { "자네, 준비됐나?", "재밌겠구먼.", "자, 다들 집중하시게", "좋은 연구가 되겠구먼." };
        quizIntroScript = new string[] { "내 연구분야구먼.", "나만 따라오게." };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠...", "오호..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런", "실수", "난관일세.", "난제다..." };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "호오?", "흥미롭구먼.", "재밌구먼.", "심오하구먼.", "새로운 사실!"}; // 소거 성공
                                                                                                                         // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은.", "유레카!", "확실하네.", "이걸세.", "결론은" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "불안요소가 존재해.", "성과가 부족하네.", "완벽하지 않네.", "만족스런 답은 아닐세" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "변수가 너무 많구먼.", "위험한 시도일세.", "이런 문제가 있다니..." }; // 찍을 때
                                                                 // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "참 쉽죠?", "재밌구먼.", "당연한 걸세.", "자네 이게 어렵나?" };        // 맞췄을 때
                                                                                                     // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "새로운걸 배웠네.", "좀 더 연구해야겠네.", "반성해야겠구먼." };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "학계에서 난리가 나겠군요.", "자네 내 조수가 되어보지 않겠나?", "꼭 우리 대학원에...", "축하하네. A+ 일세" };
        successScript = new string[] { "성공적인 연구였네.", "훌륭한 과제구먼.", "자, 다음 과제는...", "자네 A를 주지." };
        failScript = new string[] { "발전의 여지가 있겠구먼.", "다음 학기에 또 보세.", "C+ 일세. 재수강하시게나." };

        hellowScript = new string[] { "어서오게.", "자네 별 일 없었나?", "반갑네.", "안녕하신가?" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "언젠간 로봇 조수가 생겼으면 좋겠구먼 홀홀.",
                                     "F = MA...",
                                     "요즘 인공지능의 발전이 심상치 않구먼.",
                                     "과학기술의 발전도 좋지만, 우리의 성숙함도 따라가야할텐데...",
                                     "자네 우리 연구실에 오지 않겠나?",
                                     "요즘 쓰고 있는 논문이 있는데. 오늘 아침에 논문에 커피를 쏟아버렸지 뭐야. 홀홀",
                                     "조수들이 콤퓨타좀 쓰라고 혼내더구먼. 디지탈은 역시 쉽지 않아. 홀홀",
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "자네 초전도체라고 들어봤나?", "저항이 0에 가까운 꿈의 물질이지." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "시간과 거리를 곱하면 이동거리가 나오지.", "무엇이든 시간을 들여 노력하면 멀리갈 수 있다는 얘길세." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "세상은 마치 거대한 기계와도 같지.", "나는 그 기계의 아주 작은 톱니바퀴일 뿐일세.", "부품은 고장나거나 제 역할을 하지 못하면 교체되기 마련이지만", "신께서는 항상 나를 고쳐쓰시지..." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "아주 가끔은 노력이 우릴 배신한 것처럼 보일 때도 있네.", "하지만 분명히 성장하고 있음을 잊지말게.", "성장은 마치 동물들의 탈피와도 같네." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "나도 연구를 하다보면 매 일 벽에 부딪히는 느낌일세.", "산 넘어 산이라고 하지않나?", "하지만 그런 산이 있기에 삶이 즐거운 것일세." };
        interactScriptList.Add(tempStr);
    }
}
