using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarningMessageFade : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public AnimationCurve fadeCurve;

    public TextMeshProUGUI warningMsg;
    RectTransform rect;

    float moveSpeed = 100.0f;
    float fadeSpeed = 0.05f;
    float timer = 0.0f;
    float timerSpeed = 0.5f;
    private void Start()
    {
        rect = GetComponent<RectTransform>();    
    }

    void Update()
    {
        timer += Time.deltaTime * timerSpeed;

        // 올라가는 메세지
        rect.anchoredPosition += new Vector2(0, moveSpeed * speedCurve.Evaluate(timer)) * Time.deltaTime;

        // 사라지는 메세지
        Color myColor = warningMsg.color;
        myColor.a -= fadeSpeed * fadeCurve.Evaluate(timer);
        warningMsg.color = myColor;

        if (timer > 1.0f)
            Destroy(gameObject);
    }
}
