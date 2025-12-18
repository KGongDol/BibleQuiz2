using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LaodingChar : MonoBehaviour
{
    Image img;
    public Sprite[] sprites;
    float timer = 0.15f;
    int index = 0;
    // Start is called before the first frame update
    void Start()
    {
        img = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if(timer <= 0.0f)
        {
            index++;

            if (index >= sprites.Length)
                index = 0;

            timer = 0.15f;
            img.sprite = sprites[index];
        }
    }
}
