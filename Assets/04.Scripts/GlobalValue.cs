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
    None,       // ���� �̽��� ����
    Intro,      // ���� ����
    Ongoing,    // ���� Ǫ����
    Result,     // ���
    End,        // ��� ��� �� Ǯ���� ���
}

public enum BibleSection
{
    None,
    // ����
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
    SongOfSolomon,  // �ư�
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
    Micah,  // �̰�
    Nahum,
    Habakkuk,
    Zephaniah,
    Haggai,
    Zechariah,
    Malachi,
    // �ž�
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
    Peter1, // ���������
    Peter2, // ������ļ�
    John1,
    John2,
    John3,
    Jude,       // ���ټ�
    Revelation  // ���Ѱ�÷�
}

public enum ItemType
{
    hair,
    shirt,      // �� �Դ� ��
    pants,
    shoes,
    tightShirt, // �־� �Դ� ��
    eye,
    lip,
    accessory = 10,
    glasses = 11,
    earing = 12,
    painting = 13,
    effect = 20,
    count,      
}

// ȭ������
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
    internal int possibleLevel; // ���Ű��ɷ���
    internal int levelUpPrice; // �������� ���� �Ҹ���
    internal int maxLevel;
    internal bool store;
    internal bool gender; // true�� ����, false�� ����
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
    internal string     quiz;                               // ����
    internal string[]   objective       = new string[4];    // ������ ����
    internal int        answer          = -1;               // ����
    internal string     addDscp;                            // ���� ���� ������ �߰�����
    internal int        reference;
    internal bool       quizType        = false;            // false�� ������, true�� �ְ���

    internal string[]   saAnswers;
}

public class UserData
{
    internal int    no = 1;
    internal string id = "wjst";
    internal AccountType acType;
    internal string nickName = "ȫ�浿";
    internal int    level = 1;
    internal string church;
    internal int    churchNo = -1;
    internal int    exp = 0;
    internal int    talent = 0;
    internal int    heart = 0;
    internal int    CBL = 1;
    internal int    MCL = 1;

    internal int    deskCount = 1; // �ر��� å�� ��
    internal int    skinColor = 1;
    internal int    eyeColor = 1;
    internal int    lipColor = 1;
    internal int    paymentAmount = 0; // �̹� �� �����ݾ� (�ѵ� 10����)
    // ����   ȹ�� ����
    internal int dailyScore = 0;

    // �̹��� ȹ�� ����
    internal int weeklyScore = 0;

    // ��ü   ȹ�� ����
    internal int totalScore = 0;

    // ��ü Ǭ ���� ��
    internal int totalQuizNum = 0;

    // ���� Ǭ ���� ��
    internal int dailyQuizNum = 0;

    // ���� ���� �޶�Ʈ
    internal int dailyGetTalent = 0;

    // ���� ���� ��Ʈ
    internal int dailyGetHeart = 0;

    internal int[] achievementList;

    internal bool removeAd = false; // ��������
    internal bool gender = false;   // ĳ���� ����

    internal bool isNonsense = false; // �ͼ������� �����ߴ���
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

public class GlobalValue : MonoBehaviour
{
    // ===== Currency UI Event =====
    public static event System.Action OnCurrencyUpdated;
    public static void NotifyCurrencyUpdated() => OnCurrencyUpdated?.Invoke();
    // ==============================

    public AudioMixer bcMixer; // Bible Challange Mixer;
    public AudioMixer doozyMixer;
    
    internal static float appVersion = 1.0f;

    internal static string myPart = "������";
    internal static string myCharName = "Student_B";
    internal static string charStandPath = "Customizing/Stand/";
    internal static string charSitPath = "Customizing/Sit/";

    internal static bool closetUpdate = false;

    internal static int maxDeskCount = 14; // ���� ������ �ִ� å�� ��

    internal static bool g_MuteAudio = false;
    internal static float g_MasterVolume = 1.0f;
    internal static float g_BgmVolume = 1.0f;
    internal static float g_SfxVolume = 1.0f;
    internal static int   g_FontSize = 45;
    internal static bool g_Vibration = true;

