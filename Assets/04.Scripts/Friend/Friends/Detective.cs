using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Detective : FriendController
{
    // Start is called before the first frame update
    void Start()
    {
        InitScript();
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();

    }

    void InitScript()
    {
        startScript = new string[] { "시작해 볼까요?", "침착하게 가보죠." };
        quizIntroScript = new string[] { "오 제 전문분야군요.", "이건 자신있어요.", "이건 제가 집도하죠." };
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        // 퀴즈 푸는 동안 추임새
        // (흠..., 생각중..., 음..., 끄적끄적..., 떠올려..., 이건..., 이렇게 해서..., 계산중..., 기억이 날 듯 말 듯, 심오해...)

        erasureFailScript = new string[] { "이런", "앗 실수", "고민되네요.", "어렵군요.", "헷갈리는군요.", "막히네요." };
        // 소거 실패
        // (어렵네, 헷갈려, 고민되네, 애매해, 으..., 모르겠어, 막히는걸, 기억 안 나, 까먹었어, 앗 실수, 어떡하지?)

        erasureSuccessScript = new string[] { "알 것 같군요.", "호오 재밌네요.", "어렵지 않군요.", "쉽네요.", "할만하군요.", "좋군요.", "역시 그렇군요." }; // 소거 성공
                                                                                                                          // (이건가?, 오?!, 왠지 알 것 같아, 역시!, 찾았다!, 할만해, 훗, 확실해, 어쩌면?, 오호라~, 이런 깊은 뜻이?, )

        confidenceScript = new string[] { "훗", "제 정답은요.", "확신합니다.", "이거에요.", "어서 확인해보죠." };
        // 확실한 정답을 외칠때
        // (무조건 이거다!, 정답은!!, 이건 바로, 자신 있어, 무조건 맞는다!, 확실해!, 역시 정답은!)

        uncertainScript = new string[] { "확실하진 않아요.", "쉽진 않았어요.", "험난했어요.", "애매하네요.", "실수가 있었던거 같아요.", "부디 맞기를..." };
        // 불확실한 정답을 외칠때
        // (자신 없는데, 애매한데, 아마도..., 확실하진 않아, 맞는거 같은데..., 이거 같은데..., 바꿀까?, 확률은 반반, 시간이 살짝 부족해... ) 

        randomScript = new string[] { "흠 모르겠네요.", "선택지가 너무 많네요.", "이젠 운에 맡겨야죠.", "기적을 바라야겠네요." }; // 찍을 때
                                                                                                  // (에라 모르겠다!, 제발!!, 찍는다!, 운에 맡긴다!, 시간이 많이 부족하네, 모르겠어, )

        correctScript = new string[] { "쉽네요.", "하하 어떤가요?", "무난했네요.", "훗 재밌네요.", "다음문제도 풀어볼까요?" };        // 맞췄을 때
                                                                                                         // (아싸, 쉽네, 이거지!, 역시 나야, 재밌어, 좋았어, 할만한데?, 운이 좋았어, 아는 문제였어, 식은 죽 먹기였어, )

        incorrectScript = new string[] { "실수했네요.", "이런 아까웠어요.", "이럴 수가...", "아쉽군요.", "다음에 만회할게요.", "방심했어요.", "자만했네요." };
        // 틀렸을 때
        // (아깝다, 다음엔 꼭, 아쉬워, 이런, 운이 없었어, 어려웠어, 처음 보는 문제였어, 원통하다, 분하다, 절치부심 하자 )

        perfectScript = new string[] { "축하해요.", "슬기로운 분이군요.", "완전 나이스했어요." };
        successScript = new string[] { "고생했어요.", "역시 당신이군요.", "좋았습니다.", "다음번도 힘내봐요." };
        failScript = new string[] { "섭섭한데요.", "도움이 못되어 미안합니다.", "괜찮아요?", "실패는 성장의 밑거름이죠." };

        hellowScript = new string[] { "어서오세요~ ^^", "어서와요~", "반가워요~", "어제는 잘 잤어요?" };         // 유저 접속시 대사

        // 일상 대사
        dailyScript = new string[] { 
                                      };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] {  };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { };
        interactScriptList.Add(tempStr);
        tempStr = new string[] {  };
        interactScriptList.Add(tempStr);
        tempStr = new string[] {  };
        interactScriptList.Add(tempStr);
        tempStr = new string[] {  };
        interactScriptList.Add(tempStr);
    }
}
