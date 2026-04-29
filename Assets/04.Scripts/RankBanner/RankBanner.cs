using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using SimpleJSON;

public class RankBanner : MonoBehaviour
{
    public Sprite[] prizeSpr;
    public SpriteRenderer prizeImg;

    public TextMeshProUGUI prizeText;
    public TextMeshProUGUI nicknameText;
    public AnimationCurve yCurve;

    float yTick = 0f;
    float yPitch = 0.2f;
    float ySpeed = 0.4f;
    float xSpeed = 0.2f;
    
    void Start()
    {
        StartCoroutine(GetRankUser(1));
    }

    void Update()
    {
        yTick += Time.deltaTime * ySpeed;
        if (yTick > 1)
            yTick = 0;

        float yDelta = yCurve.Evaluate(yTick) * Time.deltaTime * yPitch;
        transform.position += new Vector3(xSpeed * Time.deltaTime, yDelta, 0.0f);

        if (transform.position.x > 6)
            Destroy(gameObject);
    }


    IEnumerator GetRankUser(int rank)
    {
        if (rank > 3)
            yield break;

        WWWForm form = new WWWForm();
        form.AddField("Input_Rank", rank);

        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.GetRankUserSingle, form);

        yield return www.SendWebRequest();

        if(www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;

            string sz = enc.GetString(www.downloadHandler.data);

            if(sz.Contains("Success"))
            {
                var N = JSON.Parse(sz);

                prizeImg.sprite = prizeSpr[rank - 1];
                nicknameText.text = "<rotate=90>"+N["data"]["nickname"];
                prizeText.text = LocalizationTable.Get("rank.banner.prize_fmt", rank);
            }
        }
    }
}
