using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemeObj : MonoBehaviour
{
    internal int curLevel = 1;
    public   int maxLevel = 5;

    public ThemeKind themeKind;
    public GameObject[] levelObject; // 레벨에 따라 해금되는 오브젝트
    public Transform[] byDeskObject; // 책상에 따라 해금되는 오브젝트 (상위 오브젝트인 레벨 오브젝트에 영향을 받음 )

    void Start()
    {
        InitTheme();
    }

    public void InitTheme()
    {
        for(int i =0; i < GlobalValue.themeList.Count; i++)
        {
            if (GlobalValue.themeList[i].name == themeKind.ToString())
            {
                for (int j =0; j<GlobalValue.userThemeList.Count; j++)
                {
                    if (GlobalValue.themeList[i].no == GlobalValue.userThemeList[j].themeId)
                    {
                        curLevel = GlobalValue.userThemeList[j].level;
                    }
                }
            }
        }

        for (int i = 0; i < levelObject.Length; i++)
        {
            levelObject[i].SetActive(false);

            if (i < curLevel)
            {
                levelObject[i].SetActive(true);
            }
        }

        for (int i = 0; i < byDeskObject.Length; i++)
        {
            int childCount = byDeskObject[i].childCount;
            for (int j = 0; j < childCount; j++)
            {
                Transform child = byDeskObject[i].GetChild(j);
                child.gameObject.SetActive(false);
                string[] strs = child.name.Split('_');
                int number = int.Parse(strs[1]);
                if (number <= GlobalValue.userData.deskCount)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
    }
}
