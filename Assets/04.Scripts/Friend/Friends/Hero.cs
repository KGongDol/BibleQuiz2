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

        /*
        // 구버전
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        erasureFailScript = new string[] { "이런!", "실수했다!", "고민 돼...", "어렵네!", "헷갈려!", "막힌다!", "으으", "머리가 띵~" };
        erasureSuccessScript = new string[] { "오!", "재밌어!", "하나만 더!", "이 흐름이야!", "역시!", "이 느낌!", "술술~" };
        confidenceScript = new string[] { "정답은 이거!", "짜잔!", "나만 믿어!", "느낌이 와!", "확실해!" };
        uncertainScript = new string[] { "으 애매해!", "맞을까?", "이건가?", "불안해!", "바꿀까?", "확률은 절반이야!" };
        randomScript = new string[] { "모르겠어!", "뭔가 미안!", "운에 맡기자!", "찍을게!!" };
        correctScript = new string[] { "쉬웠지?!", "재밌다!", "좋았어!", "자신감 상승!", "파이팅!" };
        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!" };
        dailyScript = new string[] { "나는 10레벨이 되면 특수한 능력을 쓸 수 있어!",
                                     "다른 사람들에게 도움이 되고 싶어!",
                                     "영웅은 스스로를 낮추는거야!",
                                     "우리 이웃을 돕는 사람이 되자!",
                                     "오늘도 너를 위해 기도할게!",
                                     "예수님은 겸손의 왕이셔!",
                                     "하하! 난 주인공은 아니야!" };
        */

        considerScript = new string[] { "기억을 쥐어짜는 중!", "이건... 할 수 있어!", "머릿속 풀가동!", "좀 더 집중해봐야겠어!", "포기란 없다!" };
        erasureFailScript = new string[] { "이런! 예상이 빗나갔어!", "막히는걸!", "으, 어렵네!", "전략 수정이 필요해!", "실수했다!" };
        erasureSuccessScript = new string[] { "흐름이 왔어!", "이 느낌 좋은데!", "한 걸음 더!", "역시 해낼 수 있어!", "이게 정답이야!" };
        confidenceScript = new string[] { "정답은 여기!", "100% 확신해!", "나만 믿어!", "이거야, 틀림없어!", "느낌대로 가자!" };
        uncertainScript = new string[] { "좀 흔들리는데...", "확실하진 않지만 가보자!", "반반이지만 해보는 거야!", "불안해도 돌격이지!", "맞을 수도 있어!" };
        randomScript = new string[] { "모르겠어, 가슴이 가리키는 대로!", "운도 실력이야!", "영웅도 찍을 때가 있지!", "하나님이 도우시리!", "돌격!" };

        correctScript = new string[] { "쉬웠지?!", "재밌다!", "좋았어!", "자신감 상승!", "파이팅!" };
        incorrectScript = new string[] { "실수!", "미안해!", "앗 이런!", "아쉽다!", "방심했다!" };

        perfectScript = new string[] { "와~ 축하해!", "환상적이야!", "나도 기쁜걸!", "완벽했어!" };
        successScript = new string[] { "잘했어!", "수고했어!", "이거지!", "앞으로도 힘내보자!" };
        failScript = new string[] { "미안해!", "내가 더 열심히 할게!", "힘내!", "기운내!", "다음엔 할 수 있어!", "희망을 잃지마!" };

        hellowScript = new string[] { "어서와!", "반가워!", "힘내자!", "가보자!", "하이!" };

        // 일상 대사
        dailyScript = new string[] {
            "어려울수록 포기하지 말자! 그게 진짜 영웅이야!",
            "남들 눈에 띄지 않아도 묵묵히 돕는 사람이 진짜 영웅이야.",
            "모세는 백성들이 불평해도 항상 기도했어. 진짜 리더가 그런 거야.",
            "다윗은 작고 평범했지만 하나님을 믿었어. 그게 다였어.",
            "예수님의 리더십은 섬기는 리더십이야. 모든 크리스천이 닮아야 해.",
            "영웅은 자기를 드러내지 않아. 오히려 뒤에서 밀어주는 거야.",
            "오늘도 누군가에게 도움이 됐으면 좋겠어!",
            "힘들다고 말하는 사람 옆에 그냥 있어줘. 그게 때로는 최고의 도움이야.",
            "나는 10레벨이 되면 특수 능력을 쓸 수 있어! 레벨업 시켜줘!",
            "포기하려는 마음이 드는 순간, 딱 한 발만 더 내딛어봐.",
            "크리스천은 세상의 빛과 소금이라고 했어. 맛있고 밝게 살자!",
            "겸손한 사람이 진짜 강한 법이야.",
            "우리 모두의 히어로가 누구냐고? 딱 한 분이지!",
            "기도는 세상에서 가장 강력한 무기야. 사용하고 있어?",
            "오늘 힘들었지? 수고했어. 내가 응원할게!"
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
