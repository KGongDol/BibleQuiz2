using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using SimpleJSON;
using UnityEngine.Audio;
using Doozy.Engine.UI;
using CandyCoded;
using CandyCoded.HapticFeedback;
using System.Linq;

public enum AccountType
{
    None,
    Google,
    Apple,
}

public enum GameState
{
    Ready,
    Playing,
}

public enum QuizState
{
    None,       // 게임 미시작 상태
    Intro,      // 문제 설명
    Ongoing,    // 문제 푸는중
    Result,     // 결과
    End,        // 모든 퀴즈를 다 풀었을 경우
}

public enum BibleSection
{
    None,
    // 구약
    Genesis,
    Exodus,
    Leviticus,
    Numbers,
    Deuteronomy,
    Joshua,
    Judges,
    Ruth,
    Saumel1,
    Samuel2,
    Kings1,
    Kings2,
    Chronicles1,
    Chronicles2,
    Ezra,
    Nehemiah,
    Esther,
    Job,
    Psamls,
    Proverbs,
    Ecclesiastes,
    SongOfSolomon,  // 아가
    Isaiah,
    Jeremiah,
    Lamentations,
    Ezekiel,
    Daniel,
    Hosea,
    Joel,
    Amos,
    Obadiah,
    Jonah,
    Micah,  // 미가
    Nahum,
    Habakkuk,
    Zephaniah,
    Haggai,
    Zechariah,
    Malachi,
    // 신약
    Matthew,
    Mark,
    Luke,
    John,
    Acts,
    Romans,
    Corinthians1,
    Corinthians2,
    Galatians,
    Ephesians,
    Philippians,
    Colossians,
    Thessalonians1,
    Thessalonians2,
    Timothy1,
    Timothy2,
    Titus,
    Philemon,
    Hebrews,
    James,
    Peter1, // 베드로전서
    Peter2, // 베드로후서
    John1,
    John2,
    John3,
    Jude,       // 유다서
    Revelation  // 요한계시록
}

public enum ItemType
{
    hair,
    shirt,      // 빼 입는 옷
    pants,
    shoes,
    tightShirt, // 넣어 입는 옷
    eye,
    lip,
    accessory = 10,
    glasses = 11,
    earing = 12,
    painting = 13,
    effect = 20,
    count,      
}

// 화폐종류
public enum Payment
{
    talent,
    heart,
    count,
}

public class Item
{
    internal int no;
    internal string name;
    internal string path;
    internal ItemType itemType;
    internal Payment payment;
    internal int price;
    internal int possibleLevel; // 구매가능레벨
    internal int levelUpPrice; // 레벨업시 최초 소모비용
    internal int maxLevel;
    internal bool store;
    internal bool gender; // true면 남자, false면 여자
}

public class UserItem
{
    internal int no;
    internal int itemId;
    internal ItemType itemType;
    internal bool isEquip;
    internal bool gender;
}

public class UserTheme
{
    internal int no;
    internal int themeId;
    internal int ownerId;
    internal int level;
    internal bool isEquip;
}

public class UserFriend
{
    internal int no;
    internal int friendId;
    internal int ownerId;
    internal int level;
    internal int deskIndex;
    internal Friend friend;
}

public class Quiz
{
    internal int        id;
    internal int        category;
    internal int        section;
    internal int        level           = 1;
    internal string     quiz;                               // 문제
    internal string[]   objective       = new string[4];    // 객관식 문항
    internal int        answer          = -1;               // 정답
    internal string     addDscp;                            // 문제 정답 공개후 추가설명
    internal int        reference;
    internal bool       quizType        = false;            // false면 객관식, true면 주관식

    internal string[]   saAnswers;
}

public class UserData
{
    internal int    no = 1;
    internal string id = "wjst";
    internal AccountType acType;
    internal string nickName = "홍길동";
    internal int    level = 1;
    internal string church;
    internal int    churchNo = -1;
    internal int    exp = 0;
    internal int    talent = 0;
    internal int    heart = 0;
    internal int    CBL = 1;
    internal int    MCL = 1;

    internal int    deskCount = 1; // 해금한 책상 수
    internal int    skinColor = 1;
    internal int    eyeColor = 1;
    internal int    lipColor = 1;
    internal int    paymentAmount = 0; // 이번 달 결제금액 (한도 10만원)
    // 오늘   획득 점수
    internal int dailyScore = 0;

    // 이번주 획득 점수
    internal int weeklyScore = 0;

    // 전체   획득 점수
    internal int totalScore = 0;

    // 전체 푼 문제 수
    internal int totalQuizNum = 0;

    // 오늘 푼 문제 수
    internal int dailyQuizNum = 0;

    // 오늘 얻은 달란트
    internal int dailyGetTalent = 0;

    // 오늘 얻은 하트
    internal int dailyGetHeart = 0;

    internal int[] achievementList;

    internal bool removeAd = false; // 광고제거
    internal bool gender = false;   // 캐릭터 성별

    internal bool isNonsense = false; // 넌센스퀴즈 수행했는지
}

public class UserQuizData
{
    internal string sectionName;
    internal int[]  quizIdArray;
    internal bool[] quizCorrectArray;
}

public class Mail
{
    internal int no;
    internal string title;
    internal string content;
    internal int receive;
    internal int send;
}

public enum Mission
{
    Nonsense,
    SlidingPuzzle,
}

public enum Menu
{
    Lobby,
    Quiz = 4,
    MyInfo = 10,
    Rank,
    Store,
    Closet,
}

public enum Buff
{
    Talent,
    Exp,
    Score,
    Heart,
}

public enum Language
{
    None = -1,
    Korean,
    English,
    ChineseTraditional,
    Japanese,
}

public class GlobalValue : MonoBehaviour
{
    // ===== Currency UI Event =====
    public static event System.Action OnCurrencyUpdated;
    public static void NotifyCurrencyUpdated() => OnCurrencyUpdated?.Invoke();
    // ==============================

    public AudioMixer bcMixer; // Bible Challange Mixer;
    public AudioMixer doozyMixer;
    
    internal static float appVersion = 1.0f;

    internal static string myPart = "미지정";
    internal static string myCharName = "Student_B";
    internal static string charStandPath = "Customizing/Stand/";
    internal static string charSitPath = "Customizing/Sit/";

    internal static bool closetUpdate = false;

    internal static int maxDeskCount = 14; // 소지 가능한 최대 책상 수

    internal static bool g_MuteAudio = false;
    internal static float g_MasterVolume = 1.0f;
    internal static float g_BgmVolume = 1.0f;
    internal static float g_SfxVolume = 1.0f;
    internal static int   g_FontSize = 45;
    internal static bool g_Vibration = true;
    internal static Language g_Language = Language.None;

    internal const string GetAppVersionUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetAppVersion.php";
    internal const string UpdateRegularData = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateDailyData.php";
    
    internal const string GetBibleQuizRequestUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetBibleQuizRequest.php";
    internal const string GetBibleSADataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetBibleSAData.php";

    internal const string RequestUpdateEndQuiz = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestUpdateEndQuiz.php";
    internal const string GetMyInfoDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetMyInfoData.php";
    internal const string GetRankingDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetRankingData.php";
    internal const string GetAchievementDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetAhcievementData.php";

