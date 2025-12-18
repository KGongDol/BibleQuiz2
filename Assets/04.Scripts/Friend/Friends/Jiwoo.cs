using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jiwoo : FriendController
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
        startScript = new string[] { "충성!", "힘내십시오!", "파이팅 입니다!" };
        quizIntroScript = new string[] { "제가 해보겠습니다!", "맡겨주십시오!" };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런!", "앗 실수", "어렵군요.", "헷갈립니다.", "막힙니다.", "으으", "애매해"};
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "이건가?", "왠지 알 것 같아", "오?!", "재밌어!", "하나만 더", "할만한걸?", "좋은걸?", "이 느낌!", "역시!", "확실해", "어쩌면?", "오호라~", "이런 깊은 뜻이?" }; // 소거 성공
                                                                                                                                                                  // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "정답은", "확실합니다!", "이겁니다!", "이건 바로", "자신 있습니다!", "역시 정답은!" };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "애매한데", "확실하진 않아", "불안한데", "바꿀까?", "아마도...", "맞는거 같은데...", "확률 반반", "이거 같은데...", "시간이 살짝 부족해..." };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "제발!!", "찍겠습니다!" }; // 찍을 때
                                                                                      // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] {  "쉬웠습니다!", "좋았어", "할만한데?", "이거지!", "운이 좋았습니다.", "식은 죽 먹기였어" };        // 맞췄을 때
                                                                                                                            // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수!", "죄송합니다!", "앗 이런!", "아쉽다!", "방심했다!", "아깝다.", "다음엔 꼭!", "아쉽군요", "운이 없었습니다." };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "축하드립니다!!", "훌륭합니다!", "완벽했습니다!", "최고십니다!" };
        successScript = new string[] { "잘하셨습니다!", "수고하셨습니다!"};
        failScript = new string[] { "송구합니다!", "아까웠습니다!", "힘내십시오!", "기운내십시오!" };

        hellowScript = new string[] { "안녕하십니까!", "별 일 없으셨습니까!", "충성!", "어젠 편히 주무셨습니까!" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { "충성! 저는 군인입니다. 나라를 지키기 위해 최선을 다하고 있습니다!",
                                    "어제는 당직근무를 서느라 밤을 샜ㅅ... Zzz",
                                    "제 소속 말씀이십니까? 훗 그건 기밀입니다.",
                                    "하루 빨리 전쟁 없는 세상이 됐으면 좋겠군요.",
                                    "휴가는 모든 군인들의 소망이죠!",
                                    "근무중 이상무!",
                                    "군인은 전투력 못지 않게 정신력도 중요합니다!",
                                    "군인은 언제나 품행을 단정히 해야합니다. 그것 또한 군인의 멋이죠.",
                                    "옷장의 친구탭에서 책상을 추가하실 수 있습니다!",
                                    "지나가는 하트 풍선을 터치하면 하트를 얻을 수 있다고 합니다!"
                                   };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "사람들이 자주 물어봅니다. 왜 군인을 직업으로 선택했냐고..." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "저는 어렸을 때부터 군인을 동경했습니다.", "그리고 무엇보다 나라를 사랑하죠!" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "일이 힘들진 않냐고요?", "세상에 쉬운 일은 없지만 직업마다 각자의 고충은 있다고 생각합니다." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "훈련도 물론 힘들지만...", "외진 곳에서 따분하게 생활하는 것과 가족과 떨어져 지내는거?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "하지만 저는 역시 새벽에 일어나 근무 서는게 가장 힘들군요." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "그래도 추운날 근무 끝나고 먹는 컵라면은 최고죠! 크... 왕따봉!!" };
        interactScriptList.Add(tempStr);
    }
}
