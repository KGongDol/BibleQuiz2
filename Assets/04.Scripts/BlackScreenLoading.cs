using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BlackScreenLoading : MonoBehaviour
{
    public TextMeshProUGUI guideText;
    float timer = 0.2f;
    string points = ".";
    int pointsIdx = 1;
    string guideStr = "";
    public Image gaugeImg;

    float restartTimer = 10.0f;
    void Start()
    {
        
    }

    private void Update()
    {
        if (restartTimer > 0.0f)
            restartTimer -= Time.deltaTime;
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("03.Game");


        if(timer >= 0)
        {
            timer -= Time.deltaTime;
        }    

        if(timer < 0)
        {
            timer = 0.4f;

            pointsIdx++;

            if (pointsIdx > 3)
                pointsIdx = 1;

            if (pointsIdx == 1)
            {
                points = ".";
            }
            else if (pointsIdx == 2)
            {
                points = "..";
            }
            else if (pointsIdx == 3)
            {
                points = "...";
            }

            guideText.text = guideStr + points;
        }

        switch(GlobalValue.getDBID)
        {
            case 1:
                guideStr = "유저 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 2:
                guideStr = "의상 데이터를 받아오는 중입니다";

                guideText.text = guideStr + points;
                break;
            case 3:
                guideStr = "유저가 보유중인 의상 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 4:
                guideStr = "공동체 목록을 불러오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 5:
                guideStr = "친구 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 6:
                guideStr = "유저가 보유중인 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 7:
                guideStr = "테마 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 8:
                guideStr = "유저가 보유중인 테마 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 9:
                guideStr = "퀴즈 참조 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 10:
                guideStr = "주간 점수 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
            case 11:
                guideStr = "퀴즈 데이터를 받아오는 중입니다";
                guideText.text = guideStr + points;
                break;
        }

        gaugeImg.fillAmount = (float)(GlobalValue.getDBID - 1) / 10.0f;
    }
}