    // 유저 정보
    internal const string GetUserDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserData.php";
    internal const string GetUserPaymentAmountUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserPaymentAmount.php";

    internal const string GetUserQuizDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserQuizData.php";
    internal const string UpdateUserQuizDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateUserQuizData.php";
    internal const string GetReferenceDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetReferenceData.php";
    internal const string GetNeedExpUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetNeedExp.php";

    // 계정체크
    internal const string AccountCheckUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/AccountCheck.php";

    // 토큰검사
    internal const string GoogleAuthTestUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GoogleAuthTest.php";
    internal const string AppleAuthTestUrl  = "https://wjst4321.mycafe24.com/BibleQuiz2/AppleAuthTest.php";

    // 계정 정보 삭제
    internal const string RequestDeleteAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/DeleteAccount.php";

    // 공동체 정보 가져오기
    internal const string GetCommunityDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetCommunityData.php";
    // 내 공동체 정보 가져오기
    internal const string GetMyCommunityDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetMyCommunityDataUrl.php";
    // 공동체 멤버 정보 가져오기
    internal const string GetCommunityMemberDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetCommunityMemberData.php";
    // (유저입장)공동체 지원서 넣기
    internal const string ApplyCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/ApplyCommunity.php";
    // (유저입장)공동체 즉시가입하기
    internal const string DirectJoinCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/DirectJoinCommunity.php";

    // (유저입장)특정 공동체 지원기록 찾아보기
    internal const string GetApplyLogUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetApplyLog.php";
    // (유저입장)공동체 지원 취소하기
    internal const string CancelApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/CancelApply.php";
    // (유저입장)모든 공동체 지원기록 찾아보기
    internal const string GetApplyListUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetApplyList.php";
    // 공동체 멤버 추방하기
    internal const string BanMemberUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/BanMember.php";
    // 공동체 정보 업데이트 하기
    internal const string UpdateCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateCommunity.php";
    // 공동체 리더 권한 위임하기
    internal const string ChangeCommunityLeaderUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/ChangeCommunityLeader.php";
    // 공동체가 받은 지원리스트 받아오기
    internal const string GetCommunityApplyListUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetCommunityApplyList.php";
    // 가입신청서 수락하기
    internal const string AcceptApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/AcceptApply.php";
    // 가입신청서 거절하기
    internal const string ReffuseApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/ReffuseApply.php";
    // 공동체 탈퇴하기
    internal const string LeaveCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/LeaveCommunity.php";
    // 공동체 해체하기
    internal const string DissolutionCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/DissolutionCommunity.php";
    // 공동체 이름 중복 검사
    internal const string CheckOverlapCommuNameUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/CheckOverlapCommuName.php";
    // 공동체 이름 중복 검사
    internal const string CreateCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/CreateCommunity.php";
    // 공동체 퀴즈 경험치, 스코어 기여
    internal const string DevotionToChurchUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/DevotionToChurch.php";

    // 아이템 Data
    internal const string GetItemDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetItemData.php";
    internal const string GetThemeDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetThemeData.php";
    internal const string GetFriendDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetFriendData.php";

    // 유저 아이템 Data
    internal const string GetUserItemUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserItem.php";
    internal const string GetUserThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserTheme.php";
    internal const string GetUserFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetUserFriend.php";

    internal const string RequestBuyItemUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestBuyItem.php";
    internal const string RequestBuyThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestBuyTheme.php";
    internal const string UpdateSkinColorUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateSkinColor.php";
    internal const string RequestBuyDeskUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestBuyDesk.php";
    internal const string RequestUpgradeThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestUpgradeTheme.php";
    internal const string RequestGrowthFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestGrowthFriend.php";
    internal const string RequestBuyFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestBuyFriend.php";

    internal const string UpdateEquipClothUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateEquipCloth.php";
    internal const string RequestEquipThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestEquipTheme.php";

    internal const string UpdateItemLevelUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateItemLevel.php";
    internal const string ResetCLUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/ResetCL.php";
    internal const string AssignFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/AssignFriend.php";
    internal const string RemoveAssignFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RemoveAssignFriend.php";

    // 랭크 유저 정보 가져오기
    internal const string GetRankUserDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetRankUserData.php";
    internal const string GetRankUserFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetRankUserFriend.php";

    // 도전과제 완료하기
    internal const string UpdateCompleteAchievementUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateCompleteAchievement.php";

    // 종류별 보상 수령
    internal const string InsertClothRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/InsertClothReward.php";
    internal const string InsertThemeRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/InsertThemeReward.php";
    internal const string InsertFriendRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/InsertFriendReward.php";
    internal const string RecieveNormalRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RecieveNormalReward.php";

    // TitleManager에서 회원가입 양식 검사
    internal const string loginSubmitUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/LoginRequest.php";
    internal const string registAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RegistAccountRequest.php";
    internal const string checkOverlapIDUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/CheckOverlapID.php";
    internal const string checkOverlapNickUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/CheckOverlapNick.php";
    internal const string findPasswordUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/FindPasswordRequest.php";
    internal const string setNewPWUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/SetNewPasswordRequest.php";
    internal const string registAccountNewUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RegistAccountNew.php";

    // Mail 관련
    internal const string GetMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetMail.php";
    internal const string UpdateMailReadUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateMailRead.php";
    internal const string DeleteMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/DeleteMailUrl.php";
    internal const string SendMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/SendMail.php";
    internal const string GetHeartUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/GetHeart.php";
    
    // 플레이 타임 업데이트
    internal const string UpdatePlayTimeUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdatePlayTime.php";
    internal const string RestoreAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RestoreAccount.php";
    internal const string AlarmConfirmUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/AlarmConfirm.php";

    // 과금 아이템 구매
    internal const string PurchaseRemoveAdUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/PurchaseRemoveAd.php";
    internal const string PurchaseHeartUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/PurchaseHeart.php";
    // 영수증 저장
    internal const string RegistReceiptUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/RegistReceipt.php";
    // 닉네임 재설정
    internal const string ModifyNicknameUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/ModifyNickname.php";

    // 쿠폰 제출
    internal const string SubmitCouponUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/SubmitCoupon.php";
    internal const string UpdateErrorLogUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateErrorLog.php";
    internal const string UpdateMissionResultUrl = "https://wjst4321.mycafe24.com/BibleQuiz2/UpdateMissionResult.php";

    // 키보드 스킨 구매하기
    internal const string RequestPurchaseKeySkin = "https://wjst4321.mycafe24.com/BibleQuiz2/RequestPurchaseKeySkin.php";

    // 단일 랭크 유저 가져오기
    internal const string GetRankUserSingle = "https://wjst4321.mycafe24.com/BibleQuiz2/GetRankUserSingle.php";

    internal static string[] referenceArray;

    internal static string[] oldTestaments = {  "창세기", "출애굽기", "레위기", "민수기", "신명기", "여호수아", "사사기", "룻기", "사무엘상", "사무엘하", "열왕기상", "열왕기하", "역대상", "역대하",
                                                "에스라", "느헤미야", "에스더", "욥기", "시편", "잠언", "전도서", "아가", "이사야", "예레미야", "예레미야애가", "에스겔",
                                                "다니엘", "호세아", "요엘", "아모스", "오바댜", "요나", "미가", "나훔", "하박국", "스바냐", "학개", "스가랴", "말라기" };

