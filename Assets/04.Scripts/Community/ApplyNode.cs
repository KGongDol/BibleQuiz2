using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using Doozy.Engine.UI;

public class ApplyNode : MonoBehaviour
{
    public AnimationCurve animCurve;

    public TextMeshProUGUI noText;
    public TextMeshProUGUI commuNameText;
    public UIButton cancelBtn;

    bool isNetworking = false;
    internal int no;
    void Start()
    {
        GetComponent<RectTransform>().localScale = Vector2.zero;
        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            StartCoroutine(ICancelApply());
        });

        StartCoroutine(IPlayAnimOn());
    }

    private void Update()
    {
        if(isNetworking)
            cancelBtn.Interactable = false;
        else
            cancelBtn.Interactable = true;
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

    IEnumerator IPlayAnimOff()
    {
        float timer = 1.0f;
        while (true)
        {
            float scale = animCurve.Evaluate(timer);
            transform.localScale = new Vector2(scale, scale);

            if (timer <= 0.0f)
            {
                Destroy(gameObject);
                yield break;
            }

            timer -= Time.deltaTime * 5;
            yield return null;
        }
    }

    IEnumerator ICancelApply()
    {
        isNetworking = true;
        WWWForm form = new WWWForm();

        form.AddField("Input_UserNo", GlobalValue.userData.no);
        form.AddField("Input_CommuNo", no);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.CancelApplyUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                isNetworking = false;
                // 이 노드 삭제하기
                StartCoroutine(IPlayAnimOff());
            }
            else
                isNetworking = false;
        }
        else
            isNetworking = false;
    }
}
