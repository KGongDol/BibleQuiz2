using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class DeleteAccountAlarm : MonoBehaviour
{
    public UIButton okBtn;
    public RectTransform containerRect;

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 로그아웃 진행
            PlayerPrefs.DeleteKey("AutoLogin_ID");
            PlayerPrefs.DeleteKey("AutoLogin_PW");
            PlayerPrefs.DeleteKey("AutoLogin");

            UnityEngine.SceneManagement.SceneManager.LoadScene("02.Title");

            UIPopup popup = GetComponent<UIPopup>();
            popup.Hide();

            Destroy(GameObject.Find("MasterCanvas"));
            // 로그아웃이 완료되면 타이틀 화면으로...
        });
    }
}