    internal const string GetAppVersionUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetAppVersion.php";
    internal const string UpdateRegularData = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateDailyData.php";
    
    internal const string GetBibleQuizRequestUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetBibleQuizRequest.php";
    internal const string GetBibleSADataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetBibleSAData.php";

    internal const string RequestUpdateEndQuiz = "https://wjst4321.mycafe24.com/BibleQuiz/RequestUpdateEndQuiz.php";
    internal const string GetMyInfoDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetMyInfoData.php";
    internal const string GetRankingDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetRankingData.php";
    internal const string GetAchievementDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetAhcievementData.php";

    // ���� ����
    internal const string GetUserDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserData.php";
    internal const string GetUserPaymentAmountUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserPaymentAmount.php";

    internal const string GetUserQuizDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserQuizData.php";
    internal const string UpdateUserQuizDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateUserQuizData.php";
    internal const string GetReferenceDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetReferenceData.php";
    internal const string GetNeedExpUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetNeedExp.php";

    // ����üũ
    internal const string AccountCheckUrl = "https://wjst4321.mycafe24.com/BibleQuiz/AccountCheck.php";

    // ��ū�˻�
    internal const string GoogleAuthTestUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GoogleAuthTest.php";
    internal const string AppleAuthTestUrl  = "https://wjst4321.mycafe24.com/BibleQuiz/AppleAuthTest.php";

    // ���� ���� ����
    internal const string RequestDeleteAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz/DeleteAccount.php";

    // ����ü ���� ��������
    internal const string GetCommunityDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetCommunityData.php";
    // �� ����ü ���� ��������
    internal const string GetMyCommunityDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetMyCommunityDataUrl.php";
    // ����ü ��� ���� ��������
    internal const string GetCommunityMemberDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetCommunityMemberData.php";
    // (��������)����ü ������ �ֱ�
    internal const string ApplyCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/ApplyCommunity.php";
    // (��������)����ü ��ð����ϱ�
    internal const string DirectJoinCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/DirectJoinCommunity.php";

    // (��������)Ư�� ����ü ������� ã�ƺ���
    internal const string GetApplyLogUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetApplyLog.php";
    // (��������)����ü ���� ����ϱ�
    internal const string CancelApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz/CancelApply.php";
    // (��������)��� ����ü ������� ã�ƺ���
    internal const string GetApplyListUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetApplyList.php";
    // ����ü ��� �߹��ϱ�
    internal const string BanMemberUrl = "https://wjst4321.mycafe24.com/BibleQuiz/BanMember.php";
    // ����ü ���� ������Ʈ �ϱ�
    internal const string UpdateCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateCommunity.php";
    // ����ü ���� ���� �����ϱ�
    internal const string ChangeCommunityLeaderUrl = "https://wjst4321.mycafe24.com/BibleQuiz/ChangeCommunityLeader.php";
    // ����ü�� ���� ��������Ʈ �޾ƿ���
    internal const string GetCommunityApplyListUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetCommunityApplyList.php";
    // ���Խ�û�� �����ϱ�
    internal const string AcceptApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz/AcceptApply.php";
    // ���Խ�û�� �����ϱ�
    internal const string ReffuseApplyUrl = "https://wjst4321.mycafe24.com/BibleQuiz/ReffuseApply.php";
    // ����ü Ż���ϱ�
    internal const string LeaveCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/LeaveCommunity.php";
    // ����ü ��ü�ϱ�
    internal const string DissolutionCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/DissolutionCommunity.php";
    // ����ü �̸� �ߺ� �˻�
    internal const string CheckOverlapCommuNameUrl = "https://wjst4321.mycafe24.com/BibleQuiz/CheckOverlapCommuName.php";
    // ����ü �̸� �ߺ� �˻�
    internal const string CreateCommunityUrl = "https://wjst4321.mycafe24.com/BibleQuiz/CreateCommunity.php";
    // ����ü ���� ����ġ, ���ھ� �⿩
    internal const string DevotionToChurchUrl = "https://wjst4321.mycafe24.com/BibleQuiz/DevotionToChurch.php";

