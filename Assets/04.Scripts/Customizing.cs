//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using Doozy.Engine.UI;

//public class Customizing : MonoBehaviour
//{
//    string spriteName = "H4_C3";
//    int hairIndex = 4;
//    int clothIndex = 3;
//    Sprite myCharacter;
//    public Image showImg;

//    public UIButton hairLeftArrow;
//    public UIButton hairRightArrow;
//    public UIButton clothLeftArrow;
//    public UIButton clothRightArrow;

//    public VirtualKeyboard virtualKeyboard;
//    public InputField partIF;
//    public Text partText;
//    public InputField nameIF;

//    public UIButton confirmBtn;
//    // Start is called before the first frame update
//    void Start()
//    {
//        Sprite mySprite = Resources.Load<Sprite>(GlobalValue.charStandPath + spriteName +"_N");
//        showImg.sprite = mySprite;

//        hairLeftArrow.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            // 머리 왼쪽 이동
//            hairIndex--;
//            if (hairIndex < 1)
//                hairIndex = 4;

//            SetString();
//            ShowImageRefresh();
//        });

//        hairRightArrow.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            // 머리 오른쪽 이동
//            hairIndex++;
//            if (hairIndex > 4)
//                hairIndex = 1;

//            SetString();
//            ShowImageRefresh();
//        });

//        clothLeftArrow.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            // 복장 왼쪽 이동
//            clothIndex--;
//            if (clothIndex < 1)
//                clothIndex = 4;

//            SetString();
//            ShowImageRefresh();
//        });

//        clothRightArrow.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            // 복장 오른쪽 이동
//            clothIndex++;
//            if (clothIndex > 4)
//                clothIndex = 1;

//            SetString();
//            ShowImageRefresh();
//        });

//        confirmBtn.OnClick.OnTrigger.Event.AddListener(() =>
//        {
//            //if (ConfirmPart() == false)
//            //    return;

//            //GlobalValue.myPart = partIF.text;
//            //GlobalValue.nickName = nameIF.text;
//            GlobalValue.myCharName = spriteName;

//            LoadingSceneManager.LoadScene("Game");
//        });
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if(partIF.isFocused)
//        {
//            virtualKeyboard.TextInputBox = partIF.GetComponent<VirtualTextInputBox>();
//        }
//        if(nameIF.isFocused)
//        {
//            virtualKeyboard.TextInputBox = nameIF.GetComponent<VirtualTextInputBox>();
//        }
//    }

//    void SetString()
//    {
//        spriteName = "H" + hairIndex + "_C" + clothIndex;
//    }

//    void ShowImageRefresh()
//    {
//        showImg.sprite = Resources.Load<Sprite>(GlobalValue.charStandPath + spriteName + "_N");
//    }

//    bool ConfirmPart()
//    {
//        if(partIF.text != "중등부" && partIF.text != "청년부" && partIF.text != "고등부")
//        {
//            partText.color = Color.red;
//            return false;
//        }

//        return true;
//    }
//}
