using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CountAnimation : MonoBehaviour
{
    TextMeshProUGUI countText;

    public AnimationCurve scaleCurve;
    public AnimationCurve posYCurve;

    RectTransform rect;

    float timer = 0.0f;
    float speed = 5.0f;

    Vector2 originScale;
    Vector2 originPos;

    int prevCount;

    private void Awake()
    {
        countText = GetComponent<TextMeshProUGUI>();

        rect = GetComponent<RectTransform>();
        originScale = rect.localScale;
        originPos = rect.anchoredPosition;
        rect.localScale = Vector2.zero;
        rect.anchoredPosition = new Vector2(originPos.x, originPos.y - posYCurve.Evaluate(0));
    }

    void Update()
    {
        if(countText.text != prevCount.ToString())
        {
            AnimTrigger();

            prevCount = int.Parse(countText.text);
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime * speed;
            rect.localScale = new Vector2(originScale.x * scaleCurve.Evaluate(timer), originScale.y * scaleCurve.Evaluate(timer));
            rect.anchoredPosition = new Vector2(originPos.x, originPos.y - posYCurve.Evaluate(timer));
        }
    }

    public void AnimTrigger()
    {
        timer = 1.0f;
        rect.localScale = Vector2.zero;
        rect.anchoredPosition = new Vector2(originPos.x, originPos.y - posYCurve.Evaluate(0));
    }
}
