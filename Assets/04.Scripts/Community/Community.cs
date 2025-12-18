using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CommuType
{
    Church,
    Company,
    Club,
    School,
    Online,
    Etc,
    Total,
}

public enum CommuTypeKor
{
    교회,
    회사,
    동아리,
    학교,
    온라인,
    기타,
    전체,
}

public class Apply
{
    internal int no;
    internal int communityId;
    internal int applicant;
    internal string nickname;
    internal string introduce;
}

// 커뮤니티 능력치 설정
// 1 Lv : 경험치 [0.6%],   점수 [0.5%], 달란트 [1.0%],  하트 등장 확률 [0%]
// 2 Lv : 경험치 [1.0%], 점수 [1.0%], 달란트 [3.0%],  하트 등장 확률 [0.2%]
// 3 Lv : 경험치 [1.5%], 점수 [2.0%], 달란트 [6.0%],  하트 등장 확률 [0.5%]
// 4 Lv : 경험치 [2.1%], 점수 [4.0%], 달란트 [10.0%], 하트 등장 확률 [1.0%]
// 5 Lv : 경험치 [3.0%], 점수 [8.0%], 달란트 [15.0%], 하트 등장 확률 [1.6%]

public class Community
{
    internal int no;
    internal int mark;
    internal string name;
    internal CommuType commuType;
    internal CommuTypeKor commuTypeKor;

    internal string introduce;

    internal int maxMember;
    internal int curMember;

    internal int level;
    internal float exp;

    internal int totalScore;
    internal int rank;

    // true = 즉시가입가능, false = 리더 수락제
    internal bool condition;

    internal string notice;

    internal int leaderNo;

    internal GameAbility[] gameAbility;
}
