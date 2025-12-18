//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Photon.Pun;
//using Photon.Realtime;

//public class LobbyManager : MonoBehaviourPunCallbacks
//{
//    public GameObject contentObject;
//    public GameObject roomItem;
//    float limitTimer = 120.0f;
//    ExitGames.Client.Photon.Hashtable myPart = new ExitGames.Client.Photon.Hashtable();

//    private void Awake()
//    {
//        //포톤 클라우드 서버 접속 여부 확인(인게임에서 빠져나온 경우가 있기 때문에...)
//        if (!PhotonNetwork.IsConnected)
//        {
//            //1번, 포톤 클라우드에 접속
//            PhotonNetwork.ConnectUsingSettings();
//            //포톤 서버에 접속시도(지역 서버 접속) -> 사용자 인증 -> 로비 입장 진행
//        }
//    }

//    // Start is called before the first frame update
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (limitTimer > 0.0f)
//            limitTimer -= Time.deltaTime;

//        if(limitTimer <= 0.0f)
//        {
//            UnityEngine.SceneManagement.SceneManager.LoadScene("Title");
//        }
//    }
//    #region 로비 접속
//    //-------------------------------------------------------------------------------------- 로비접속

//    //2번, ConnectUsingSettings() 함수 호출에 대한 서버 접속이 성공하면 호출되는 콜백 함수
//    //PhotonNetwork.LeaveRoom(); 으로 방을 떠날 때도 이 함수가 자동으로 호출된다.
//    public override void OnConnectedToMaster()
//    {   //여기서 Master는 포톤의 지역 서버를 의미한다.
//        Debug.Log("서버 접속 완료");
//        //단순 포톤 서버 접속만 된 상태 (ConnectedToMaster)

//        //3번, 규모가 작은 게임에서는 로비가 보통 하나이고...
//        PhotonNetwork.JoinLobby();
//        //대형 게임인 경우 상급자로비, 중급자로비, 초보자로비 처럼 
//        //로비가 여러개일 수 있다. 
//    }

//    //4번, PhotonNetwork.JoinLobby() 성공시 호출되는 로비 접속 콜백함수
//    public override void OnJoinedLobby()
//    {
//        Debug.Log("로비접속완료");
//        PhotonNetwork.LocalPlayer.NickName = GlobalValue.userData.nickName;
//        myPart.Add("MyPart", GlobalValue.myPart);
//        PhotonNetwork.LocalPlayer.SetCustomProperties(myPart);

//        //무작위로 추출된 방으로 입장
//        //ExitGames.Client.Photon.Hashtable roomProperties =
//        //new ExitGames.Client.Photon.Hashtable() { { "map", 1 }, { "minLevel", 10 } };
//        //PhotonNetwork.JoinRandomRoom(roomProperties, 4);
//        //PhotonNetwork.JoinRandomRoom();
//    }

//    //--------------------------------------------------------------------------------------- 방 접속

//    public void ClickJoinRandomRoom()         //3번 방 입장 요청 버튼 누름
//    {
//        //UnityEngine.SceneManagement.SceneManager.LoadScene("InGame");

//        //로컬 플레이어의 이름을 설정
//        PhotonNetwork.LocalPlayer.NickName = "개발자히히호호";
//        //플레이어 이름을 저장

//        //5번 무작위로 추출된 방으로 입장
//        PhotonNetwork.JoinRandomRoom();
//    }

//    //PhotonNetwork.JoinRandomRoom() 이 함수 실패한 경우 호출되는 콜백 함수
//    public override void OnJoinRandomFailed(short returnCode, string message)
//    {
//        Debug.Log("랜덤 방 참가 실패 (참가할 방이 존재하지 않습니다.)");

//        //룸 생성
//        PhotonNetwork.CreateRoom("MyRoom");
//        // 방이 없을 때는 내가 방을 만들고 입장해 버린다.
//        // ( 5번 랜덤 로그인 시에 서버 역할을 하게 될 Client는 이쪽으로 들어오게 될 것이다.)
//    }

//    //PhotonNetwork.CreateRoom() 이 함수가 성공하면 2번째로 자동으로 호출되는 함수
//    //PhotonNetwork.JoinRoom() 함수가 성공해도 자동으로 호출되는 함수
//    //PhotonNetwork.JoinRandomRoom(); 함수가 성공해도 자동으로 호출되는 함수
//    public override void OnJoinedRoom()
//    {
//        // 서버역할인 경우         [6번 : 방입장]
//        // 클라이언트 역할인 경우  [5번 : 방입장]
//        Debug.Log("방 참가 완료");

//        //씬을 이동하는 동안 포톤 클라우드 서버로부터 네트워크 메시지 수신 중단
//        PhotonNetwork.IsMessageQueueRunning = false;
//        //룸 씬으로 이동하는 코루틴 실행
//        Time.timeScale = 1.0f;  //게임에 들어갈 때는 원래 속도로...
//        LoadingSceneManager.LoadScene("Game");
//        //StartCoroutine(this.LoadGameScene());
//    }