    // ������ Data
    internal const string GetItemDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetItemData.php";
    internal const string GetThemeDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetThemeData.php";
    internal const string GetFriendDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetFriendData.php";

    // ���� ������ Data
    internal const string GetUserItemUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserItem.php";
    internal const string GetUserThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserTheme.php";
    internal const string GetUserFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetUserFriend.php";

    internal const string RequestBuyItemUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestBuyItem.php";
    internal const string RequestBuyThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestBuyTheme.php";
    internal const string UpdateSkinColorUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateSkinColor.php";
    internal const string RequestBuyDeskUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestBuyDesk.php";
    internal const string RequestUpgradeThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestUpgradeTheme.php";
    internal const string RequestGrowthFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestGrowthFriend.php";
    internal const string RequestBuyFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestBuyFriend.php";

    internal const string UpdateEquipClothUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateEquipCloth.php";
    internal const string RequestEquipThemeUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RequestEquipTheme.php";

    internal const string UpdateItemLevelUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateItemLevel.php";
    internal const string ResetCLUrl = "https://wjst4321.mycafe24.com/BibleQuiz/ResetCL.php";
    internal const string AssignFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/AssignFriend.php";
    internal const string RemoveAssignFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RemoveAssignFriend.php";

    // ��ũ ���� ���� ��������
    internal const string GetRankUserDataUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetRankUserData.php";
    internal const string GetRankUserFriendUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetRankUserFriend.php";

    // �������� �Ϸ��ϱ�
    internal const string UpdateCompleteAchievementUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateCompleteAchievement.php";

    // ������ ���� ����
    internal const string InsertClothRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz/InsertClothReward.php";
    internal const string InsertThemeRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz/InsertThemeReward.php";
    internal const string InsertFriendRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz/InsertFriendReward.php";
    internal const string RecieveNormalRewardUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RecieveNormalReward.php";

    // TitleManager���� ȸ������ ��� �˻�
    internal const string loginSubmitUrl = "https://wjst4321.mycafe24.com/BibleQuiz/LoginRequest.php";
    internal const string registAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RegistAccountRequest.php";
    internal const string checkOverlapIDUrl = "https://wjst4321.mycafe24.com/BibleQuiz/CheckOverlapID.php";
    internal const string checkOverlapNickUrl = "https://wjst4321.mycafe24.com/BibleQuiz/CheckOverlapNick.php";
    internal const string findPasswordUrl = "https://wjst4321.mycafe24.com/BibleQuiz/FindPasswordRequest.php";
    internal const string setNewPWUrl = "https://wjst4321.mycafe24.com/BibleQuiz/SetNewPasswordRequest.php";
    internal const string registAccountNewUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RegistAccountNew.php";

    // Mail ����
    internal const string GetMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetMail.php";
    internal const string UpdateMailReadUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateMailRead.php";
    internal const string DeleteMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz/DeleteMailUrl.php";
    internal const string SendMailUrl = "https://wjst4321.mycafe24.com/BibleQuiz/SendMail.php";
    internal const string GetHeartUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GetHeart.php";
    
    // �÷��� Ÿ�� ������Ʈ
    internal const string UpdatePlayTimeUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdatePlayTime.php";
    internal const string RestoreAccountUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RestoreAccount.php";
    internal const string AlarmConfirmUrl = "https://wjst4321.mycafe24.com/BibleQuiz/AlarmConfirm.php";

    // ���� ������ ����
    internal const string PurchaseRemoveAdUrl = "https://wjst4321.mycafe24.com/BibleQuiz/PurchaseRemoveAd.php";
    internal const string PurchaseHeartUrl = "https://wjst4321.mycafe24.com/BibleQuiz/PurchaseHeart.php";
    // ������ ����
    internal const string RegistReceiptUrl = "https://wjst4321.mycafe24.com/BibleQuiz/RegistReceipt.php";
    // �г��� �缳��
    internal const string ModifyNicknameUrl = "https://wjst4321.mycafe24.com/BibleQuiz/ModifyNickname.php";

