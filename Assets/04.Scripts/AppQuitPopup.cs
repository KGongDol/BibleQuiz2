using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class AppQuitPopup : MonoBehaviour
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
            Application.Quit();
        });

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GetComponent<UIPopup>().Hide();
        });
    }
}
