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

        /*
        // 구버전
        considerScript = new string[] { "음...", "생각중...", "고민중...", "끄적끄적...", "계산중...", "이건...", "흠..." };
        erasureFailScript = new string[] { "이런~", "실수~", "고민~", "어렵네~", "헷갈리네~", "막히네~" };
        erasureSuccessScript = new string[] { "알 것 같아~", "재밌네~","쉽네~", "할만함~", "좋은데?", "역시~" };
        confidenceScript = new string[] { "정답은~", "답은 이거임~", "이거야~" };
        uncertainScript = new string[] { "확실하지 않아~", "맞을까?", "이건가?", "불안한데~", "애매해~" };
        randomScript = new string[] { "모르겠음~", "찍어야지~", "운을 시험해볼까~" };
        correctScript = new string[] { "쉽다 쉬워~", "재밌었어~", "좋았어~", "무난했지~?" };
        incorrectScript = new string[] { "실수했어~", "아까웠네~", "이런 이런~", "아쉽네~", "방심했어~" };
        dailyScript = new string[] { "오늘 수업은 좀 지루하더라구~",
                                     "간식이 땡기는걸...",
                                     "교회 수련회만 가면 왠지 모르게 사도행전을 엄청 읽게 된단 말이지...",
                                     "최초의 해외 선교사가 사도바울이라는 사실 알고있었음?",
                                     "달란트가 남는다면 틈틈이 성장시켜 달라구~",
                                     "친구를 모집했다면 옷장에서 배치하는 걸 잊지 말라구~",
                                     "성장에서 교실을 업그레이드 하면 교실이 더 풍성해 보인다구!" };
        */

        considerScript = new string[] { "흠... 이건 뭐임?", "기억을 더듬어 보면...", "머릿속이 빙글빙글~", "생각 중임.", "살짝 헷갈리긴 한데..." };
        erasureFailScript = new string[] { "이건 좀 어렵다구~", "기억이 안 나임~", "뭐지 이거?", "헷갈리다구~", "미끄러졌음~" };
        erasureSuccessScript = new string[] { "오 이거 아는 거임!", "느낌이 왔다구~", "이거 맞는 것 같음!", "알 것 같다구~", "이건가봄!" };
        confidenceScript = new string[] { "답 나왔잖슴~", "이거 맞다구~", "확실한 거임!", "자신 있다구!", "무조건 이거임!" };
        uncertainScript = new string[] { "50대 50인 것 같음~", "좀 불안한데...", "이거 맞나 모르겠음.", "반반인 것 같다구~", "걱정되는데~" };
        randomScript = new string[] { "모르겠음~ 찍는다!", "운에 맡기는 거임~", "에라이~ 이거!", "제발 맞아줘~", "신께서 도와주시길~" };

        correctScript = new string[] { "쉽다 쉬워~", "재밌었어~", "좋았어~", "무난했지~?" };
        incorrectScript = new string[] { "실수했어~", "아까웠네~", "이런 이런~", "아쉽네~", "방심했어~" };

        perfectScript = new string[] { "축하해~", "나이스 나이스~"};
        successScript = new string[] { "고생했삼~", "할만했지?", "다음에도 잘해보자~" };
        failScript    = new string[] { "아쉬운데?", "아까웠음~", "실망하지마~", "그럴 수도 있는거지~" };

        hellowScript = new string[] { "어이~ 왔냐구~", "잘 지냈음?", "왔냐~", "왔음?", "어서오라구~" };

        // 일상 대사
        dailyScript = new string[] {
            "오늘 수업 진짜 길었다구~",
            "간식이 너무 땡기는 거임... 왜 이렇게 배가 고프지?",
            "교회 수련회만 가면 사도행전을 엄청 읽게 됨. 왜 그런 거임?",
            "사도 바울이 최초의 해외 선교사라는 거 알고 있었음?",
            "로마제국은 도로가 잘 돼 있어서 복음이 퍼지기 좋았다구~",
            // "바리새인들은 율법을 지키는 데만 집중했다구. 근데 마음은 없었다는 거임.",
            "예수님 시대 이스라엘이 로마의 지배를 받고 있었다는 거 알고 있었음?",
            "헬레니즘이 알렉산더 대왕에서 시작됐다는 게 신기하다구~",
            "달란트가 남으면 성장에 써야 한다구~ 그냥 두면 아깝잖슴!",
            "친구 배치하는 거 잊지 말라구~ 옷장에서 확인해봐!",
            "성경 읽다가 잠든 적이 세 번은 되는 것 같음. 반성 중임.",
            // "하나님은 평범한 사람을 쓰신다구. 나도 쓰임 받을 수 있음.",
            "목표가 너무 자주 바뀌는 게 문제임. 근데 어쩌겠음. 아직 찾는 중인 거임.",
            "헬라어가 공용어였다는 거, 그래서 신약이 헬라어로 쓰인 거임!",
            "내 꿈은 아직 모르겠는데... 진짜 하고 싶은 게 생기면 무조건 한다는 거임!"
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