//    //(같은 이름의 방이 있을 때 실패함)
//    public override void OnCreateRoomFailed(short returnCode, string message)
//    {

//    }

//    //룸 씬으로 이동하는 코루틴 함수
//    //IEnumerator LoadGameScene() // 최종 게임 씬 로딩 --> 6번 or 5번
//    //{
//    //    //씬을 이동하는 동안 포톤 클라우드 서버로부터 네트워크 메시지 수신 중단
//    //    PhotonNetwork.IsMessageQueueRunning = false;
//    //    //백그라운드로 씬 로딩

//    //    Time.timeScale = 1.0f;  //게임에 들어갈 때는 원래 속도로...

//    //    //AsyncOperation ao = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Game");
//    //    //UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("GameScene");

        

//    //    yield return ao;
//    //}
//    #endregion

//    #region 방 리스트
//    // 생성된 방 목록이 변경됐을 때 호출되는 콜백 함수
//    // 방 리스트 갱신은 로비에서만 가능하다.
//    // 내가 로비로 진입할 때도 OnRoomListUpdate() 함수를 받고
//    // 누군가 방을 새로 만들거나 방이 파괴될 때도 OnRoomListUpdate() 함수를 받는다.
//    // A가 로비에서 대기하고 있는데 B가 방을 만들고 들어가면 OnRoomListUpdate() 가 로비에서 대기하고 있었던 A쪽에서 호출된다.
//    // B가 방을 만들면서 들어갈 때는 roomList[i].RemoveFromList == false 될 것이다.
//    // B가 방을 떠나면서 방이 제거되야 할 때 roomList[i].RemoveFromList == true가 될 것이다.
//    // A가 로그아웃 (포톤서버에 접속끊기) 했다가 다시 로비까지 들어 올 때도 OnRoomListUpdate() 함수를 받게 된다.

//    List<RoomInfo> myList = new List<RoomInfo>();
//    public override void OnRoomListUpdate(List<RoomInfo> roomList)
//    {
//        int roomCount = roomList.Count;

//        for(int i =0; i < roomCount; i++)
//        {
//            if(!roomList[i].RemovedFromList)    // 제거될 방이 아니라면 ( 유효한 방이라면 )
//            {
//                if (!myList.Contains(roomList[i]))                      
//                    myList.Add(roomList[i]);                            // 기존에 없던 방이면 새로 추가
//                else
//                    myList[myList.IndexOf(roomList[i])] = roomList[i];  // 기존에 있던 방이면 정보 갱신
//            }
//            // 위 if문에서 걸러지면 자동으로 RemovedFromList가 true라는 뜻이고 else if 의 조건문은 기존에 있던 방인지를 검사하는 것이다.
//            else if(myList.IndexOf(roomList[i]) != -1) // RemovedFromList가 true이고 기존에 있는 방이라면    만약 인덱스값이 -1이라면 목록에 없던 것.
//            {
//                myList.RemoveAt(myList.IndexOf(roomList[i]));
//            }
//        }

//        // 방 목록을 다시 받았을 때 갱신하기 위해 기존에 생성된 RoomItem을 삭제
//        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("RoomItem"))
//            Destroy(obj);

//        // 스크롤 영역 초기화
//        contentObject.GetComponent<RectTransform>().sizeDelta = Vector2.zero;

//        for(int i = 0; i<myList.Count; i++)
//        {
//            GameObject room = (GameObject)Instantiate(roomItem);
//            // 생성한 RoomItem 프리팝의 Parent를 지정
//            room.transform.SetParent(contentObject.transform, false);

//            // 생성한 RoomItem에 표시하기 위한 텍스트 정보 전달
//            RoomData roomData = room.GetComponent<RoomData>();
//            roomData.roomName = myList[i].Name;
//            roomData.connectPlayer = myList[i].PlayerCount;
//            roomData.maxPlayer = myList[i].MaxPlayers;

//            // 텍스트 정보를 표시
//             roomData.DisplayRoomData(myList[i].IsOpen);
//             // RoomItem의 Button 컴포넌트에 클릭 이벤트를 동적으로 연결
//             // roomData.GetComponent<UnityEngine.UI.Button>().onClick.AddListener( delegate { OnClickRoomItem(roomData.roomName); } );
//        }
//    }

//    // RoomItem이 클릭되면 호출될 이벤트 연결 함수
//    public void OnClickRoomItem(string roomName)
//    {
//        // 닉네임 설정
//        // PhotonNetwork.LocalPlayer.NickName = userId.text;

//        PhotonNetwork.JoinRoom(roomName);
//    }
//    #endregion

//#if UNITY_EDITOR
//    void OnGUI()
//    {
//        //현재 포톤의 상태를 string으로 리턴해 주는 함수
//        string a_str = PhotonNetwork.NetworkClientState.ToString();
//        GUI.Label(new Rect(10, 1, 1500, 60),
//                    "<color=#00ff00><size=35>" + a_str + "</size></color>");
//    }
//#endif
//}