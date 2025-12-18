using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GetRewardMsg : MonoBehaviour
{
    public AnimationCurve speedCurve;
    public AnimationCurve fadeCurve;
    public AnimationCurve scaleCurve;
    public TextMeshProUGUI getValueText;
    RectTransform rect;
    float moveSpeed = 100.0f;
    float fadeSpeed = 0.05f;
    float timer = 0.0f;
    float timerSpeed = 0.5f;
    void Start()
    {
        rect = GetComponent<RectTransform>();
        rect.localScale = Vector2.zero;

        StartCoroutine(IPlayAnimOn());
    }

    void Update()
    {
        timer += Time.deltaTime * timerSpeed;

        // 올라가는 메세지
        rect.anchoredPosition += new Vector2(0, moveSpeed * speedCurve.Evaluate(timer)) * Time.deltaTime;

        // 사라지는 메세지
        Color myColor = getValueText.color;
        myColor.a -= fadeSpeed * fadeCurve.Evaluate(timer);
        getValueText.color = myColor;

        if (timer > 1.0f)
            Destroy(gameObject);
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;

        while (true)
        {
            float scale = scaleCurve.Evaluate(timer);
            transform.localScale = Vector2.one * scale;

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