    // ���� ����
    internal const string SubmitCouponUrl = "https://wjst4321.mycafe24.com/BibleQuiz/SubmitCoupon.php";
    internal const string UpdateErrorLogUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateErrorLog.php";
    internal const string UpdateMissionResultUrl = "https://wjst4321.mycafe24.com/BibleQuiz/UpdateMissionResult.php";

    // Ű���� ��Ų �����ϱ�
    internal const string RequestPurchaseKeySkin = "https://wjst4321.mycafe24.com/BibleQuiz/RequestPurchaseKeySkin.php";

    // ���� ��ũ ���� ��������
    internal const string GetRankUserSingle = "https://wjst4321.mycafe24.com/BibleQuiz/GetRankUserSingle.php";

    internal static string[] referenceArray;

    internal static string[] oldTestaments = {  "â����", "��ֱ���", "������", "�μ���", "�Ÿ���", "��ȣ����", "����", "����", "�繫����", "�繫����", "���ձ��", "���ձ���", "�����", "������",
                                                "������", "����̾�", "������", "���", "����", "���", "������", "�ư�", "�̻��", "�����̾�", "�����̾߾ְ�", "������",
                                                "�ٴϿ�", "ȣ����", "�俤", "�Ƹ�", "���ٴ�", "�䳪", "�̰�", "����", "�Ϲڱ�", "���ٳ�", "�а�", "������", "�����" };

    internal static string[] newTestaments = {  "���º���", "��������", "��������", "���Ѻ���", "�絵����", "�θ���", "����������", "�������ļ�", "�����Ƽ�", "�����Ҽ�", "��������", "��λ���",
                                                "����δϰ�����", "����δϰ��ļ�", "��������", "����ļ�", "�𵵼�", "������", "���긮��", "�߰�����", "���������", "������ļ�", "�����ϼ�",
                                                "�����̼�", "���ѻＭ", "���ټ�", "���Ѱ�÷�" };

    internal static string[] totalTestaments = { "������" ,
                                                "â����", "��ֱ���", "������", "�μ���", "�Ÿ���", "��ȣ����", "����", "����", "�繫����", "�繫����", "���ձ��", "���ձ���", "�����", "������",
                                                "������", "����̾�", "������", "���", "����", "���", "������", "�ư�", "�̻��", "�����̾�", "�����̾߾ְ�", "������",
                                                "�ٴϿ�", "ȣ����", "�俤", "�Ƹ�", "���ٴ�", "�䳪", "�̰�", "����", "�Ϲڱ�", "���ٳ�", "�а�", "������", "�����",
                                                "���º���", "��������", "��������", "���Ѻ���", "�絵����", "�θ���", "����������", "�������ļ�", "�����Ƽ�", "�����Ҽ�", "��������", "��λ���",
                                                "����δϰ�����", "����δϰ��ļ�", "��������", "����ļ�", "�𵵼�", "������", "���긮��", "�߰�����", "���������", "������ļ�", "�����ϼ�",
                                                "�����̼�", "���ѻＭ", "���ټ�", "���Ѱ�÷�" };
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

    internal static List<Item> productList = new List<Item>();                // �ǻ��ǰ����Ʈ
    internal static List<Theme> themeList = new List<Theme>();               // �׸� ����Ʈ
    internal static List<Friend> friendList = new List<Friend>();              // ģ�� ����Ʈ
    internal static List<AchieveData> achieveDataList = new List<AchieveData>();// �������� ����Ʈ

    internal static List<Community> communityList = new List<Community>();

    internal static List<UserQuizData> userQuizDataList = new List<UserQuizData>();

    public AudioSource bgmSource;
    public AudioClip[] bgmClips;

    public UIView blackScreen;

    // Daily Data ( �ֱ����ӳ�¥�� �÷��̾��������� ���ؼ� �ٸ��� �ʱ�ȭ�Ǵ� ������ )
    internal static float playTime = 0;
    internal static int dailyPass = 0;

    //public GameObject[] effectPrefabs;
    //public GameObject[] effectUI_Front_Prefabs;
    //public GameObject[] effectUI_Back_Prefabs;

