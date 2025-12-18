using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheolwoo : FriendController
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
        startScript = new string[] { "...", "흠흠"};
        quizIntroScript = new string[] { "음?", "좋아...", "흐흐", "큭큭" };

        considerScript = new string[] { "...", "음..."};
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "..."};
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "..." }; // 소거 성공
                                                                                                                   // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "훗", "킥킥", "히히히", "이거야", "확실해", "쉽구만" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "이런", "실수다...", "애매한데", "쩝...", "맞을까...?" };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "칫... 모르겠어", "찍는다." };         // 찍을 때
                                                                                                                  // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "쉽군." , "하하 이거야", "후훗", "좋군", "어때?" };        // 맞췄을 때
                                                                                                                                        // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "쳇", "자존심 상하네", "이럴 수가" };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "축하해.", "좋았다. 친구", "해냈구나."};
        successScript = new string[] { "도움이 됐으려나", "역시", "나이스", "... 훗" };
        failScript = new string[] { "아까웠어.", "미안하다.", "힘내자.", "괜찮아?" };

        hellowScript = new string[] { "오랜만...", "왔나..." };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "어떻게 다가가야 하지...",
                                     "크흠 흠... 안녕?",
                                     "이런 나도 친구를 만들 수 있을까...",
                                     "성막엔 하나님의 여러 메시지가 담겨있어.",
                                     "가끔씩 지나가는 하트는 놓치지 말고 모으도록 해.",
                                     "4문제 이상 틀리면 도전 레벨이 감소하니 조심해.",
                                     "만나는 무슨 맛일까?",
                                     "높은 도전레벨은 점수뿐 아니라 더 많은 달란트나 경험치도 얻을 수 있으니 높은 도전레벨을 달성하는게 좋아.",
                                     "친구들을 새로 배치하려면 책상이 필요해. 책상은 성장페이지에서 구매할 수 있어.",
                                     "공동체는 여러 보너스를 제공하니 꼭 가입하도록 해.",
                                     "그거 알아? 친구의 레벨을 올릴 수 있다는 사실."};

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "친구를 만드는 방법 첫번째...", "웃으며 인사하기.", "연습해 볼까...?", "아, 안녕? 크큭..." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "민수기는 숫자들이라는 의미를 지니고 있지. 큭큭.", "영어로는 Numbers", "그래서 민수기에는 인구수를 측정하는 내용이 여러번 등장한다." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "과거 이스라엘 백성들이 사용했던 길이 단위가 뭔지 알아?", "바로 규빗이야.", "한 규빗은 약 45cm 정도 된다." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "매년 성경통독을 결심하던 사람들이 레위기, 민수기, 신명기에서 포기하더라.", "여기가 가장 재밌는 부분인데 말이야. 크큭." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "성막의 입구가 왜 동쪽에 있는지 아나?", "동쪽은 해가 뜨는 방향이다.", "이것은 하나님의 영광과 예수 그리스도의 소망을 의미하지." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "레위기엔 이스라엘 백성들이 속죄의 제사를 드리는 모습이 나온다.", "이것을 보면 속죄가 얼마나 어렵고 힘든 일인지 알 수 있지." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "친구를 만드는 방법 두번째...", "관심사 공유하기.", "우리 함께 레위기를 묵상해볼까...?" };
        interactScriptList.Add(tempStr);
    }
}
