using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollDecoUI : MonoBehaviour
{
    RawImage rawImage;
    float x;
    float y;
    float speed = 0.025f; 
    // Start is called before the first frame update
    void Start()
    {
        rawImage = GetComponent<RawImage>();
    }

    // Update is called once per frame
    void Update()
    {
        if(rawImage != null)
        {
            Rect rect = rawImage.uvRect;
            rect.x += Time.deltaTime * speed;
            rect.y += Time.deltaTime * speed;
            rawImage.uvRect = rect;
        }
    }
}
