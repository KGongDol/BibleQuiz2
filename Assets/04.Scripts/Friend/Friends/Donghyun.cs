using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Donghyun : FriendController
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
        startScript = new string[] { "시작해보자~", "해볼까.", "힘내삼~", "파이팅~" };
        quizIntroScript = new string[] { "이거 아는 문젠데?", "나 이거 앎.", "기억에 있음." };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런~", "실수~", "고민~", "어렵네~", "헷갈리네~", "막히네~" };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "알 것 같아~", "재밌네~","쉽네~", "할만함~", "좋은데?", "역시~" }; // 소거 성공
                                                                                                                          // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은~", "답은 이거임~", "이거야~" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "확실하지 않아~", "맞을까?", "이건가?", "불안한데~", "애매해~" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "모르겠음~", "찍어야지~", "운을 시험해볼까~" }; // 찍을 때
                                                                                                  // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "쉽다 쉬워~", "재밌었어~", "좋았어~", "무난했지~?" };        // 맞췄을 때
                                                                                                         // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수했어~", "아까웠네~", "이런 이런~", "아쉽네~", "방심했어~" };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "축하해~", "나이스 나이스~"};
        successScript = new string[] { "고생했삼~", "할만했지?", "다음에도 잘해보자~" };
        failScript    = new string[] { "아쉬운데?", "아까웠음~", "실망하지마~", "그럴 수도 있는거지~" };

        hellowScript = new string[] { "어이~ 왔냐구~", "잘 지냈음?", "왔냐~", "왔음?", "어서오라구~" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "오늘 수업은 좀 지루하더라구~",
                                     "간식이 땡기는걸...",
                                     "교회 수련회만 가면 왠지 모르게 사도행전을 엄청 읽게 된단 말이지...",

                                     "최초의 해외 선교사가 사도바울이라는 사실 알고있었음?",

                                     "달란트가 남는다면 틈틈이 성장시켜 달라구~",
                                     "친구를 모집했다면 옷장에서 배치하는 걸 잊지 말라구~",
                                     "성장에서 교실을 업그레이드 하면 교실이 더 풍성해 보인다구!",
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "예수님이 오셨을 때 이스라엘은 로마에게 지배당하고 있었다구." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "성경에 등장하는 바리새인들은 형식을 중요시하는 율법주의자들을 의미한다구." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "그거아셈?","로마인들은 본래 라틴어를 사용했지만", "헬라어를 공용어로 했다구~" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "\"모든 길은 로마로 통한다.\" 라는 말이 있는 것처럼", "로마제국은 도로를 정비해 교통이 원활했다구~" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "헬레니즘 사상은 마케도니아의 알렉산더 대왕으로부터 유래됐다고 해.", "그는 아리스토텔레스의 제자이기도 하지." };
        interactScriptList.Add(tempStr);
    }
}
