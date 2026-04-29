using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AIController : MonoBehaviour
{
    string myPath = "";
    int animIndex = 0;
    float animSpeed = 0.1f;
    float timer = 0.0f;
    bool indexUp = true;

    SpriteRenderer sr;
    Sprite[] mySprites = new Sprite[3];
    Sprite failSprite;

    public GameObject dialogueObj;
    public TextMeshProUGUI text;

    public AnimationCurve dialogueScale;
    bool trigger = false;
    RectTransform rect;
    Vector2 originScale;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        myPath = gameObject.name.Substring(0,8);

        timer = animSpeed;

        // 리소스 로드
        mySprites[0] = Resources.Load<Sprite>("Character/Character_Sit/" + myPath + "1");
        mySprites[1] = Resources.Load<Sprite>("Character/Character_Sit/" + myPath + "2");
        mySprites[2] = Resources.Load<Sprite>("Character/Character_Sit/" + myPath + "3");
        failSprite   = Resources.Load<Sprite>("Character/Character_Sit/" + gameObject.name.Substring(0, 6) + "W");
        
        // 리소스 로드
        animSpeed = Random.Range(0.15f, 0.2f);

        text = transform.GetComponentInChildren<TextMeshProUGUI>();
        dialogueObj.SetActive(false);
        dialogueObj.GetComponent<RectTransform>();
        rect = dialogueObj.GetComponent<RectTransform>();
        originScale = rect.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer > 0)
            timer -= Time.deltaTime;
        else
        {
            timer = animSpeed;

            if(indexUp)
            {
                animIndex++;
                if (animIndex > 1)
                    indexUp = false;
            }
            else
            {
                animIndex--;
                if (animIndex < 1)
                    indexUp = true;
            }
            sr.sprite = mySprites[animIndex];
        }

        if(trigger)
        {
            dialogueSpeed += Time.deltaTime;

            if (dialogueSpeed < 1.0f)
            { 
                rect.localScale = new Vector2(originScale.x, originScale.y) * dialogueScale.Evaluate(dialogueSpeed * 6);
            }

        }
    }

    float dialogueSpeed = 0.0f;
    public void ShowDialogue()
    {
        rect.localScale = Vector2.zero;

        dialogueObj.SetActive(true);
        trigger = true;
    }
}
