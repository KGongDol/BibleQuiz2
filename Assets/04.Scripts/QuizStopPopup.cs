using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class QuizStopPopup : MonoBehaviour
{
    public UIButton okBtn;
    public UIButton cancelBtn;
    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.8f);
    }
    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            okBtn.Interactable = false;

            GameManager gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            gameManager.EmptyText();
            gameManager.PlayLobbyBGM();
            // 변수 초기화
            gameManager.earnExp = 0;
            gameManager.earnScore = 0;
            gameManager.earnTalent = 0;
            gameManager.gameState = GameState.Ready;
            gameManager.prevGameState = GameState.Ready;
            gameManager.quizState = QuizState.None;
            gameManager.prevQuizState = QuizState.None;
            gameManager.inCorrect = 0;
            gameManager.quizIndex = 0;
            gameManager.readyTimerText.text = "";
            gameManager.ClearSAKeyword();
            gameManager.virtualIF.text = "";
            gameManager.HideVirtualKeyboard();

            int cLevel = GlobalValue.userData.CBL - 1;
            int remain = 0;
            if (cLevel > 30)
            {
                remain = cLevel - 30;
                cLevel = 30;
            }
            if (cLevel < 1)
                cLevel = 1;
            if (cLevel >= 30)
                gameManager.CBLText.text = "Lv Max" + "(+" + remain + ")";
            else
                gameManager.CBLText.text = LocalizationTable.Get("game.quiz.challenge_level_fmt", GlobalValue.userData.CBL);

            for(int i=0; i < FriendManager.assignedList.Count; i++)
            {
                FriendManager.assignedList[i].myText.color = Color.black;
                FriendManager.assignedList[i].myText.fontStyle = TMPro.FontStyles.Normal;
            }
            StartCoroutine(FindObjectOfType<PlayerController>().AvatarMode(true));
            GetComponent<UIPopup>().Hide();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }
}
