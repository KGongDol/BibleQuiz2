using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;
using TMPro;

public class RemoveAdConfirm : MonoBehaviour
{
    public UIButton okBtn;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI guideText;
    public RectTransform containerRect;
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.9f);
    }
    void Start()
    {
        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("02.Title");
            UIPopup popup = GetComponent<UIPopup>();
            popup.Hide();
            Destroy(GameObject.Find("MasterCanvas"));
        });  
    }
}