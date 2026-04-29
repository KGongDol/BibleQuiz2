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

        /*
        // 구버전
        considerScript = new string[] { "...", "음..."};
        erasureFailScript = new string[] { "..."};
        erasureSuccessScript = new string[] { "..." };
        confidenceScript = new string[] { "훗", "킥킥", "히히히", "이거야", "확실해", "쉽구만" };
        uncertainScript = new string[] { "이런", "실수다...", "애매한데", "쩝...", "맞을까...?" };
        randomScript = new string[] { "칫... 모르겠어", "찍는다." };
        correctScript = new string[] { "쉽군." , "하하 이거야", "후훗", "좋군", "어때?" };
        incorrectScript = new string[] { "쳇", "자존심 상하네", "이럴 수가" };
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
        */

        considerScript = new string[] { "...", "흠...", "기억을 더듬는 중...", "조용히 생각해 볼게.", "떠오를 것 같은데..." };
        erasureFailScript = new string[] { "...", "아니야.", "틀렸나.", "어렵군.", "기억이 안 나." };
        erasureSuccessScript = new string[] { "...이건가.", "훗.", "알 것 같아.", "역시.", "아마 이거야." };
        confidenceScript = new string[] { "이거야.", "훗. 맞아.", "확실해.", "이걸로.", "틀릴 리 없어." };
        uncertainScript = new string[] { "...좀 불안해.", "맞을까.", "쩝.", "반반인데.", "모르겠어." };
        randomScript = new string[] { "...찍자.", "운에 맡길게.", "크흠. 모르겠어.", "제발.", "에라." };

        correctScript = new string[] { "쉽군." , "하하 이거야", "후훗", "좋군", "어때?" };
        incorrectScript = new string[] { "쳇", "자존심 상하네", "이럴 수가", "다음엔 맞추지.", "으..." };

        perfectScript = new string[] { "축하해.", "좋았다. 친구", "해냈구나."};
        successScript = new string[] { "도움이 됐으려나", "역시", "나이스", "... 훗" };
        failScript = new string[] { "아까웠어.", "미안하다.", "힘내자.", "괜찮아?" };

        hellowScript = new string[] { "오랜만...", "왔나..." };

        // 일상 대사
        dailyScript = new string[] {
            "...반갑다.",
            "레위기는 어렵다고들 하는데. 나는 좋던데. 큭큭.",
            "말이 적다고 생각이 없는 건 아니야.",
            "성막의 구조를 아는 사람이 얼마나 될까.",
            "친구 만드는 게 왜 이렇게 어렵지...",
            "사람은 말보다 행동으로 보여주는 거야.",
            "민수기는 숫자들이라는 뜻인데. 꽤 재밌어. 큭.",
            "속죄란 게 얼마나 비용이 큰 일인지. 레위기를 읽으면 알 수 있어.",
            "크흠... 오늘은 하트 풍선이 지나가던데. 못 봤어?",
            "규빗. 한 규빗은 약 45cm야. 누가 물어보면 알려줘.",
            "성막 입구가 동쪽에 있는 건 이유가 있어. 해가 뜨는 방향이거든.",
            "레위기에서 계속 제사 드리는 장면이 나오는데. 속죄가 그만큼 힘든 거야.",
            "...사실 나는 네가 잘됐으면 해.",
            "말 안 해도 응원하고 있어. 알지?",
            "매년 성경 통독 결심하는 사람들이 레위기에서 다 포기하더라. 거기가 제일 재밌는데. 크크."
        };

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
