using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using TMPro;

public class QuizConfirm : MonoBehaviour
{
    public UIButton submitBtn;
    public TextMeshProUGUI challengeLevelText;
    public TextMeshProUGUI quizNumText;

    int quizNum;
    bool trigger = false;

    GameManager gameManager;

    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.8f);

        gameManager = FindObjectOfType<GameManager>();
        quizNum = gameManager.SetBibleQuiz(GlobalValue.userData.CBL);
    }

    void Start()
    {
        submitBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            submitBtn.Interactable = false;
            if(!trigger)
            { 
                trigger = true;
                gameManager.gameState = GameState.Playing;
                
                for(int i =0; i < gameManager.quizLife.Length; i++)
                {
                    gameManager.quizLife[i].SetActive(true);
                }

                GetComponent<UIPopup>().Hide();
                GameObject.Find("MasterCanvas").transform.Find("View - QuizHeader").GetComponent<UIView>().Show();
                GameObject.Find("MasterCanvas").transform.Find("View - QuizFooter").GetComponent<UIView>().Show();
    
                GameObject.Find("MasterCanvas").transform.Find("View - Header").GetComponent<UIView>().Hide();
                GameObject.Find("MasterCanvas").transform.Find("View - Footer").GetComponent<UIView>().Hide();
                GameObject.Find("MasterCanvas").transform.Find("View - Main").GetComponent<UIView>().Hide();
                StartCoroutine(FindObjectOfType<PlayerController>().AvatarMode(false));
                gameManager.SetQuizBuffList();
                gameManager.HideObjectiveBtn();
                gameManager.HideVirtualKeyboard();
                gameManager.skipBtn.gameObject.SetActive(false);
                gameManager.virtualIF.text = "";
                // 퀴즈 시작 이벤트
                for (int i = 0; i < FriendManager.assignedList.Count; i++)
                {
                    // 퀴즈 시작 대사 내뱉게 하기.
                    FriendManager.assignedList[i].StartQuiz();
                }
            }
        });

        quizNumText.text = "풀 문제 수 : " + quizNum + "개";
    }
}
