using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TouchEffect : MonoBehaviour
{
    public Sprite[] sprites_1;
    public Sprite[] sprites_2;
    public Sprite[] sprites_3;
    public Sprite[] sprites_4;
    public Sprite[] sprites_5;
    public Image image;

    float speed = 0.035f;

    internal bool isUsable = true;

    private void OnEnable()
    {
        StartCoroutine(MyTouchEffect());
    }

    IEnumerator MyTouchEffect()
    {
        isUsable = false;

        int randomIdx = Random.Range(1, 6);

        if(randomIdx == 1)
        {
            for (int i = 0; i < sprites_1.Length; i++)
            {
                image.sprite = sprites_1[i];
                yield return new WaitForSeconds(speed);
            }
        }
        else if(randomIdx == 2)
        {
            for (int i = 0; i < sprites_2.Length; i++)
            {
                image.sprite = sprites_2[i];
                yield return new WaitForSeconds(speed);
            }
        }
        else if (randomIdx == 3)
        {
            for (int i = 0; i < sprites_3.Length; i++)
            {
                image.sprite = sprites_3[i];
                yield return new WaitForSeconds(speed);
            }
        }
        else if (randomIdx == 4)
        {
            for (int i = 0; i < sprites_4.Length; i++)
            {
                image.sprite = sprites_4[i];
                yield return new WaitForSeconds(speed);
            }
        }
        else if (randomIdx == 5)
        {
            for (int i = 0; i < sprites_5.Length; i++)
            {
                image.sprite = sprites_5[i];
                yield return new WaitForSeconds(speed);
            }
        }

        gameObject.SetActive(false);

        isUsable = true;

        yield break;
    }
}
