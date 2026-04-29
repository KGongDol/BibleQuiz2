using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using UnityEngine.Networking;
using SimpleJSON;

public class ThemeUI : MonoBehaviour
{
    internal int curLevel = 3;
    public int maxLevel = 5;

    public GameObject[] levelObject; // 레벨에 따라 해금되는 오브젝트
    public Transform[] byDeskObject; // 책상에 따라 해금되는 오브젝트 (상위 오브젝트인 레벨 오브젝트에 영향을 받음 )
    public Transform deskGroup;
    public ThemeKind themeKind;

    public float friendPosX;
    public float friendPosY;
    public float friendScaleX = 1.0f;
    public float friendScaleY = 1.0f;
    internal UserTheme userTheme;
    // Growth.cs에서도 테마 업그레이드시 InitTheme을 호출해주기 때문에 옷장인 상태와 아닌 상태에서 각각 필요한 코드를 실행시키기 위해.
    public bool isCloset = true;

    public UIView myView;
    // 테마 세팅하기.
    public Theme InitTheme()
    {
        // 유저가 가지고 있는 테마인지 조사
        bool isExist = false;
        Theme theme = null;
        for (int i = 0; i < GlobalValue.userThemeList.Count; i++)
        {
            for (int j = 0; j < GlobalValue.themeList.Count; j++)
            {
                // 유저가 가지고 있는 테마라면...
                if (GlobalValue.userThemeList[i].themeId == GlobalValue.themeList[j].no)
                {
                    // 어떤 테마인지...
                    if (GlobalValue.themeList[j].name == themeKind.ToString())
                    {
                        theme = GlobalValue.themeList[j];
                        isExist = true;
                        userTheme = GlobalValue.userThemeList[i];
                        curLevel = userTheme.level;

                        // 장착중인 테마라면...
                        if (userTheme.isEquip)
                        {
                            // ClosetFriend에서 호출했다면...
                            if (!isCloset)
                            {
                                myView.Show();
                                //gameObject.SetActive(true);
                            }
                        }
                        else
                        {
                            // ClosetFriend에서 호출했다면...
                            if (!isCloset)
                            {
                                myView.Hide();
                                //gameObject.SetActive(false);
                                return null;
                            }
                        }

                        if (isCloset)
                            gameObject.SetActive(true);
                    }
                }
            }
        }

        // 가지고 있지 않은 테마라면 보여주지 않는다.
        if (isExist == false)
        {
            //gameObject.SetActive(false);
            return null;
        }

        for (int i = 0; i < levelObject.Length; i++)
        {
            levelObject[i].SetActive(false);

            string[] strs = levelObject[i].name.Split('_');
            int level = int.Parse(strs[1]);
            if (level <= userTheme.level)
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

        int deskCount = deskGroup.childCount;

        for (int i = 0; i < deskCount; i++)
        {
            Transform desk = deskGroup.GetChild(i);
            desk.gameObject.SetActive(false);

            if (i < GlobalValue.userData.deskCount)
            {
                desk.gameObject.SetActive(true);
            }
        }

        return theme;
    }
}