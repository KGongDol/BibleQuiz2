using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GrowthFriendAbilityNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public TextMeshProUGUI abilityText;
    public Image curAbilityGaugeImg;
    public Image nextAbilityGaugeImg;
    public Image fullAbilityGaugeImg;

    internal float curAbilityValue;
    internal float nextAbilityValue;
    internal float fullAbilityValue;
    float fillGaugeSpeed = 0.6f;

    internal float timer;
    bool isPlay = false;
    Coroutine gaugeCo;

    void Start()
    {
        GetComponent<RectTransform>().localScale = Vector2.zero;

        curAbilityGaugeImg.fillAmount = 0;
        nextAbilityGaugeImg.fillAmount = 0;
        fullAbilityGaugeImg.fillAmount = 0;
    }

    private void Update()
    {
        if (timer > 0)
            timer -= Time.deltaTime;

        if (timer <= 0 && isPlay == false)
            StartCoroutine(IPlayAnimOn());

        if (timer <= 0)
        {
            if(gaugeCo == null)
                gaugeCo = StartCoroutine(IFillAmount()); 
        }
    }

    IEnumerator IFillAmount()
    {
        while(true)
        {
            if (fullAbilityGaugeImg.fillAmount < fullAbilityValue)
            {
                fullAbilityGaugeImg.fillAmount += fillGaugeSpeed * Time.deltaTime;
            }
            else
                fullAbilityGaugeImg.fillAmount = fullAbilityValue;

            if (curAbilityGaugeImg.fillAmount < curAbilityValue)
            {
                curAbilityGaugeImg.fillAmount += fillGaugeSpeed * Time.deltaTime;
            }
            else
                curAbilityGaugeImg.fillAmount = curAbilityValue;

            if (nextAbilityGaugeImg.fillAmount < nextAbilityValue)
            {
                nextAbilityGaugeImg.fillAmount += fillGaugeSpeed * Time.deltaTime;
            }
            else
                nextAbilityGaugeImg.fillAmount = nextAbilityValue;

            if(fullAbilityGaugeImg.fillAmount >= fullAbilityValue && curAbilityGaugeImg.fillAmount >= curAbilityValue && nextAbilityGaugeImg.fillAmount >= nextAbilityValue)
            {
                // NextAbilityGauge ±ôºý°Å¸®±â
                StartCoroutine(IBlinkGauge());
                yield break;
            }

            yield return null;
        }
    }

    IEnumerator IBlinkGauge()
    {
        float speed = 1f;
        bool isFadeOn = false;

        while(true)
        {
            // ¾îµÎ¿öÁö±â
            if(isFadeOn == false)
            {
                Color color = nextAbilityGaugeImg.color;
                color.a -= speed * Time.deltaTime;
                nextAbilityGaugeImg.color = color;

                if(color.a <= 0.0f)
                {
                    isFadeOn = true;
                }
            }
            else  // ¹à¾ÆÁö±â
            {
                Color color = nextAbilityGaugeImg.color;
                color.a += speed * Time.deltaTime;
                nextAbilityGaugeImg.color = color;
                if (color.a >= 1.0f)
                {
                    isFadeOn = false;
                }
            }

            yield return null;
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

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
