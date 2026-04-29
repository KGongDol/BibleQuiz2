using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Note : MonoBehaviour
{
    public GameObject content;
    public GameObject quizNodeObj;
    public TextMeshProUGUI quizNumText;

    List<Quiz> quizList;

    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }

    void Start()
    {
        quizNumText.text = InitNoteQuiz(GlobalValue.userData.CBL) + " 문항";
        RefreshQuizNode();
    }
    
    int InitNoteQuiz(int p_CL)
    {
        // 1. 도전레벨과 같은 레벨문제 가져오기.
        // 2. 사용자레벨이 높아질수록 도전레벨보다 높은 문제 가져오기.

        // ** 문제 수 => 도전레벨 + 9 **
        //      ex) Lv1 : 10
        //          Lv2 : 11
        //          Lv3 : 12
        //          Lv3 : 13
        //              :
        //              :

        int minLv = p_CL;  // 문제 최소 난이도
        int maxLv = p_CL;  // 문제 최대 난이도
        // int num = GlobalValue.userData.CBL + 9;  // 문항 출제 수
        maxLv += (int)(GlobalValue.userData.level / 100.0f);

        if (minLv > 30)
            minLv = 30;
        if (maxLv > 30) // 최대 난이도 제한
            maxLv = 30;

        quizList = new List<Quiz>();

        int minIndex = -1;   // 최소 난이도 첫번째 퀴즈의 인덱스
        int count = 0;       // 난이도 범위 안의 퀴즈 개수
        int index = 0;

        foreach (Quiz node in GlobalValue.bibleQuizList)
        {
            if ((node.level > maxLv) || (count >= GlobalValue.bibleQuizList.Count - 1))
            {
                break;
            }

            if (node.level >= minLv)
            {
                if (minIndex < 0)
                    minIndex = index;

                count++;
            }

            index++;
        }

        int length = GlobalValue.bibleQuizList.Count; // 총 문제의 수

        if (length - minIndex < count)
            return -1;

        if (minIndex < 0)
            return -1;

        quizList = GlobalValue.bibleQuizList.GetRange(minIndex, count); // 잘라낸 문제
        return quizList.Count;
    }

    void RefreshQuizNode()
    {
        int index = 1;

        foreach(Quiz node in quizList)
        {
            QuizNode quizNode = Instantiate(quizNodeObj, content.transform).GetComponent<QuizNode>();
            quizNode.sectionText.text = GlobalValue.totalTestaments[node.section];
            quizNode.questionText.text = node.quiz;
            quizNode.answerText.text = node.objective[node.answer-1];
            quizNode.referenceText.text = GlobalValue.referenceArray[node.reference];
            quizNode.quizNumText.text = index.ToString();
            index++;
        }
    }
}