using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnswerNode : MonoBehaviour
{
    public AnimationCurve animCurve;
    public Image correctImg;
    RectTransform childRect;

    internal float timer = 0;
    bool isPlay = false;

    public GameObject checkObj;
    void Start()
    {
        InitNode();
    }

    private void Update()
    {
        if (timer > 0)
            timer -= Time.deltaTime;

        if (timer <= 0 && isPlay == false)
            StartCoroutine(IPlayAnimOn());
    }

    void InitNode()
    {
        if (checkObj != null)
            checkObj.SetActive(false);

        GetComponent<RectTransform>().localScale = Vector2.zero;
        childRect = correctImg.GetComponent<RectTransform>();
        childRect.localScale = Vector2.zero;
    }

    public void CheckOn()
    {
        checkObj.SetActive(true);
    }
    public void CheckOff()
    {
        checkObj.SetActive(false);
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

    public IEnumerator IPlayChildAnimOn()
    {
        if (childRect == null)
            InitNode();

        float timer = 0.0f;
        //isPlay = true;

        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            childRect.localScale = new Vector2(scale, scale);

            if (timer > 1.0f)
            {
                yield break;
            }

            timer += Time.deltaTime * 5.0f;
            yield return null;
        }
    }
}