    public AssetReferenceGameObject[] effectPrefabs_Ref;
    public AssetReferenceGameObject[] effectUI_Front_Prefabs_Ref;
    public AssetReferenceGameObject[] effectUI_Back_Prefabs_Ref;

    public KeyboardObj keyboardObj;
    // �ʱ� DB���� ���� �޾ƿ��� ��Ʈ��ũ �۾��� ����Ʈ�� ������ ����
    // ��ν��� �� ����Ʈ�� �۾��� ���������� �����ϴ� �ڷ�ƾ�� ����
    // �۾��� ��� �����ٸ� ���� ���� �Լ����� ����
    internal int workingCoCount = 0;

    internal static int getDBID = 0; // DB���� �����͸� �޾ƿ��� ���� ID (�ε��� ����)
    bool isFirstAccess = true;
    // ���� �������� ���̵� ����Ʈ
    public static Dictionary<int, bool> dailyAchievementIdList = new Dictionary<int, bool>();

    public static int paymentLimit = 100000; // �� �����ѵ�

    internal static int quizChallengeNum = 0; // �� ������ 2�� ���� �������� 0�� �� ���� �߻� (�� �� ���� �� �� �÷� ����)

    internal static int[] userKeySkins; // ������ ������ �ִ� Ű���� ��Ų

