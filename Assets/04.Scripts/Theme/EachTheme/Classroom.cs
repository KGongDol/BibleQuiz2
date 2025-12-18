using UnityEngine;
using Doozy.Engine.UI;

public class Classroom : MonoBehaviour
{
    public GameObject nonsenseQuestionMark;
    HeartGenerator heartGeneartor;
    TouchCamera touchCam;
    bool isPossibleNonsense = false;

    // 금일 미션을 아직 수행하지 않았다면...   -> 느낌표
    // 금일 미션을 이미 수행했다면...          -> 물음표
    public SpriteRenderer doneInfoSprite;
    public Sprite[] doneSpr;

    void Start()
    {
        heartGeneartor = FindObjectOfType<HeartGenerator>();
        touchCam = Camera.main.GetComponent<TouchCamera>();
    }

    void Update()
    {
        if(heartGeneartor.graphCtrl.GraphModel.ActiveNode.Name == "Main" || heartGeneartor.graphCtrl.GraphModel.ActiveNode.Name == "Lobby")
        {
            nonsenseQuestionMark.SetActive(true);
            isPossibleNonsense = true;
        }
        else
        {
            nonsenseQuestionMark.SetActive(false);
            isPossibleNonsense = false;
        }

        if(GlobalValue.userData.isNonsense)
        {
            // 금일 이미 넌센스 퀴즈를 수행함
            doneInfoSprite.sprite = doneSpr[1];
        }
        else
        {
            // 금일 아직 넌센스 퀴즈를 수행하지 않음.
            doneInfoSprite.sprite = doneSpr[0];
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (!touchCam.IsPointerOverUIObject())
            {
                Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero, 15.0f);
                if (hit.transform != null)
                {
                    if (hit.transform.tag == "NonsenseBalloon" && isPossibleNonsense)
                    {
                        UIPopup popup = UIPopup.GetPopup("NonsenseQuizPopup");
                        if (popup != null)
                            popup.Show();
                    }
                }
            }
        }
    }
}