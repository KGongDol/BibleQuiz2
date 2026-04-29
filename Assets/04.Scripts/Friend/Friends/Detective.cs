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

        /*
        // 구버전
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        erasureFailScript = new string[] { "이런", "앗 실수", "고민되네요.", "어렵군요.", "헷갈리는군요.", "막히네요." };
        erasureSuccessScript = new string[] { "알 것 같군요.", "호오 재밌네요.", "어렵지 않군요.", "쉽네요.", "할만하군요.", "좋군요.", "역시 그렇군요." };
        confidenceScript = new string[] { "훗", "제 정답은요.", "확신합니다.", "이거에요.", "어서 확인해보죠." };
        uncertainScript = new string[] { "확실하진 않아요.", "쉽진 않았어요.", "험난했어요.", "애매하네요.", "실수가 있었던거 같아요.", "부디 맞기를..." };
        randomScript = new string[] { "흠 모르겠네요.", "선택지가 너무 많네요.", "이젠 운에 맡겨야죠.", "기적을 바라야겠네요." };
        correctScript = new string[] { "쉽네요.", "하하 어떤가요?", "무난했네요.", "훗 재밌네요.", "다음문제도 풀어볼까요?" };
        incorrectScript = new string[] { "실수했네요.", "이런 아까웠어요.", "이럴 수가...", "아쉽군요.", "다음에 만회할게요.", "방심했어요.", "자만했네요." };
        dailyScript = new string[] { };
        */

        considerScript = new string[] { "증거를 분석중입니다.", "논리적으로 접근하면...", "가능성을 좁히는 중...", "단서가 보이는군요.", "추리해볼게요." };
        erasureFailScript = new string[] { "오판이었군요.", "단서가 부족했어요.", "미끄러졌네요.", "방심했군요.", "논리에 허점이 있었어요." };
        erasureSuccessScript = new string[] { "패턴이 보입니다.", "이게 실마리군요.", "역시 그렇군요.", "흥미로운 단서네요.", "논리적 귀결이죠." };
        confidenceScript = new string[] { "범인은 이겁니다.", "결론이 나왔어요.", "모든 증거가 이쪽을 가리키네요.", "추리 완료.", "확신합니다." };
        uncertainScript = new string[] { "아직 증거가 부족해요.", "50/50이군요.", "오판일 수도 있어요.", "확신은 못하겠는데.", "조금 더 추리가 필요한데..." };
        randomScript = new string[] { "이쯤 되면 직관에 맡겨야죠.", "모든 가능성이 열려 있어요.", "찍겠습니다. 딱 한 번.", "기적을 바랄 수밖에요.", "이건 신의 영역이네요." };

        correctScript = new string[] { "쉽네요.", "하하 어떤가요?", "무난했네요.", "훗 재밌네요.", "다음문제도 풀어볼까요?" };
        incorrectScript = new string[] { "실수했네요.", "이런 아까웠어요.", "이럴 수가...", "아쉽군요.", "다음에 만회할게요." };

        perfectScript = new string[] { "축하해요.", "슬기로운 분이군요.", "완전 나이스했어요." };
        successScript = new string[] { "고생했어요.", "역시 당신이군요.", "좋았습니다.", "다음번도 힘내봐요." };
        failScript = new string[] { "섭섭한데요.", "도움이 못되어 미안합니다.", "괜찮아요?", "실패는 성장의 밑거름이죠." };

        hellowScript = new string[] { "어서오세요~ ^^", "어서와요~", "반가워요~", "어제는 잘 잤어요?" };

        // 일상 대사
        dailyScript = new string[] {
            "관찰이 전부입니다. 사람들은 너무 많은 것을 그냥 지나치죠.",
            "거짓말하는 사람은 반드시 단서를 남겨요.",
            "추리소설을 즐겨 읽어요. 성경도 어떻게 보면 추리의 연속이죠.",
            "욥기는 읽을수록 깊은 추리 소설 같아요. 반전이 있죠.",
            "솔로몬의 지혜는 증거 없이도 진실을 꿰뚫었죠. 그게 진짜 탐정이에요.",
            "사람의 말보다 표정에 진실이 있는 법이죠.",
            "요셉의 이야기는 반전이 많아요. 제가 제일 좋아하는 서사예요.",
            "침묵도 하나의 대답이에요.",
            "진실은 결국 드러나게 되어 있어요. 아무리 감춰도.",
            "다니엘서를 읽으면 용감함이란 무엇인지 알게 돼요.",
            "저는 새벽에 더 집중이 잘 돼요. 사건 파일 검토하기 딱이죠.",
            "단서는 작은 곳에 있어요. 큰 그림만 보다간 놓칩니다.",
            "십계명은 단순해 보이지만 놀랍도록 논리적인 규범이에요.",
            "기드온이 적은 수로 전쟁에서 이긴 건 탁월한 전략이었어요.",
            "사람을 의심하기 시작하면 끝이 없어요. 믿는 게 더 강한 힘이더라고요."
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