    private void Awake()
    {
        workingCoCount = 0;

        blackScreen.gameObject.SetActive(true);

        // Get DB Coroutine �Լ���
        CoCounting(IGetUserData());

        CoCounting(IGetItemData(), 2);
        CoCounting(IGetCommunityData());

        // �׸� ������ ����ģ�������� �ҷ����Ⱑ ������ �����´�.
        CoCounting(IGetFriendData(), 2);

        CoCounting(IGetReferenceData());
        CoCounting(IUpdateRegularData());
        CoCounting(IGetBibleQuizRequest());
        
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
        while (workingCoCount > 0)
        {
            yield return null;
        }

        FindObjectOfType<CamMove>().InitCamOffset();
        GameManager.Instance.NewAlarmConfirm();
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
        { 
            g_FontSize = PlayerPrefs.GetInt("QuizFontSize");
            GameManager.Instance.questionText.fontSize = g_FontSize;

            for (int i = 0; i < GameManager.Instance.objectiveBtns.Length; i++)
            {
                GameManager.Instance.objectiveBtns[i].TextMeshProLabel.fontSize = g_FontSize;
            }

            for(int i =0; i < GameManager.Instance.objectiveBtns_Long.Length; i++)
            {
                GameManager.Instance.objectiveBtns_Long[i].TextMeshProLabel.fontSize = g_FontSize;
            }
        }
        else
        {
            GameManager.Instance.questionText.fontSize = g_FontSize;

            for (int i = 0; i < GameManager.Instance.objectiveBtns.Length; i++)
            {
                GameManager.Instance.objectiveBtns[i].TextMeshProLabel.fontSize = g_FontSize;
            }

            for (int i = 0; i < GameManager.Instance.objectiveBtns_Long.Length; i++)
            {
                GameManager.Instance.objectiveBtns_Long[i].TextMeshProLabel.fontSize = g_FontSize;
            }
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
            // ������ ����
            bcMixer.SetFloat("Master", g_MasterVolume);
            doozyMixer.SetFloat("Master", g_MasterVolume);
            // BGM
            bcMixer.SetFloat("BGM", g_BgmVolume);
            // SFX
            doozyMixer.SetFloat("UIVolume", g_SfxVolume);
        }
        else
        {
            // ������ ����
            bcMixer.SetFloat("Master", -80.0f);
            doozyMixer.SetFloat("Master", -80.0f);
            // BGM
            bcMixer.SetFloat("BGM", -80.0f);
            // SFX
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
            // �켱 ����Ǵ� ������ ���� ����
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

            GameManager.Instance.SetUserProfile();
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
                        // ����ġ
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 0.6f;
                        community.gameAbility[0].endValue = 0.6f;

                        // ����
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 0.5f;
                        community.gameAbility[1].endValue = 0.5f;

                        // �޶�Ʈ
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 1.0f;
                        community.gameAbility[2].endValue = 1.0f;

                        // ��Ʈ
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0f;
                        community.gameAbility[3].endValue = 0f;
                    }
                    else if (community.level == 2)
                    {
                        // ����ġ
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 1.0f;
                        community.gameAbility[0].endValue = 1.0f;

                        // ����
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 1.0f;
                        community.gameAbility[1].endValue = 1.0f;

                        // �޶�Ʈ
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 3.0f;
                        community.gameAbility[2].endValue = 3.0f;

                        // ��Ʈ
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0.2f;
                        community.gameAbility[3].endValue = 0.2f;
                    }
                    else if (community.level == 3)
                    {
                        // ����ġ
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 1.5f;
                        community.gameAbility[0].endValue = 1.5f;

                        // ����
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 2.0f;
                        community.gameAbility[1].endValue = 2.0f;

                        // �޶�Ʈ
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 6.0f;
                        community.gameAbility[2].endValue = 6.0f;

                        // ��Ʈ
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 0.5f;
                        community.gameAbility[3].endValue = 0.5f;
                    }
                    else if (community.level == 4)
                    {
                        // ����ġ
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 2.1f;
                        community.gameAbility[0].endValue = 2.1f;

                        // ����
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 4.0f;
                        community.gameAbility[1].endValue = 4.0f;

                        // �޶�Ʈ
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 10.0f;
                        community.gameAbility[2].endValue = 10.0f;

                        // ��Ʈ
                        community.gameAbility[3] = new GameAbility();
                        community.gameAbility[3].type = GameAbilityType.HeartBonus;
                        community.gameAbility[3].startValue = 1.0f;
                        community.gameAbility[3].endValue = 1.0f;
                    }
                    else if (community.level == 5)
                    {
                        // ����ġ
                        community.gameAbility[0] = new GameAbility();
                        community.gameAbility[0].type = GameAbilityType.ExpBonus;
                        community.gameAbility[0].startValue = 3.0f;
                        community.gameAbility[0].endValue = 3.0f;

                        // ����
                        community.gameAbility[1] = new GameAbility();
                        community.gameAbility[1].type = GameAbilityType.ScoreBonus;
                        community.gameAbility[1].startValue = 8.0f;
                        community.gameAbility[1].endValue = 8.0f;

                        // �޶�Ʈ
                        community.gameAbility[2] = new GameAbility();
                        community.gameAbility[2].type = GameAbilityType.TalentBonus;
                        community.gameAbility[2].startValue = 15.0f;
                        community.gameAbility[2].endValue = 15.0f;

                        // ��Ʈ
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
    // ���������� ���� �ʱ�ȭ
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

                    if(friend.name == "������")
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
                CoCounting(IGetThemeData(), 2); // Theme�� SetTheme()�Լ����� ģ������ ȣ���ϹǷ� �����׸������͸� �ҷ����� ���� ģ�������� ȣ���� �̹� ������� �Ѵ�.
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
        "ù��° �����Դϴ�.", 
        "�ι�° �����Դϴ�.",
        "����° �����Դϴ�.",
        "�׹�° �����Դϴ�.",
        "�ټ���° �����Դϴ�.",
        "������° �����Դϴ�.",
        "�ϰ���° �����Դϴ�.",
        "������° �����Դϴ�.",
        "��ȩ��° �����Դϴ�.",
        "����° �����Դϴ�.",
        "���ѹ�° �����Դϴ�.",
        "���ι�° �����Դϴ�.",
        "������° �����Դϴ�.",
        "���׹�° �����Դϴ�.",
        "���ټ���° �����Դϴ�.",
        "��������° �����Դϴ�.",
        "���ϰ���° �����Դϴ�.",
        "��������° �����Դϴ�.",
        "����ȩ��° �����Դϴ�.",
        "������° �����Դϴ�.",
    };
    // �� ���� ������ Ǭ ���� ����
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
        Debug.LogWarning("���� ���� �ҷ����� ��...");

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

                userData.gender     = !System.Convert.ToBoolean(N["data"]["Gender"].AsInt); // 0�̸� true(����), 1�̸� false(����)
                userData.removeAd   = System.Convert.ToBoolean(N["data"]["RemoveAd"].AsInt); // [��������] 0�̸� �񱸸�, 1�̸� ����
                if (N["data"]["FirstAccess"].AsBool == true)
                {
                    isFirstAccess = true;

                    // ���� ó�� ����
                    playTime = 0;
                    dailyPass = 0;
                    PlayerPrefs.SetFloat("DailyPlayTime_" + userData.id, 0);
                    PlayerPrefs.SetInt("DailyPass_" + userData.id, 0);
                }
                else
                {
                    isFirstAccess = false;

                    // ���� ���� ��� �ҷ�����
                    //playTime = N["data"]["PlayTime"];
                    if (PlayerPrefs.HasKey("DailyPlayTime_" + userData.id))
                        playTime   = PlayerPrefs.GetFloat("DailyPlayTime_" + userData.id);
                    if(PlayerPrefs.HasKey("DailyPass_" + userData.id))
                        dailyPass  = PlayerPrefs.GetInt("DailyPass_" + userData.id);
                }

                if(N["data"]["Nonsense"].AsBool == true)
                {
                    // ���� �̹� �ͼ��� ���� ������.
                    userData.isNonsense = true;
                }
                else
                {
                    // ���� ���� �ͼ��� ���� ���� ����.
                    userData.isNonsense = false;
                }

                keyboardObj.InitKeySkins();
                GoogleAdmob.Instance.InitAdSystem();
                // �������ſ� ���� UI��ġ �Լ� ȣ���� ��.
                StartCoroutine(IGetNeedExp());
                StartCoroutine(GetPaymentAmount());
                workingCoCount--;
            }
            else if(sz.Contains("Not Exist"))
            {
                Debug.LogWarning("���̵� �������� ����");
                Application.Quit();
                yield break;
            }
            else
            {
                CoCounting(IGetUserData());
                workingCoCount--;
                yield break;
            }

