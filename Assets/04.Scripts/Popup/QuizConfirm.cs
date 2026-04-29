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
    public GameObject loadingPanel;

    int quizNum;
    bool trigger = false;

    GameManager gameManager;

    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.8f);

        gameManager = GameManager.Instance;
        trigger = false;
        StartCoroutine(LoadQuiz());
    }

    IEnumerator LoadQuiz()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);
        submitBtn.Interactable = false;

        yield return null; // 한 프레임 대기 (로딩 패널이 먼저 렌더링되도록)

        quizNum = gameManager.SetBibleQuiz(GlobalValue.userData.CBL);
        quizNumText.text = LocalizationTable.Get("game.quiz.num_fmt", quizNum);

        if (loadingPanel != null) loadingPanel.SetActive(false);
        submitBtn.Interactable = true;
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
    }
}
