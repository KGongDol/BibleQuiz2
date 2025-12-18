//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Doozy.Engine.UI;
//using TMPro;
//using Photon.Pun;
//using Photon.Realtime;

//public class CreateRoomPopup : MonoBehaviour
//{
//    public UIButton createBtn;
//    public TMP_InputField roomNameText;
//    // Start is called before the first frame update
//    void Start()
//    {
//        createBtn.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            string roomName = roomNameText.text;

//            // 방 이름이 없거나 Null일 경우
//            if(string.IsNullOrEmpty(roomNameText.text))
//            {
//                roomName = "도전 성경 골든벨!";
//            }

//            // 로컬 플레이어의 이름을 설정, IsMine은 포톤뷰를 통해서 접근하는 것이고 LocalPlayer는 포톤뷰를 통하지 않고 로컬을 통해서 접근

//            // 생성할 방의 조건 설정
//            RoomOptions options = new RoomOptions(); // Photon.Realtime;
//            options.IsOpen = true;      // 입장 가능 여부
//            options.IsVisible = true;   // 로비 노출 여부
//            options.MaxPlayers = 20;    // 방에 입장할 수 있는 최대 접속자 수

//            // 지정한 조건에 맞는 방 생성 함수
//            PhotonNetwork.CreateRoom(roomName, options, TypedLobby.Default);
//        });
//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }
//}
