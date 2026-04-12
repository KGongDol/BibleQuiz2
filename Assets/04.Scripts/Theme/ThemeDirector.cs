using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ThemeDirector : MonoBehaviour
{
    public GameObject[] themeObj;
    public GameObject[] deskPrefabs;
    public GameObject[] deskObj;
    internal static UserTheme userTheme;

    public SpriteRenderer teacherSR;
    public Sprite[] teacherSpr;
    public void SetTheme(int idx)
    {
        int childCount = transform.childCount;

        for (int i =0; i<GlobalValue.userThemeList.Count; i++)
        {
            if (GlobalValue.userThemeList[i].themeId == (idx+1))
            {
                userTheme = GlobalValue.userThemeList[i];
            }
        }

        string themeName = "";
        for(int i =0; i < GlobalValue.themeList.Count; i++)
        {
            if(GlobalValue.themeList[i].no == (idx+1))
            {
                themeName = GlobalValue.themeList[i].name;
            }
        }

        for(int i =0; i<childCount; i++)
        {
            Addressables.ReleaseInstance(transform.GetChild(i).gameObject);
            Destroy(transform.GetChild(i).gameObject);
        }

        teacherSR.sprite = teacherSpr[idx];

        Addressables.InstantiateAsync("LobbyTheme/Theme_" + themeName + ".prefab", transform).Completed += (obj) =>
        {
            if (obj.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError("[ThemeDirector] 테마 프리팹 로드 실패: " + themeName + " / " + obj.OperationException);
                return;
            }
        };
        //Instantiate(themeObj[idx], transform);

        FriendManager.ClearFriendsByChangeTheme();

        for (int i =0; i < deskObj.Length; i++)
        {
            int deskChild = deskObj[i].transform.childCount;
            for(int j = 0; j< deskChild; j++)
            {
                Destroy(deskObj[i].transform.GetChild(j).gameObject);
            }

            GameObject node = Instantiate(deskPrefabs[idx], deskObj[i].transform);
            FriendManager.deskTr.Add(node.transform);
        }
        FindObjectOfType<FriendManager>().InitFriend();
    }

    public void InitDesk()
    {
        for (int i = 0; i < deskObj.Length; i++)
        {
            deskObj[i].SetActive(false);

            if (i < GlobalValue.userData.deskCount)
            {
                deskObj[i].SetActive(true);
            }
        }
    }
}
