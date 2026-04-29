using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogoManager : MonoBehaviour
{
    public Image gimpo;
    public Image soonta;
    bool fadeIn = true;
    float waitTimer = 0.0f;

    int index = 0;
    int speed = 1;
    bool skipTrigger = false;
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            // 리소스 재로딩 코드 튕기지않게
            Resources.UnloadUnusedAssets();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;// 게임 튕기지 않게
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if (waitTimer > 0)
            {
                waitTimer = 0;
            }
            speed = 5;
            skipTrigger = true;
        }

        if (waitTimer > 0.0f)
        {  
            waitTimer -= Time.deltaTime;
            return;
        }

        // 순타 로고 FadeIn Out
        if(index == 0)
        { 
            if (fadeIn)
            { 
                if(soonta.color.a <= 1.0f)
                {
                    Color color = soonta.color;
                    color.a += Time.deltaTime * speed;
                    soonta.color = color;
                }
                if(soonta.color.a >= 1.0f)
                {
                    fadeIn = false;

                    if (skipTrigger)
                    {
                        skipTrigger = false;
                        waitTimer = 0;
                    }
                    else
                        waitTimer = 2.0f;
                }
            }
            else if(!fadeIn)
            {
                if(soonta.color.a > 0.0f)
                {
                    Color color = soonta.color;
                    color.a -= Time.deltaTime * speed;
                    soonta.color = color;
                }
                if(soonta.color.a <= 0.0f)
                {
                    // 다음 로고
                    fadeIn = true;
                    index = 1;
                    speed = 1;

                    UnityEngine.SceneManagement.SceneManager.LoadScene("02.Title");
                }
            }
        }

        // 김순복 로고 FadeIn Out
        //if (index ==  1)
        //{
        //    if (fadeIn)
        //    {
        //        if (gimpo.GetComponent<CanvasGroup>().alpha <= 1.0f)
        //        {
        //            gimpo.GetComponent<CanvasGroup>().alpha += Time.deltaTime * speed;
        //        }
        //        if (gimpo.GetComponent<CanvasGroup>().alpha >= 1.0f)
        //        {
        //            fadeIn = false;

        //            if(skipTrigger)
        //            {
        //                skipTrigger = false;
        //                waitTimer = 0f;
        //            }
        //            else
        //                waitTimer = 2.0f;
        //        }
        //    }
        //    else if (!fadeIn)
        //    {
        //        if (gimpo.GetComponent<CanvasGroup>().alpha > 0.0f)
        //        {
        //            gimpo.GetComponent<CanvasGroup>().alpha -= Time.deltaTime * speed;
        //        }
        //        if (gimpo.GetComponent<CanvasGroup>().alpha <= 0.0f)
        //        {
        //            // 다음 씬
        //            UnityEngine.SceneManagement.SceneManager.LoadScene("02.Title");
        //        }
        //    }
        //}

    }
}