    internal static string[] newTestaments = {  "마태복음", "마가복음", "누가복음", "요한복음", "사도행전", "로마서", "고린도전서", "고린도후서", "갈라디아서", "에베소서", "빌립보서", "골로새서",
                                                "데살로니가전서", "데살로니가후서", "데모데전서", "디모데후서", "디도서", "빌레몬서", "히브리서", "야고보서", "베드로전서", "베드로후서", "요한일서",
                                                "요한이서", "요한삼서", "유다서", "요한계시록" };

    internal static string[] totalTestaments = { "미지정" ,
                                                "창세기", "출애굽기", "레위기", "민수기", "신명기", "여호수아", "사사기", "룻기", "사무엘상", "사무엘하", "열왕기상", "열왕기하", "역대상", "역대하",
                                                "에스라", "느헤미야", "에스더", "욥기", "시편", "잠언", "전도서", "아가", "이사야", "예레미야", "예레미야애가", "에스겔",
                                                "다니엘", "호세아", "요엘", "아모스", "오바댜", "요나", "미가", "나훔", "하박국", "스바냐", "학개", "스가랴", "말라기",
                                                "마태복음", "마가복음", "누가복음", "요한복음", "사도행전", "로마서", "고린도전서", "고린도후서", "갈라디아서", "에베소서", "빌립보서", "골로새서",
                                                "데살로니가전서", "데살로니가후서", "데모데전서", "디모데후서", "디도서", "빌레몬서", "히브리서", "야고보서", "베드로전서", "베드로후서", "요한일서",
                                                "요한이서", "요한삼서", "유다서", "요한계시록" };
    internal static string[] totalTestamentsEng =
    {
        "None",
        "Genesis", "Exodus", "Leviticus", "Numbers", "Deuteronomy", "Joshua", "Judges", "Ruth", "Samuel1", "Samuel2", "Kings1", "Kings2", "Chronicles1", "Chronicles2", "Ezra", "Nehemiah","Esther", "Job",
        "Psalms", "Proverbs", "Ecclesiastes", "Solomon", "Isaiah", "Jeremiah", "Lamentations", "Ezekiel", "Daniel", "Hosea", "Joel", "Amos", "Obadiah", "Jonah", "Micah", "Nahum", "Habakkuk", "Zephaniah",
        "Haggai", "Zechariah", "Malachi", "Matthew", "Mark", "Luke", "John", "Acts", "Romans", "Corinthians1", "Corinthians2", "Galatians", "Ephesians", "Philippians", "Colossians", "Thessalonians1",
        "Thessalonians2", "Timothy1", "Timothy2", "Titus", "Philemon", "Hebrews", "James", "Peter1", "Peter2", "John1", "John2", "John3", "Jude", "Revelation"
    };

    internal static long[] needExpArray = new long[499];

    internal static List<Quiz> bibleQuizList = new List<Quiz>();
    internal static List<Quiz> bibleQuizSAList = new List<Quiz>();

    internal static UserData userData = new UserData();

    internal static List<UserItem> userItemList = new List<UserItem>();
    internal static List<UserTheme> userThemeList = new List<UserTheme>();
    internal static List<UserFriend> userFriendList = new List<UserFriend>();

    internal static List<Item> productList = new List<Item>();                // 의상상품리스트
    internal static List<Theme> themeList = new List<Theme>();               // 테마 리스트
    internal static List<Friend> friendList = new List<Friend>();              // 친구 리스트
    internal static List<AchieveData> achieveDataList = new List<AchieveData>();// 도전과제 리스트

    internal static List<Community> communityList = new List<Community>();

    internal static List<UserQuizData> userQuizDataList = new List<UserQuizData>();
    internal static HashSet<int> wrongQuizIds = new HashSet<int>();

    public AudioSource bgmSource;
    public AudioClip[] bgmClips;

    public UIView blackScreen;

    // Daily Data ( 최근접속날짜를 플레이어프렙스와 비교해서 다르면 초기화되는 변수들 )
    internal static float playTime = 0;
    internal static int dailyPass = 0;

    //public GameObject[] effectPrefabs;
    //public GameObject[] effectUI_Front_Prefabs;
    //public GameObject[] effectUI_Back_Prefabs;

    public AssetReferenceGameObject[] effectPrefabs_Ref;
    public AssetReferenceGameObject[] effectUI_Front_Prefabs_Ref;
    public AssetReferenceGameObject[] effectUI_Back_Prefabs_Ref;

    public KeyboardObj keyboardObj;
    // 초기 DB에서 정보 받아오는 네트워크 작업을 리스트에 저장후 실행
    // 모두실행 후 리스트에 작업이 진행중인지 감시하는 코루틴을 실행
    // 작업이 모두 끝났다면 기초 셋팅 함수들을 실행
    internal int workingCoCount = 0;

    internal static int getDBID = 0; // DB에서 데이터를 받아오는 과정 ID (로딩을 위해)
    bool isFirstAccess = true;
    // 일일 도전과제 아이디 리스트
    public static Dictionary<int, bool> dailyAchievementIdList = new Dictionary<int, bool>();

    public static int paymentLimit = 100000; // 월 결제한도

    internal static int quizChallengeNum = 0; // 이 변수를 2로 나눈 나머지가 0일 때 광고 발생 (약 두 번에 한 번 꼴로 광고)

    internal static int[] userKeySkins; // 유저가 가지고 있는 키보드 스킨

    private void Awake()
    {
        workingCoCount = 0;
        Debug.Log($"[GV.Awake] 시작 | userData.id={userData.id} | acType={userData.acType}");

        LanguageManager.LoadSavedLanguage();

        blackScreen.gameObject.SetActive(true);

        // Get DB Coroutine 함수들
        CoCounting(IGetUserData());

        CoCounting(IGetItemData(), 2);
        CoCounting(IGetCommunityData());

        // 테마 정보는 유저친구데이터 불러오기가 끝난후 가져온다.
        CoCounting(IGetFriendData(), 2);

        CoCounting(IGetReferenceData());
        CoCounting(IUpdateRegularData());
        CoCounting(IGetBibleQuizRequest());

        Debug.Log($"[GV.Awake] workingCoCount 초기값={workingCoCount}");

        StartCoroutine(MonitorExecutingCo());
        StartCoroutine(GetAchievementData());

        StartCoroutine(IGetQuizSAData());
    }
    private void Start()
    {
        InitSettingValue();
        StartCoroutine(IGetUserQuizData());
    }
    void CoCounting(IEnumerator enemerator, int addCount = 1)
    {
        workingCoCount += addCount;
        StartCoroutine(enemerator);
    }
    IEnumerator MonitorExecutingCo()
    {
        Debug.Log("[GV.Monitor] 대기 시작");
        while (workingCoCount > 0)
        {
            yield return new WaitForSeconds(2f);
            Debug.Log($"[GV.Monitor] 아직 대기중... workingCoCount={workingCoCount} | getDBID={getDBID}");
        }
        Debug.Log("[GV.Monitor] 완료 → blackScreen.Hide()");

        FindObjectOfType<CamMove>().InitCamOffset();
        blackScreen.Hide();
        //UIPopup noticePopup = UIPopup.GetPopup("NoticePopup");
        //if (noticePopup != null)
        //    noticePopup.Show();
        yield break;
    }
    public static string GetToday()
    {
        string todayStr = System.DateTime.Now.ToString("yyyy-MM-dd");
        return todayStr;
    }
    void InitSettingValue()
    {
        if (PlayerPrefs.HasKey("MuteAudio"))
            g_MuteAudio = System.Convert.ToBoolean(PlayerPrefs.GetInt("MuteAudio"));
        if (PlayerPrefs.HasKey("MasterVolume"))
            g_MasterVolume = PlayerPrefs.GetFloat("MasterVolume");

        if (PlayerPrefs.HasKey("BgmVolume"))
            g_BgmVolume = PlayerPrefs.GetFloat("BgmVolume");

        if (PlayerPrefs.HasKey("SfxVolume"))
            g_SfxVolume = PlayerPrefs.GetFloat("SfxVolume");

        if (PlayerPrefs.HasKey("QuizFontSize"))
            g_FontSize = PlayerPrefs.GetInt("QuizFontSize");

        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.questionText.fontSize = g_FontSize;

            for (int i = 0; i < gameManager.objectiveBtns.Length; i++)
                gameManager.objectiveBtns[i].TextMeshProLabel.fontSize = g_FontSize;

            for (int i = 0; i < gameManager.objectiveBtns_Long.Length; i++)
                gameManager.objectiveBtns_Long[i].TextMeshProLabel.fontSize = g_FontSize;
        }

