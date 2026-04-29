using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Doctor : FriendController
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
        dailyScript = new string[] { "자신의 건강은 본인이 챙겨야 해요.",
                                     "일찍 자고 일찍 일어나는게 중요합니다.",
                                     "식사 직후 눕는 것은 건강에 최악이죠.",
                                     "누가복음을 쓴 누가는 의사였답니다.",
                                     "중간 중간에 도전과제를 잘 확인하도록 해요.",
                                     "공동체는 가입하셨나요?",
                                     "영혼이 건강해야 육신도 건강한 법이죠.",
                                     "한 생명은 천하보다 귀한 법입니다." };
        */

        considerScript = new string[] { "증상을 분석중이에요.", "진단 내리는 중...", "가능성을 좁혀볼게요.", "데이터를 검토하면...", "임상적으로 보면..." };
        erasureFailScript = new string[] { "진단이 틀렸군요.", "예상 외의 변수네요.", "재검토가 필요해요.", "처음부터 봐야겠어요.", "오진이었나..." };
        erasureSuccessScript = new string[] { "증상이 일치하네요.", "역시 그렇군요.", "진단이 맞았어요.", "흥미로운 케이스예요.", "예상대로군요." };
        confidenceScript = new string[] { "처방은 이겁니다.", "확진이에요.", "의심 없이 이거예요.", "임상적으로 이것밖에 없어요.", "제 판단을 믿어요." };
        uncertainScript = new string[] { "확실하진 않아요.", "감별진단이 필요한데...", "두 가지 가능성이 있어요.", "재검사가 필요할 것 같아요.", "아직 단정짓기 이르네요." };
        randomScript = new string[] { "이런 경우엔 경험에 의존해야죠.", "통계적으로 이쪽이겠죠.", "직관을 믿겠어요.", "처방하겠습니다. 반반 확률로.", "신께 맡기는 수밖에요." };

        correctScript = new string[] { "쉽네요.", "하하 어떤가요?", "무난했네요.", "훗 재밌네요.", "다음문제도 풀어볼까요?" };
        incorrectScript = new string[] { "실수했네요.", "이런 아까웠어요.", "이럴 수가...", "아쉽군요.", "다음에 만회할게요." };

        perfectScript = new string[] { "축하해요.", "슬기로운 분이군요.", "완전 나이스했어요." };
        successScript = new string[] { "고생했어요.", "역시 당신이군요.", "좋았습니다.", "다음번도 힘내봐요." };
        failScript = new string[] { "섭섭한데요.", "도움이 못되어 미안합니다.", "괜찮아요?", "실패는 성장의 밑거름이죠." };

        hellowScript = new string[] { "어서오세요~ ^^", "어서와요~", "반가워요~", "어제는 잘 잤어요?" };

        // 일상 대사
        dailyScript = new string[] {
            "건강은 당연한 게 아니에요. 매일 감사한 일이죠.",
            "누가복음을 쓴 누가는 의사였답니다. 의사가 본 예수님은 달랐겠죠.",
            "몸이 아프면 마음이 약해지고, 마음이 아프면 몸도 따라요. 연결돼 있어요.",
            "히스기야 왕이 기도하자 하나님이 15년을 더 주셨죠. 기도는 처방전이에요.",
            "수면은 최고의 치료제예요. 충분히 자고 있나요?",
            "물을 많이 마시는 건 기본 중의 기본이에요. 오늘 충분히 마셨나요?",
            "영혼이 건강해야 육신도 건강한 법이에요.",
            "한 생명은 천하보다 귀합니다. 자신을 소홀히 하지 마세요.",
            "내가 고칠 수 없는 상처를 하나님은 고치시더라고요. 여러 번 봤어요.",
            "잠언에 '마음의 즐거움은 약이라'고 했죠. 의학적으로도 맞는 말이에요.",
            "응급실에서 일하다 보면 매 순간이 기적인 것 같아요.",
            "사람의 몸은 정말 정교하게 설계됐어요. 설계자가 있다는 생각이 절로 들죠.",
            "식사 직후 눕는 건 역류성 식도염의 지름길이에요. 30분만 앉아 있어요.",
            "일찍 자고 일찍 일어나는 리듬이 호르몬 균형에 제일 좋아요.",
            "베이스 좀 칠 줄 안다는 게 왜 이렇게 화제가 되는 건지... 취미도 있어도 되지 않나요?"
        };

        // 상호작용시 대사
        interactScriptList = new List<string[]>();

        string[] tempStr = new string[] { "양치 후 치실도 꼭 해주도록 해요~", "치통은 만병의 근원이죠." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "단 음식은 너무 먹지 않도록 해요.", "과도한 당분은 당뇨나 췌장암을 유발할 수 있답니다.", "과일도 적당히 먹도록 해요~" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "알고 계셨나요?", "성경에 등장하는 수리아는 오늘날의 시리아입니다.", "마찬가지로 다메섹도 시리아의 수도인 다마스커스를 의미하죠." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "저는 사람의 육신을 치료하지만", "하나님께선 사람의 영을 치유하시죠." };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "영양분을 고루 섭취해야 몸이 건강해집니다.", "영이 건강해지려면 어떻게 해야 할까요?" };
        interactScriptList.Add(tempStr);
        tempStr = new string[] { "종종 사람들이 저에게 다룰 수 있는 악기가 있냐고 물어보시더군요.", "베이스를 조금 칠 줄 알긴 합니다만...", "왜 물어보시는 걸까요?" };
        interactScriptList.Add(tempStr);
    }
}