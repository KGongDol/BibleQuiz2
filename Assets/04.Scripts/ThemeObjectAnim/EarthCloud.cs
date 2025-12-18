using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthCloud : MonoBehaviour
{
    Material material;
    float offsetValue = 0.0f;
    float speed = 0.01f;
    
    void Start()
    {
        material = GetComponent<SpriteRenderer>().material;
    }

    void Update()
    {
        offsetValue += Time.deltaTime * speed;
        if (offsetValue > 1.0f)
            offsetValue = 0.0f;
        material.SetTextureOffset("_MainTex", new Vector2(offsetValue, -offsetValue));

        transform.eulerAngles += new Vector3(0, 0, Time.deltaTime * 0.5f);
    }
}
