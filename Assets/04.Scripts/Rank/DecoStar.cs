using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DecoStar : MonoBehaviour
{
    float posX;
    float posY;
    float speed;
    float timer;

    RectTransform rect;
    public Sprite[] trailSprites;
    public Image trailImg;
    Image img;
    private void Awake()
    {
        rect     = GetComponent<RectTransform>();
        img = GetComponent<Image>();
    }

    private void OnEnable()
    {
        timer = Random.Range(0.0f, 2.0f);
        StartCoroutine(IFallingStar());
        StartCoroutine(IStarTrail());
    }

    private void OnDisable()
    {
        img.enabled = false;
        trailImg.enabled = false;
    }

    IEnumerator IFallingStar()
    {
        while(true)
        {
            if (timer > 0.0f)
            {
                timer -= Time.deltaTime;
                yield return null;
            }
                
            if(timer <= 0.0f)
            {
                img.enabled = true;
                trailImg.enabled = true;

                posX = Random.Range(-250.0f, 560.0f);
                posY = 800.0f;
            
                speed = Random.Range(2.0f, 5.0f);

                rect.anchoredPosition = new Vector2(posX, posY);

                while(rect.anchoredPosition.y > -850.0f && rect.anchoredPosition.x > -550.0f)
                {
                    rect.anchoredPosition -= new Vector2(speed * 0.5f, speed);
                    rect.Rotate(new Vector3(0.0f, 0.0f, speed));
                    trailImg.rectTransform.anchoredPosition = rect.anchoredPosition + new Vector2(25.0f, 25.0f);
                    yield return null;
                }
            }
            yield return null;
        }
    }

    IEnumerator IStarTrail()
    {
        while(true)
        {
            if (gameObject.activeSelf == false)
                yield break;

            for(int i =0; i < trailSprites.Length; i++)
            {
                trailImg.sprite = trailSprites[i];
                yield return new WaitForSeconds(0.1f);
            }
            yield return null;
        }
    }
}