            // ��ȭ, ����, ����ġ ���ΰ�ħ
            //nickNameTxt.text = GlobalValue.userData.nickName;
            //churchTxt.text = GlobalValue.userData.church;
            //levelTxt.text = "Lv " + GlobalValue.userData.level.ToString() + " [" + (((float)GlobalValue.userData.exp / GlobalValue.CalculateNeedExp()) * 100).ToString("F2") + "%]";
            //UpdateUserMoney();
            //expGaugeBar.fillAmount = ((float)GlobalValue.userData.exp / (float)GlobalValue.CalculateNeedExp());
            //CBLText.text = "���� Lv " + GlobalValue.userData.CBL;
        }
        else
        {
            CoCounting(IGetUserData());
            workingCoCount--;
            yield break;
        }
    }
    // �̹��� �� �����ݾ�    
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

                    if(achieveData.isDaily == true) // ���� �����������
                    {
                        dailyAchievementIdList.Add(achieveData.no, false);
                    }
                    
                    achieveDataList.Add(achieveData);
                }
                // ���� ó�� �����̶��...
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
    public IEnumerator ISendMail(string title, string content, int sender, int[] receiver) // -1�̸� ���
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
                // ���� ������ ����
            }
        }
    }
    // �� �����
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

        // 1�� �̻��� ���
        if (val / 10000 > 0)
        {
            long quotient = val / 10000;
            long remain = val % 10000;
            unitStr = quotient + "�� " + remain;
        }

        // 1�� �̻��� ���
        if(val / 10000000 > 0)
        {
            long quotient = val / 100000000;
            long remain = val % 100000000;
            remain = val / 10000;
            unitStr = quotient + "�� " + remain + "��";
        }

        // 1�� �̻��� ���
        if (val / 1000000000000 > 0)
        {
            long quotient = val / 1000000000000;
            long remain = val % 1000000000000;
            remain = val / 100000000;
            unitStr = quotient + "�� " + remain + "��";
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