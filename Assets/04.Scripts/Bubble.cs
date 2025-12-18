using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bubble : MonoBehaviour
{
    float speed = 3;
    float originTimer = 0.5f;
    float timer = 0;
    bool isUp = false;
    // Start is called before the first frame update
    void Start()
    {
        speed = Random.Range(0.01f, 0.03f); 
        originTimer = Random.Range(0.3f, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if(timer > 0.0f)
        {
            timer -= Time.deltaTime;
        }
        
        if(timer <= 0.0f) 
        {
            timer = originTimer;
            isUp = !isUp;
        }

        if(isUp)
            transform.position += Vector3.up * Time.deltaTime * speed;
        else
            transform.position -= Vector3.up * Time.deltaTime * speed;
    }
}
