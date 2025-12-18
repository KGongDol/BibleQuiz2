using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonAnimation : MonoBehaviour
{
    bool onAnim = false;
    public AnimationCurve onEnableScale;
    public AnimationCurve onEnablePosY;
    float timer = 0.0f;
    RectTransform rect;
    Vector2 originScale;
    Vector2 originPos;
    float speed = 3.0f;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        originScale = rect.localScale;
        originPos = rect.anchoredPosition;

        rect.localScale = Vector2.zero;
        rect.anchoredPosition = new Vector2(originPos.x, originPos.y * onEnablePosY.Evaluate(0));
    }

    public void OnEnable()
    {
        OnEnableAnimTrigger();
    }

    private void OnDisable()
    {
        rect.localScale = Vector2.zero;
        rect.anchoredPosition = new Vector2(originPos.x, originPos.y * onEnablePosY.Evaluate(0));
    }

    private void Update()
    {
        if(onAnim)
        {
            timer += Time.deltaTime * speed;
            rect.localScale = new Vector2(originScale.x * onEnableScale.Evaluate(timer), originScale.y * onEnableScale.Evaluate(timer));
            rect.anchoredPosition = new Vector2(originPos.x, originPos.y * onEnablePosY.Evaluate(timer));
        }

        if(timer > 1.0f)
        {
            onAnim = false;
        }
    }

    void OnEnableAnimTrigger()
    {
        timer = 0.0f;
        onAnim = true;
    }
}
