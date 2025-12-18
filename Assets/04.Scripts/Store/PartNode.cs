using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartNode : MonoBehaviour
{
    public AnimationCurve animCurve;
    public AnimationCurve animCurve2;
    internal Coroutine coroutine = null;
    float originY;
    RectTransform rect;
    float magnitude = 5.0f;
    float speed = 0.4f;
    private void Start()
    {
        rect = GetComponent<RectTransform>();
        originY = rect.anchoredPosition.y;
        magnitude = Random.Range(5.0f, 6.0f);
        speed = Random.Range(0.2f, 0.35f);
    }

    private void OnDisable()
    {
        coroutine = null;
    }

    private void OnEnable()
    {
        if (coroutine == null)
            coroutine = StartCoroutine(IPlayAnimation());
    }

    float timer = 0.0f;
    private void Update()
    {
        rect.anchoredPosition = new Vector3(rect.anchoredPosition.x, originY + (animCurve2.Evaluate(timer) * magnitude) , 0.0f);
        timer += Time.deltaTime * speed;

        if (timer > 1.0f)
            timer = 0.0f;
    }

    public void PlayAnimCo()
    {
        if(coroutine == null)
            coroutine = StartCoroutine(IPlayAnimation());
    }

    public IEnumerator IPlayAnimation()
    {
        float timer = 0.0f;

        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                coroutine = null;
                yield break;
            }

            timer += Time.deltaTime * 5f;

            yield return null;
        }
    }
}