        if (PlayerPrefs.HasKey("Vibration"))
        {
            g_Vibration = System.Convert.ToBoolean(PlayerPrefs.GetInt("Vibration"));
        }
        else
            g_Vibration = true;

        // Mute
        //Camera.main.GetComponent<AudioListener>().enabled = !g_MuteAudio;

        if(g_MuteAudio == false)
        {
            // 마스터 볼륨
            bcMixer.SetFloat("Master", g_MasterVolume);
            doozyMixer.SetFloat("Master", g_MasterVolume);
            // BGM
            bcMixer.SetFloat("BGM", g_BgmVolume);
            // SFX
            bcMixer.SetFloat("SFX", g_SfxVolume);
            doozyMixer.SetFloat("UIVolume", g_SfxVolume);
        }
        else
        {
            // 마스터 볼륨
            bcMixer.SetFloat("Master", -80.0f);
            doozyMixer.SetFloat("Master", -80.0f);
            // BGM
            bcMixer.SetFloat("BGM", -80.0f);
            // SFX
            bcMixer.SetFloat("SFX", -80.0f);
            doozyMixer.SetFloat("UIVolume", -80.0f);
        }
    }
    public IEnumerator ChangeBGM(Menu menu)
    {
        float volume = 1.0f;
        bool isFadeIn = false;
        int bgmIdx = (int)menu;

        if(menu == Menu.Lobby)
        {
            int randIdx = 0;
            randIdx = Random.Range(0, (int)Menu.Quiz);
            bgmIdx = randIdx;
        }
        else if(menu == Menu.Quiz)
        {
            int randIdx = 0;
            randIdx = Random.Range(0, (int)Menu.MyInfo);
            bgmIdx = randIdx;
        }

        while(true)
        {
            // 우선 재생되던 음악이 점점 꺼짐
            if(!isFadeIn)
            {
                volume -= Time.deltaTime * 2;
                if (volume <= 0.0f)
                {
                    isFadeIn = true;
                    bgmSource.clip = bgmClips[bgmIdx];
                    bgmSource.Play();
                }
            }
            else
            {
                volume += Time.deltaTime * 2;

                if(volume >= 1.0f)
                {
                    yield break;
                }
            }

            bgmSource.volume = volume;

            yield return null;
        }

        
    }
    IEnumerator IGetNeedExp()
    {
        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GetNeedExpUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);
            
            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                for(int i =0; i < 499; i++)
                {
                    needExpArray[i] = N["data"][i]["exp_exp"].AsLong;
                }
            }

            FindObjectOfType<GameManager>().SetUserProfile();
        }
    }
    public IEnumerator IGetCommunityData()
    {
        getDBID = 4;

        WWWForm form = new WWWForm();
        UnityWebRequest www = UnityWebRequest.Post(GetCommunityDataUrl, form);
        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                communityList.Clear();
                var N = JSON.Parse(sz);
                foreach (var n in N["data"])
                {
                    Community community = new Community();

                    community.no = n.Value["commu_no"].AsInt;
                    community.name = n.Value["commu_name"];
                    community.commuType = (CommuType)System.Enum.Parse(typeof(CommuType), n.Value["commu_type"]);
                    community.commuTypeKor = (CommuTypeKor)community.commuType;
                    community.introduce = n.Value["commu_introduce"];
                    community.maxMember = n.Value["commu_maxmember"].AsInt;
                    community.curMember = n.Value["commu_curmember"].AsInt;
                    community.level = n.Value["commu_level"].AsInt;
                    community.exp = n.Value["commu_exp"].AsFloat;
                    community.totalScore = n.Value["commu_score"].AsInt;
                    community.condition = System.Convert.ToBoolean(n.Value["commu_conditiontype"].AsInt);
                    community.leaderNo = n.Value["commu_leaderno"];
                    community.notice = n.Value["commu_notice"];
                    community.mark = n.Value["commu_mark"].AsInt;

                    community.gameAbility = new GameAbility[4];
                    if (community.level == 1)
                    {
                        // 경험치
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 0.6f;
                        community.gameAbility[0].endValue = 0.6f;

                        // 점수
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 0.5f;
                        community.gameAbility[1].endValue = 0.5f;

                        // 달란트
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 1.0f;
                        community.gameAbility[2].endValue = 1.0f;

                        // 하트
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0f;
                        community.gameAbility[3].endValue = 0f;
                    }
                    else if (community.level == 2)
                    {
                        // 경험치
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 1.0f;
                        community.gameAbility[0].endValue = 1.0f;

                        // 점수
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 1.0f;
                        community.gameAbility[1].endValue = 1.0f;

                        // 달란트
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 3.0f;
                        community.gameAbility[2].endValue = 3.0f;

                        // 하트
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0.2f;
                        community.gameAbility[3].endValue = 0.2f;
                    }
                    else if (community.level == 3)
                    {
                        // 경험치
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 1.5f;
                        community.gameAbility[0].endValue = 1.5f;

                        // 점수
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 2.0f;
                        community.gameAbility[1].endValue = 2.0f;

                        // 달란트
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 6.0f;
                        community.gameAbility[2].endValue = 6.0f;

                        // 하트
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0.5f;
                        community.gameAbility[3].endValue = 0.5f;
                    }
                    else if (community.level == 4)
                    {
                        // 경험치
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 2.1f;
                        community.gameAbility[0].endValue = 2.1f;

                        // 점수
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 4.0f;
                        community.gameAbility[1].endValue = 4.0f;

                        // 달란트
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 10.0f;
                        community.gameAbility[2].endValue = 10.0f;

                        // 하트
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 1.0f;
                        community.gameAbility[3].endValue = 1.0f;
                    }
                    else if (community.level == 5)
                    {
                        // 경험치
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 3.0f;
                        community.gameAbility[0].endValue = 3.0f;

                        // 점수
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 8.0f;
                        community.gameAbility[1].endValue = 8.0f;

                        // 달란트
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 15.0f;
                        community.gameAbility[2].endValue = 15.0f;

                        // 하트
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 1.6f;
                        community.gameAbility[3].endValue = 1.6f;
                    }

                    communityList.Add(community);
                }
                workingCoCount -= 1;
            }
            else
            { 
                workingCoCount -= 1;
                CoCounting(IGetCommunityData());
                yield break;
            }
        }
        else
        {
            workingCoCount -= 1;
            CoCounting(IGetCommunityData());
            yield break;
        }
    }
    // 정기적으로 점수 초기화
    IEnumerator IUpdateRegularData()
    {
        getDBID = 10;

        WWWForm form = new WWWForm();
        UnityWebRequest www = UnityWebRequest.Post(UpdateRegularData, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
            }
            else
            {
                CoCounting(IUpdateRegularData());
                workingCoCount--;
                yield break;
            }
            workingCoCount--;
        }
        else
        {
            CoCounting(IUpdateRegularData());
            workingCoCount--;
            yield break;
        }
    }
    public IEnumerator IGetReferenceData()
    {
        getDBID = 9;

        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GetReferenceDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                if(N["data"]["count"] != null)
                {
                    int count = N["data"]["count"].AsInt;
                    referenceArray = new string[count];

                    for (int i =0; i< count; i++)
                    {
                        referenceArray[i] = N["data"][i]["ref_name"];
                    }
                }
            }
            workingCoCount--;
        }
    }
    public IEnumerator IGetBibleQuizRequest()
    {
        getDBID = 11;

        WWWForm form = new WWWForm();
        form.AddField("lang", LanguageManager.GetLanguageCode());
        UnityWebRequest www = UnityWebRequest.Post(GetBibleQuizRequestUrl, form);

        yield return www.SendWebRequest();
        
        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);
            
            if (!sz.Contains("Get_Quiz_Success"))
            {
                CoCounting(IGetBibleQuizRequest());
                workingCoCount--;
                yield break;
            }

            var N = JSON.Parse(sz);

            bibleQuizList.Clear();

            foreach (var n in N["QuizList"])
            {
                Quiz node = new Quiz();

                node.id             = n.Value["no"].AsInt;
                node.category       = n.Value["category"].AsInt;
                node.section        = n.Value["section"].AsInt;
                node.quiz           = n.Value["quiz"];
                node.objective[0]   = n.Value["objective1"];
                node.objective[1]   = n.Value["objective2"];
                node.objective[2]   = n.Value["objective3"];
                node.objective[3]   = n.Value["objective4"];
                node.answer         = n.Value["answer"].AsInt;
                node.addDscp        = n.Value["addDscp"];
                if(string.IsNullOrWhiteSpace(node.addDscp))
                {
                    node.addDscp = null;
                }

                node.level          = n.Value["level"].AsInt;
                node.reference      = n.Value["reference"].AsInt;
                node.quizType = false;
                bibleQuizList.Add(node); 
            }
            workingCoCount--;
        }
        else
        {
            CoCounting(IGetBibleQuizRequest());
            workingCoCount--;
            yield break;
        }
    }
    public IEnumerator IGetQuizSAData()
    {
        WWWForm form = new WWWForm();
        form.AddField("lang", LanguageManager.GetLanguageCode());
        UnityWebRequest www = UnityWebRequest.Post(GetBibleSADataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Get_Quiz_Success"))
            {
                var N = JSON.Parse(sz);

                bibleQuizSAList.Clear();

                foreach (var n in N["QuizList"])
                {
                    Quiz node = new Quiz();
                    node.id = n.Value["no"].AsInt;
                    node.category = n.Value["category"].AsInt;
                    node.section = n.Value["section"].AsInt;
                    node.level = n.Value["level"].AsInt;
                    node.quiz = n.Value["quiz"];

                    //node.answer = 1;

                    string answerStr = n.Value["answer"];
                    node.saAnswers = answerStr.Split(',');

                    string dummyStr = n.Value["dummy"];
                    string[] dummyArray = dummyStr.Split(',');

                    node.objective = new string[dummyArray.Length];
                    
                    for(int i = 0; i < node.objective.Length; i++)
                    {
                        node.objective[i] = dummyArray[i];
                    }

                    if (string.IsNullOrWhiteSpace(node.addDscp))
                    {
                        node.addDscp = null;
                    }

                    node.reference = n.Value["reference"];
                    node.quizType = true;

                    bibleQuizSAList.Add(node);
                }
            }
            else
            {
                StartCoroutine(IGetQuizSAData());
            }
        }
        else
        {
            StartCoroutine(IGetQuizSAData());
        }
    }
    IEnumerator IGetItemData()
    {
        getDBID = 2;

        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GetItemDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string data = enc.GetString(www.downloadHandler.data);

            if (data.Contains("Success"))
            {
                var N = JSON.Parse(data);
                productList = new List<Item>();
                foreach (var n in N["ItemData"])
                { 
                    Item node = new Item();

                    node.no             = n.Value["item_no"];
                    node.name           = n.Value["item_name"];
                    node.path           = n.Value["item_path"];
                    node.itemType       = (ItemType)n.Value["item_type"].AsInt;
                    node.payment        = (Payment)n.Value["item_payment"].AsInt;
                    node.price          = n.Value["item_price"].AsInt;
                    if(n.Value["item_store"].AsInt == 0)
                        node.store = true;
                    else
                        node.store = false;

                    if (n.Value["item_gender"].AsInt == 0)
                        node.gender = true;
                    else
                        node.gender = false;

                    productList.Add(node);
                }
                StartCoroutine(IGetUserItem());
                workingCoCount -= 1;
            }
            else
            {
                CoCounting(IGetItemData(), 2);
                workingCoCount -= 2;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetItemData(), 2);
            workingCoCount -= 2;
            yield break;
        }
    }
    internal IEnumerator IGetUserItem()
    {
        getDBID = 3;

        WWWForm form = new WWWForm();

        form.AddField("Input_userId", userData.id);

        UnityWebRequest www = UnityWebRequest.Post(GetUserItemUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                //Debug.LogError(N.HasKey("data"));

                userItemList.Clear();

                foreach(var n in N["data"])
                {
                    UserItem node = new UserItem();

                    node.no = n.Value["useritem_no"].AsInt;
                    node.itemId = n.Value["useritem_itemid"].AsInt;
                    node.itemType = (ItemType)n.Value["item_type"].AsInt;
                    
                    if (n.Value["useritem_equip"].AsInt == 0)
                        node.isEquip = false;
                    else
                        node.isEquip = true;

                    if (n.Value["item_gender"].AsInt == 0)
                        node.gender = true;
                    else
                        node.gender = false;

                    userItemList.Add(node);
                }

                FindObjectOfType<PlayerController>().SetAvatar();
                workingCoCount--;
            }
            else
            {
                CoCounting(IGetUserItem(), 1);
                workingCoCount--;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetUserItem(), 1);
            workingCoCount--;
            yield break;
        }
    }
    IEnumerator IGetThemeData()
    {
        getDBID = 6;

        WWWForm form = new WWWForm();

        UnityWebRequest www = UnityWebRequest.Post(GetThemeDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string data = enc.GetString(www.downloadHandler.data);

            if (data.Contains("Success"))
            {
                var N = JSON.Parse(data);
                themeList = new List<Theme>();

                foreach (var n in N["ThemeData"])
                {
                    Theme theme = new Theme();
                    theme.no = n.Value["theme_no"].AsInt;
                    theme.name = n.Value["theme_name"];
                    theme.korName = n.Value["theme_korname"];

                    if (n.Value["theme_store"].AsInt == 0)
                        theme.isStore = true;
                    else
                        theme.isStore = false;

                    theme.payment = (Payment)n.Value["theme_payment"].AsInt;
                    theme.price = n.Value["theme_price"].AsInt;

                    themeList.Add(theme);
                }
                StartCoroutine(IGetUserTheme());
                workingCoCount--;
            }
            else
            {
                CoCounting(IGetThemeData(), 2);
                workingCoCount -= 2;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetThemeData(), 2);
            workingCoCount -= 2;
            yield break;
        }
    }
    internal IEnumerator IGetUserTheme()
    {
        getDBID = 7;

        WWWForm form = new WWWForm();

        form.AddField("Input_userId", userData.id);
        Debug.LogWarning(userData.id);

        //form.AddField("Input_No", userData.no);
        UnityWebRequest www = UnityWebRequest.Post(GetUserThemeUrl, form);

        yield return www.SendWebRequest(); 

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string data = enc.GetString(www.downloadHandler.data);
            if(data.Contains("Success"))
            {
                ThemeDirector themeDirector = FindObjectOfType<ThemeDirector>();

                var N = JSON.Parse(data);
                userThemeList.Clear();
                FriendManager.deskTr.Clear();
                foreach (var n in N["data"])
                {
                    UserTheme userTheme = new UserTheme();

                    userTheme.no = n.Value["usertheme_no"];
                    userTheme.themeId = n.Value["usertheme_themeid"];
                    userTheme.ownerId = n.Value["usertheme_ownerid"];
                    userTheme.level = n.Value["usertheme_level"];
                    if (n.Value["usertheme_equip"].AsInt == 1)
                        userTheme.isEquip = true;
                    else
                        userTheme.isEquip = false;

                    userThemeList.Add(userTheme);

                    if (userTheme.isEquip)
                    {
                        if (themeDirector != null)
                        {
                            themeDirector.SetTheme(userTheme.themeId - 1);
                        }
                    }
                }
                themeDirector.InitDesk();
                workingCoCount--;
                yield break;
            }
            else
            {
                CoCounting(IGetUserTheme(), 1);
                workingCoCount--;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetUserTheme(), 1);
            workingCoCount--;
            yield break;
        }
    }
    public IEnumerator IGetFriendData()
    {
        getDBID = 6;

        WWWForm form = new WWWForm();
        UnityWebRequest www = UnityWebRequest.Post(GetFriendDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {

                var N = JSON.Parse(sz);
                friendList.Clear();

                foreach (var n in N["data"])
                {
                    Friend friend = new Friend();
                    friend.no = n.Value["friend_no"].AsInt;
                    friend.path = n.Value["friend_path"];
                    friend.name = n.Value["friend_name"];
                    friend.price = n.Value["friend_price"].AsInt;
                    friend.payment = (Payment)n.Value["friend_payment"].AsInt;
                    friend.isStore = !(System.Convert.ToBoolean(n.Value["friend_isStore"].AsInt));
                    friend.description = n.Value["friend_description"];
                    friend.characType = (CharacType)n.Value["friend_charactype"].AsInt;

                    friend.specialAbility = (SpecialAbility)n.Value["friend_ability_special"].AsInt;

                    var ability_game_data = JSON.Parse(n.Value["friend_ability_game"]);
                    foreach (var nn in ability_game_data)
                    {
                        if (nn.Value[0] != null || nn.Value[1] != null)
                        {
                            GameAbility gaNode = new GameAbility();

                            gaNode.type = (GameAbilityType)System.Enum.Parse(typeof(GameAbilityType), nn.Key);
                            gaNode.startValue = nn.Value[0];
                            gaNode.endValue = nn.Value[1];

                            int length = 0;
                            if (friend.gameAbility != null)
                                length = friend.gameAbility.Length;
                            
                            GameAbility[] nodeArray = new GameAbility[length];

                            for(int i =0; i < length; i++)
                            {
                                nodeArray[i] = friend.gameAbility[i];
                            }

                            friend.gameAbility = new GameAbility[length + 1];
                            for(int i =0; i < length + 1; i++)
                            {
                                if(i == length)
                                {
                                    friend.gameAbility[i] = gaNode;
                                }
                                else
                                    friend.gameAbility[i] = nodeArray[i];
                            }

                        }
                    }

                    if(friend.name == "아이작")
                    {
                        for(int i = 1; i < totalTestamentsEng.Length; i++)
                        {
                            BibleAbility baNode = new BibleAbility();

                            baNode.sectionName = totalTestamentsEng[i];
                            baNode.sectionNameKor = totalTestaments[i];
                            baNode.sectionIdx = i;
                            baNode.startValue = 10;
                            baNode.endValue = 25;

                            int length = 0;
                            if (friend.bibleAbilitiy != null)
                                length = friend.bibleAbilitiy.Length;
                            BibleAbility[] nodeArray = new BibleAbility[length];

                            for (int j = 0; j < length; j++)
                            {
                                nodeArray[j] = friend.bibleAbilitiy[j];
                            }

                            friend.bibleAbilitiy = new BibleAbility[length + 1];
                            for (int j = 0; j < length + 1; j++)
                            {
                                if (j == length)
                                    friend.bibleAbilitiy[j] = baNode;
                                else
                                    friend.bibleAbilitiy[j] = nodeArray[j];
                            }
                        }
                    }

                    var ability_bible_data = JSON.Parse(n.Value["friend_ability_bible"]);
                    int bibleIdx = 1;
                    foreach(var nn in ability_bible_data)
                    {
                        if(nn.Value[0] != null || nn.Value[1] != null)
                        {
                            BibleAbility baNode = new BibleAbility();
                            baNode.sectionName = nn.Key;
                            baNode.sectionNameKor = totalTestaments[bibleIdx];
                            baNode.sectionIdx = bibleIdx;
                            baNode.startValue = nn.Value[0];
                            baNode.endValue = nn.Value[1];

                            int length = 0;
                            if(friend.bibleAbilitiy != null)
                                length = friend.bibleAbilitiy.Length;
                            BibleAbility[] nodeArray = new BibleAbility[length];

                            for(int i = 0;i<length; i++)
                            {
                                nodeArray[i] = friend.bibleAbilitiy[i];
                            }

                            friend.bibleAbilitiy = new BibleAbility[length + 1];
                            for(int i =0; i<length+1; i++)
                            {
                                if (i == length)
                                    friend.bibleAbilitiy[i] = baNode;
                                else
                                    friend.bibleAbilitiy[i] = nodeArray[i];
                            }
                        }
                        bibleIdx++;
                    }
                    friendList.Add(friend);
                }
                StartCoroutine(IGetUserFriend());
                workingCoCount--;
            }
            else
            {
                CoCounting(IGetFriendData());
                workingCoCount --;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetFriendData());
            workingCoCount --;
            yield break;
        }
    }
    public IEnumerator IGetUserFriend()
    {
        getDBID = 5;

        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", userData.no);
        UnityWebRequest www = UnityWebRequest.Post(GetUserFriendUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                userFriendList.Clear();

                var N = JSON.Parse(sz);
                foreach(var n in N["data"])
                {
                    UserFriend userFriend = new UserFriend();
                    userFriend.no = n.Value["userfriend_no"].AsInt;
                    userFriend.friendId = n.Value["userfriend_friendid"].AsInt;

                    userFriend.ownerId = n.Value["userfriend_ownerid"].AsInt;
                    userFriend.level = n.Value["userfriend_level"].AsInt;
                    userFriend.deskIndex = n.Value["userfriend_deskindex"].AsInt;
                    for(int i =0; i<friendList.Count; i++)
                    {
                        if (userFriend.friendId == friendList[i].no)
                        {
                            userFriend.friend = friendList[i];
                        }
                    }
                    userFriendList.Add(userFriend);
                }
                workingCoCount--;
                CoCounting(IGetThemeData(), 2); // Theme의 SetTheme()함수에서 친구들을 호출하므로 유저테마데이터를 불러왔을 때는 친구데이터 호출이 이미 끝났어야 한다.
            }
            else
            {
                CoCounting(IGetUserFriend());
                workingCoCount--;
                yield break;
            }
        }
        else
        {
            CoCounting(IGetUserFriend());
            workingCoCount--;
            yield break;
        }
    }
    public static string[] quizNumStr = new string[]
    {
        "첫번째 문제입니다.", 
        "두번째 문제입니다.",
        "세번째 문제입니다.",
        "네번째 문제입니다.",
        "다섯번째 문제입니다.",
        "여섯번째 문제입니다.",
        "일곱번째 문제입니다.",
        "여덟번째 문제입니다.",
        "아홉번째 문제입니다.",
        "열번째 문제입니다.",
        "열한번째 문제입니다.",
        "열두번째 문제입니다.",
        "열세번째 문제입니다.",
        "열네번째 문제입니다.",
        "열다섯번째 문제입니다.",
        "열여섯번째 문제입니다.",
        "열일곱번째 문제입니다.",
        "열여덟번째 문제입니다.",
        "열아홉번째 문제입니다.",
        "스무번째 문제입니다.",
    };
    // 그 동안 유저가 푼 퀴즈 정보
    public static IEnumerator IGetUserQuizData()
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_id", userData.id);
        form.AddField("Input_nick", userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GetUserQuizDataUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {

                var N = JSON.Parse(sz);

                userQuizDataList.Clear();
                wrongQuizIds.Clear();

                for(int i =0; i< N.Count; i++)
                {
                    UserQuizData nodeData = new UserQuizData();

                    string sectionName = totalTestamentsEng[i + 1];
                    int count = N[totalTestamentsEng[i + 1]].Count;

                    nodeData.sectionName = sectionName;
                    nodeData.quizIdArray = new int[count];
                    nodeData.quizCorrectArray = new bool[count];

                    if(N[sectionName].Count > 0)
                    {
                        //Debug.LogError(nodeData.sectionName);
                        for (int j =0; j< count; j++)
                        {
                            nodeData.quizIdArray[j] = N[sectionName][j][0];
                            nodeData.quizCorrectArray[j] = System.Convert.ToBoolean(N[sectionName][j][1].AsInt);

                            if (!nodeData.quizCorrectArray[j])
                                wrongQuizIds.Add(nodeData.quizIdArray[j]);

                            //Debug.LogError(nodeData.quizIdArray[j]);
                            //Debug.LogError(nodeData.quizCorrectArray[j]);
                        }
                    }
                    userQuizDataList.Add(nodeData);
                }
            }
        }
    }
    internal IEnumerator IGetUserData()
    {
        getDBID = 1;
        Debug.Log($"[GV.IGetUserData] 시작 | id={userData.id} | nickname={userData.nickName}");
        Debug.LogWarning("유저 정보 불러오는 중...");

        WWWForm form = new WWWForm();
        form.AddField("Input_id", userData.id);
        form.AddField("Input_nickname", userData.nickName);

        UnityWebRequest www = UnityWebRequest.Post(GetUserDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                userData.no = N["data"]["no"];
                userData.nickName = N["data"]["nickname"];
                int level = N["data"]["level"].AsInt;
                userData.level = level;

                userData.exp = N["data"]["exp"];
                userData.talent = N["data"]["talent"];
                userData.heart = N["data"]["heart"];
                userData.CBL = N["data"]["CBL"];
                userData.MCL = N["data"]["MCL"];
                userData.church = N["data"]["church"];
                userData.churchNo = N["data"]["churchNo"].AsInt;
                userData.deskCount = N["data"]["deskCount"];

                userData.totalQuizNum = N["data"]["totalQuizNum"].AsInt;
                userData.dailyQuizNum = N["data"]["dailyQuizNum"].AsInt;

                var clearAchieveList = JSON.Parse(N["data"]["clearAchieveList"]);
                userData.achievementList = new int[clearAchieveList["Achievement"].Count];
                for(int i=0; i<clearAchieveList["Achievement"].Count; i++)
                {
                    userData.achievementList[i] = clearAchieveList["Achievement"][i];
                }

                var keyboard = JSON.Parse(N["data"]["items"]);
                userKeySkins = new int[keyboard["keyboard"].Count];

                for (int i =0; i < userKeySkins.Length; i++)
                {
                    userKeySkins[i] = keyboard["keyboard"][i].AsInt;
                }

                userData.gender     = !System.Convert.ToBoolean(N["data"]["Gender"].AsInt); // 0이면 true(남자), 1이면 false(여자)
                userData.removeAd   = System.Convert.ToBoolean(N["data"]["RemoveAd"].AsInt); // [광고제거] 0이면 비구매, 1이면 구매
                if (N["data"]["FirstAccess"].AsBool == true)
                {
                    isFirstAccess = true;

                    // 오늘 처음 접속
                    playTime = 0;
                    dailyPass = 0;
                    PlayerPrefs.SetFloat("DailyPlayTime_" + userData.id, 0);
                    PlayerPrefs.SetInt("DailyPass_" + userData.id, 0);
                }
                else
                {
                    isFirstAccess = false;

                    // 오늘 접속 기록 불러오기
                    //playTime = N["data"]["PlayTime"];
                    if (PlayerPrefs.HasKey("DailyPlayTime_" + userData.id))
                        playTime   = PlayerPrefs.GetFloat("DailyPlayTime_" + userData.id);
                    if(PlayerPrefs.HasKey("DailyPass_" + userData.id))
                        dailyPass  = PlayerPrefs.GetInt("DailyPass_" + userData.id);
                }

                if(N["data"]["Nonsense"].AsBool == true)
                {
                    // 금일 이미 넌센스 퀴즈 수행함.
                    userData.isNonsense = true;
                }
                else
                {
                    // 금일 아직 넌센스 퀴즈 수행 안함.
                    userData.isNonsense = false;
                }

                Debug.Log($"[GV.IGetUserData] 성공 | level={userData.level} | nickname={userData.nickName}");
                keyboardObj.InitKeySkins();
                GoogleAdmob.Instance.InitAdSystem();
                // 광고제거에 따른 UI배치 함수 호출할 것.
                StartCoroutine(IGetNeedExp());
                StartCoroutine(GetPaymentAmount());
                workingCoCount--;
                Debug.Log($"[GV.IGetUserData] workingCoCount={workingCoCount}");
            }
            else if(sz.Contains("Not Exist"))
            {
                Debug.LogError("[GV.IGetUserData] Not Exist → Application.Quit()");
                Debug.LogWarning("아이디가 존재하지 않음");
                Application.Quit();
                yield break;
            }
            else
            {
                Debug.LogError($"[GV.IGetUserData] 네트워크 오류 → 재시도: {www.error}");
                CoCounting(IGetUserData());
                workingCoCount--;
                yield break;
            }

            // 재화, 레벨, 경험치 새로고침
            //nickNameTxt.text = GlobalValue.userData.nickName;
            //churchTxt.text = GlobalValue.userData.church;
            //levelTxt.text = "Lv " + GlobalValue.userData.level.ToString() + " [" + (((float)GlobalValue.userData.exp / GlobalValue.CalculateNeedExp()) * 100).ToString("F2") + "%]";
            //UpdateUserMoney();
            //expGaugeBar.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.CalculateNeedExp());
            //CBLText.text = "도전 Lv " + GlobalValue.userData.CBL;
        }
        else
        {
            Debug.LogError($"[GV.IGetUserData] 네트워크 오류 → 재시도: {www.error}");
            CoCounting(IGetUserData());
            workingCoCount--;
            yield break;
        }
    }
    // 이번달 총 결제금액    
    public IEnumerator GetPaymentAmount()
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_UserNo", userData.no);
        UnityWebRequest www = UnityWebRequest.Post(GetUserPaymentAmountUrl, form);

        yield return www.SendWebRequest();
        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);
                userData.paymentAmount = N["data"]["PaymentAmount"].AsInt;
            }
        }
    }
    public void GetPaymentAmountDelegate()
    {
        StartCoroutine(GetPaymentAmount());
    }
    public IEnumerator GetAchievementData()
    {
        WWWForm form = new WWWForm();
        form.AddField("lang", LanguageManager.GetLanguageCode());

        UnityWebRequest www = UnityWebRequest.Post(GetAchievementDataUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                foreach (var n in N["data"])
                {
                    AchieveData achieveData = new AchieveData();
                    achieveData.no = n.Value["achieve_no"];
                    
                    achieveData.content = n.Value["achieve_content"];
                    
                    achieveData.achievetype = (AchieveType)System.Enum.Parse(typeof(AchieveType), n.Value["achieve_type"]);
                    achieveData.achieveGoal = n.Value["achieve_goal"].AsInt;
                    
                    achieveData.rewardType = (RewardType)System.Enum.Parse(typeof(RewardType), n.Value["achieve_rewardtype"]);
                    achieveData.rewardCount = n.Value["achieve_rewardcount"].AsInt;
                    achieveData.rewardId = n.Value["achieve_rewardid"].AsInt;

                    achieveData.isDaily = System.Convert.ToBoolean(n.Value["achieve_daily"].AsInt);

                    if(achieveData.isDaily == true) // 일일 도전과제라면
                    {
                        dailyAchievementIdList.Add(achieveData.no, false);
                    }
                    
                    achieveDataList.Add(achieveData);
                }
                // 오늘 처음 접속이라면...
                if(isFirstAccess == true)
                {
                    foreach (KeyValuePair<int, bool> dict in dailyAchievementIdList)
                    {
                        PlayerPrefs.SetInt("DailyAchieve_" + dict.Key + "_" + userData.id, 0);
                    }
                }
                else
                {
                    var keys = dailyAchievementIdList.Keys.ToList();
                    for(int i =0; i < dailyAchievementIdList.Count; i++)
                    {
                        int key = keys[i];
                        if (PlayerPrefs.HasKey("DailyAchieve_" + key + "_" + userData.id))
                        {
                            dailyAchievementIdList[key] = System.Convert.ToBoolean(PlayerPrefs.GetInt("DailyAchieve_" + key + "_" + userData.id));
                        }
                    }
                }
            }
            else
            {
                StartCoroutine(GetAchievementData());
                yield break;
            }
        }
        else
        {
            StartCoroutine(GetAchievementData());
            yield break;
        }
    }
    public static void HapticVibration()
    {
        if(g_Vibration)
            HapticFeedback.MediumFeedback();
    }
    public static void Vibration()
    {
        if(g_Vibration)
        { 
#if UNITY_ANDROID
            Handheld.Vibrate();
#elif UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
    public static IEnumerator IMultipleVibration(int num)
    {
        int count = 0;

        while(true)
        {
            HapticVibration();

            count++;

            if (count >= num)
                yield break;

            yield return new WaitForSeconds(0.2f);
        }
    }
    public void DelegateSendMail(string title, string content, int sender, int[] receiver)
    {
        StartCoroutine(ISendMail(title, content, sender, receiver));
    }
    public IEnumerator ISendMail(string title, string content, int sender, int[] receiver) // -1이면 운영진
    {
        WWWForm form = new WWWForm();
        form.AddField("Input_Title", title);
        form.AddField("Input_Content", content);
        form.AddField("Input_Sender", sender);

        form.AddField("Input_Receiver_Count", receiver.Length);

        for(int i =0; i < receiver.Length; i++)
        {
            form.AddField("Input_Receiver_" + i, receiver[i]);
        }

        UnityWebRequest www = UnityWebRequest.Post(SendMailUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                // 메일 보내기 성공
            }
        }
    }
    // 앱 재실행
    public void Restart()
    {
        string[] endings = new string[]{
        "exe", "x86", "x86_64", "app"
    };
        string executablePath = Application.dataPath + "/../";
        foreach (string file in System.IO.Directory.GetFiles(executablePath))
        {
            foreach (string ending in endings)
            {
                if (file.ToLower().EndsWith("." + ending))
                {
                    System.Diagnostics.Process.Start(file);
                    Application.Quit();
                    return;
                }
            }
        }
    }
    public static string GetUnitString(long val)
    {
        string unitStr = "";

        if(val < 10000)
        {
            unitStr = val.ToString("#,##0");
        }

        // 1만 이상인 경우
        if (val / 10000 > 0)
        {
            long quotient = val / 10000;
            long remain = val % 10000;
            unitStr = quotient + "만 " + remain;
        }

        // 1억 이상인 경우
        if(val / 10000000 > 0)
        {
            long quotient = val / 100000000;
            long remain = val % 100000000;
            remain = val / 10000;
            unitStr = quotient + "억 " + remain + "만";
        }

        // 1조 이상인 경우
        if (val / 1000000000000 > 0)
        {
            long quotient = val / 1000000000000;
            long remain = val % 1000000000000;
            remain = val / 100000000;
            unitStr = quotient + "조 " + remain + "억";
        }

        return unitStr;
    }

    public static void ResizeRect(RectTransform rectTr, float widthRatio)
    {
        float width = 1080 * widthRatio;

        float height = width / rectTr.sizeDelta.x * rectTr.sizeDelta.y;
        rectTr.sizeDelta = new Vector2(width, height);
    }
}