using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public TextMeshProUGUI abilityText;
    public Image abilityImg;

    public Image expectFullAbility;
    public Image curAbility;
    internal float timer = 0;
    bool isPlay = false;

    internal float fullValue;
    internal float startValue;
    float fillGaugeSpeed = 0.8f;

    private void Start()
    {
        GetComponent<RectTransform>().localScale = Vector2.zero;
        expectFullAbility.fillAmount = 0;
        curAbility.fillAmount = 0;

        fullValue *= 2;
        startValue *= 2;
    }
    private void Update()
    {
        if (timer > 0)
            timer -= Time.deltaTime;

        if (timer <= 0 && isPlay == false)
            StartCoroutine(IPlayAnimOn());

        if(timer <= 0)
        {
            if(expectFullAbility.fillAmount < fullValue)
            {
                expectFullAbility.fillAmount += (fillGaugeSpeed * Time.deltaTime);
            }
            if(curAbility.fillAmount < startValue)
            {
                curAbility.fillAmount += (fillGaugeSpeed * Time.deltaTime);
            }
        }
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;
        isPlay = true;

        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 10.0f;
            yield return null;
        }
    }
}
