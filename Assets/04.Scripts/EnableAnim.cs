using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnableAnim : MonoBehaviour
{
    public AnimationCurve animCurve;
    public float playTimer = 0;
    Vector2 originScale;
    
    Coroutine myCo;
    
    public bool isPosUP = false; // 위로 올라가게 할 것인가 말 것인가
    RectTransform rect;

    // 위로 올라가는 효과
    float moveSpeed = 100.0f;
    public AnimationCurve speedCurve;
    float timer = 0.0f;
    float fadeSpeed = 0.5f;
    Image myImg;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        myImg = GetComponent<Image>();
        originScale = rect.localScale;
    }

    private void OnEnable()
    {
        rect.localScale = Vector2.zero;
        StartCoroutine(IPlayAnimOn());
    }

    private void Update()
    {
        if (isPosUP)
        {
            rect.anchoredPosition += new Vector2(0, moveSpeed * speedCurve.Evaluate(timer)) * Time.deltaTime;
            // 사라지는 메세지
            Color myColor = myImg.color;
            myColor.a -= fadeSpeed * speedCurve.Evaluate(timer) * Time.deltaTime;
            myImg.color = myColor;
            if (myImg.color.a <= 0.0f)
                Destroy(gameObject);
        }
    }

    public void DelegateGainEffectCo()
    {
        if (myCo != null)
            StopCoroutine(myCo);

        myCo = StartCoroutine(IGainEffect());
    }

    public void DelegateStopGainEffectCo()
    {
        if (myCo != null)
            StopCoroutine(myCo);

        transform.localScale = originScale;
    }

    public IEnumerator IGainEffect()
    {
        float timer = 0.8f;

        while(true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = originScale * scale;

            if (timer > 1.0f)
                timer = 0.7f;

            timer += Time.deltaTime * 3.0f;
            yield return null;
        }
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;

        if (SoundManager.instance != null)
        {
            if (SoundManager.instance.GetPlayCountByType(SFX.dialogueMsg) < 4)
                SoundManager.instance.PlaySFXSoundByInterval(SFX.dialogueMsg);
        }

        while (true)
        {
            if (playTimer > 0)
            {
                playTimer -= Time.deltaTime;
                yield return null;
                continue;
            }

            float scale = animCurve.Evaluate(timer);
            transform.localScale = originScale * scale;

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
