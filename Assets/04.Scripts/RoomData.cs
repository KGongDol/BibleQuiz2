//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;
//using Doozy.Engine.UI;

//public class RoomData : MonoBehaviour
//{
//    internal string roomName = "";
//    internal int connectPlayer = 0;
//    internal int maxPlayer = 0;

//    public TextMeshProUGUI textRoomName;

//    // 룸 접속자 수와 최대 접속자 수를 표시할 Text UI 항목
//    public TextMeshProUGUI textConnectInfo;

//    internal string readyPlayer = "";

//    // Start is called before the first frame update
//    void Start()
//    {
//        LobbyManager lobbyManager = FindObjectOfType<LobbyManager>();

//        GetComponentInChildren<UIButton>().OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            lobbyManager.OnClickRoomItem(roomName);
//        });
//    }

//    // Update is called once per frame
//    void Update()
//    {
        
//    }

//    public void DisplayRoomData(bool a_IsOpen)
//    {
//        if(a_IsOpen)
//        {
//            textRoomName.color = new Color32(0, 0, 0, 255);
//            textConnectInfo.color = new Color32(0, 0, 0, 255);
//        }
//        else
//        {
//            textRoomName.color = new Color32(0, 0, 255, 255);
//            textConnectInfo.color = new Color32(0, 0, 255, 255);
//        }

//        textRoomName.text = roomName;
//        textConnectInfo.text = connectPlayer.ToString() + " / " + maxPlayer.ToString();
//    }
//}
