using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DecoPrefabs : MonoBehaviour
{
    Image img;
    RectTransform rect;

    public Sprite[] sparkleSprites;
    float coolTime = 0.0f;

    private void Awake()
    {
        img = GetComponent<Image>();
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        img.enabled = false;
        coolTime = Random.Range(0.0f, 3.0f);
        StartCoroutine(ISparkeAnim());
    }

    IEnumerator ISparkeAnim()
    {
        while(true)
        {
            if (gameObject.activeSelf == false)
                yield break;

            if (coolTime > 0.0f)
                coolTime -= Time.deltaTime;

            if(coolTime <= 0.0f)
            {
                img.enabled = true;
                float posX = Random.Range(-550.0f, 560.0f);
                float posY = Random.Range(-830.0f, 750.0f);

                rect.anchoredPosition = new Vector2(posX, posY);
        
                for(int i =0; i < sparkleSprites.Length; i++)
                {
                    img.sprite = sparkleSprites[i];
                    yield return new WaitForSeconds(0.1f);
                }

                img.enabled = false;
                coolTime = Random.Range(2.0f, 3.0f);
            }
            
            yield return null;
        }
    }
}
