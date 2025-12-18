using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleReact : MonoBehaviour
{
    public AnimationCurve animCurve;
    Vector2 originScale;

    Coroutine myCo;

    private void Awake()
    {
        originScale = GetComponent<RectTransform>().localScale;
    }

    public void DelegateGainEffectCo()
    {
        if (myCo != null)
            StopCoroutine(myCo);

        myCo = StartCoroutine(IGainEffect());
    }

    public void DelegateGainEffectFewCo()
    {
        if (myCo != null)
            StopCoroutine(myCo);

        myCo = StartCoroutine(IGainEffectFew());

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

        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = originScale * scale;

            if (timer > 1.0f)
                timer = 0.7f;

            timer += Time.deltaTime * 3.0f;
            yield return null;
        }
    }

    public IEnumerator IGainEffectFew()
    {
        float timer = 0.0f;

        while (timer < 1.0f)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = originScale * scale;

            timer += Time.deltaTime * 9.0f;
            yield return null;
        }
    }
}
