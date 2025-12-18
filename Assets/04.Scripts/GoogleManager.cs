using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using TMPro;

public class GoogleManager : MonoBehaviour
{
    public Button loginBtn;
    public TextMeshProUGUI logText;
    public string Token;
    public string Error;
    void Start()
    {
        //Initialize PlayGamesPlatform
        InitializePlayGamesLogin();
        LoginGooglePlayGames();

        loginBtn.onClick.AddListener(() =>
        {
            PrintTokens();
        });
    }

    void InitializePlayGamesLogin()
    {
        PlayGamesPlatform.DebugLogEnabled = true;
        PlayGamesPlatform.Activate();

        var config = new PlayGamesClientConfiguration.Builder().RequestIdToken()
        //.EnableSavedGames() // 게임 진행 상황을 저장할 수 있게 함
        //.WithInvitationDelegate(< callback method >) // 게임이 꺼져 있을 때, 게임 초대 수신을 위한 콜백
        //.WithMatchDelegate(< callback method >) // 게임이 꺼져 있을 때, 턴 기반 매치 알림을 수신을 위한 콜백
        //.RequestEmail() // 플레이어의 이메일 주소를 사용할 수 있도록 요청 + 동의를 요청하는 메시지를 띄움
        .RequestServerAuthCode(false) // 연결된 백엔드 서버 애플리케이션에 전달되고 OAuth 토큰으로 교환될 수 있도록 서버 인증 코드를 생성하도록 요청
        .RequestIdToken() // ID 토큰 생성을 요청(Firebase에서 플레이어를 식별하는 데 사용)
        .Build();
        PlayGamesPlatform.InitializeInstance(config);

    }

    public void LoginGooglePlayGames()
    {
        PlayGamesPlatform.Instance.Authenticate(SignInInteractivity.CanPromptOnce, (result) => {

            if (result == SignInStatus.Success)
            {
                string name = PlayGamesPlatform.Instance.GetUserDisplayName();
                string id = PlayGamesPlatform.Instance.GetUserId();
                string imgUrl = PlayGamesPlatform.Instance.GetUserImageUrl();
                string _authCode = PlayGamesPlatform.Instance.GetServerAuthCode();

                string token = ((PlayGamesLocalUser)PlayGamesPlatform.Instance.localUser).GetIdToken();
                //string token = ((PlayGamesLocalUser)Social.localUser).GetIdToken();

                Debug.Log("----------!! Token : " + token); 
                logText.text = "name : " + name + "\nid : " + id + "\ntoken : " + token;
                //logText.text = "authCode : " + _authCode;
                StartCoroutine(IGetRefreshToken(_authCode));
                //StartCoroutine(IGoogleAuthTest(token));
            }
            else
            {
                logText.text = "Failed ";
            }
        });
    }

    IEnumerator IGetRefreshToken(string code)
    {
        WWWForm form = new WWWForm();
        form.AddField("code", code);

        UnityWebRequest www = UnityWebRequest.Post(GenerateRefreshTokenUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                var N = SimpleJSON.JSON.Parse(sz);
                logText.text = N["data"]["access_token"];
                //logText.text = N["data"];
                //logText.text = "RefreshToken : " + N["data"]["RefreshToken"];
            }
        }
    }

    string GoogleAuthTestUrl = "https://wjst4321.mycafe24.com/BibleQuiz/GoogleAuthTest.php";
    string GetGoogleCodeUrl  = "https://wjst4321.mycafe24.com/BibleQuiz/GetGoogleCode.php";
    string GenerateRefreshTokenUrl  = "https://wjst4321.mycafe24.com/BibleQuiz/GenerateRefreshToken.php";
    IEnumerator IGoogleAuthTest(string token)
    {
        WWWForm form = new WWWForm();

        form.AddField("id_token", token);

        UnityWebRequest www = UnityWebRequest.Post(GoogleAuthTestUrl, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Token is Valid"))
            {
                logText.text = "유효한 토큰 확인!";
            }
            else
            {
                logText.text = "토큰이 유효하지 않음!";
            }
        }
    }

    public void PrintTokens()
    {
        if (PlayGamesPlatform.Instance.localUser.authenticated)
        {
            //유저 토큰 받기 첫번째 방법
            //string _IDtoken = PlayGamesPlatform.Instance.GetIdToken();
            //두번째 방법
            string _IDtoken = ((PlayGamesLocalUser)Social.localUser).GetIdToken();

            //인증코드 받기
            string _authCode = PlayGamesPlatform.Instance.GetServerAuthCode();
            logText.text += "\nauthcode : " + _authCode + "\nidtoken : " + _IDtoken;
            Debug.Log("authcode : " + _authCode + " / " + "idtoken : " + _IDtoken);
        }
        else
        {
            Debug.Log("접속되어있지 않습니다. PlayGamesPlatform.Instance.localUser.authenticated :  fail");
            logText.text += "\n접속되어있지 않습니다. PlayGamesPlatform.Instance.localUser.authenticated :  fail";
        }
    }
    // 아이디 조회해서 


}
