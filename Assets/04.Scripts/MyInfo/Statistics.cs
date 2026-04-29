using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Doozy.Engine.UI;

public class Statistics : MonoBehaviour
{
    public GameObject bibleDataPrefab;
    public Transform content;
    public UIButton otBtn;  // 구약 버튼
    public UIButton ntBtn;  // 신약 버튼

    public GameObject oldIndicator;
    public GameObject newIndicator;

    private void Start()
    {
        oldIndicator.SetActive(true);
        newIndicator.SetActive(false);
        OldTestamentDataInit();

        otBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            oldIndicator.SetActive(true);
            newIndicator.SetActive(false);
            OldTestamentDataInit();
        });

        ntBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            oldIndicator.SetActive(false);
            newIndicator.SetActive(true);
            NewTestamentDataInit();
        });
    }

    // 구약 데이터 초기화
    public void OldTestamentDataInit()
    {
        int childCount = content.childCount;

        // 기존 데이터 지우기
        for( int i = 0; i < childCount; i++ )
        {
            Destroy(content.GetChild(i).gameObject);
        }

        for (int i = 0; i < GlobalValue.oldTestaments.Length; i++)
        {
            GameObject node = Instantiate(bibleDataPrefab, content);
            TextMeshProUGUI[] text = node.GetComponentsInChildren<TextMeshProUGUI>();

            // 성경 인덱스 넣기
            text[0].text = GlobalValue.oldTestaments[i];
            text[1].text = "0 개";

            // 유저가 해당 성경 인덱스를 푼 수
            for (int j =0; j < GlobalValue.userQuizDataList.Count; j++)
            {
                if (GlobalValue.userQuizDataList[j].sectionName == GlobalValue.totalTestamentsEng[i+1])
                {
                    text[1].text = GlobalValue.userQuizDataList[j].quizIdArray.Length + " 개";
                    break;
                }
            }
        }
    }

    // 신약 데이터 초기화
    public void NewTestamentDataInit()
    {
        int childCount = content.childCount;

        // 기존 데이터 지우기
        for (int i = 0; i < childCount; i++)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        for (int i = 0; i < GlobalValue.newTestaments.Length; i++)
        {
            GameObject node = Instantiate(bibleDataPrefab, content);
            TextMeshProUGUI[] text = node.GetComponentsInChildren<TextMeshProUGUI>();

            // 성경 인덱스 넣기
            text[0].text = GlobalValue.newTestaments[i];
            text[1].text = "0 개";

            // 유저가 해당 성경 인덱스를 푼 수
            for (int j = 0; j < GlobalValue.userQuizDataList.Count; j++)
            {
                if (GlobalValue.userQuizDataList[j].sectionName == GlobalValue.totalTestamentsEng[i + 40])
                {
                    text[1].text = GlobalValue.userQuizDataList[j].quizIdArray.Length + " 개";
                    break;
                }
            }
        }
    }
}
