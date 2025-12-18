using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceRobot : MonoBehaviour
{
    Animator animator;

    float timer;

    void Start()
    {
        animator = GetComponent<Animator>();
        timer = Random.Range(5.0f, 20.0f);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        
        if(timer <= 0)
        {
            animator.SetTrigger("Hello");
            timer = Random.Range(5.0f, 20.0f);
        }
    }
}
