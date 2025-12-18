using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PayGroup : MonoBehaviour
{
    public AnimationCurve animCurve;

    private void OnEnable()
    {
        StartCoroutine(IPlayAnimOn());
    }

    IEnumerator IPlayAnimOn()
    {
        float timer = 0.0f;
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

    internal IEnumerator IPlayAnimOff()
    {
        float timer = 1.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer < 0.0f)
            {
                gameObject.SetActive(false);
                yield break;
            }

            timer -= Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
