using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartBallon : MonoBehaviour
{
    public GameObject clickObj;

    internal int heartValue = 3;
    internal bool isNetworking = false;

    Animator animator;
    float speed = 0.25f;
    float originY = 0;
    bool isUp = true;
    float ySpeed = -0.1f;

    float clickTimer = 0.0f;
    private void Start()
    {
        animator = GetComponent<Animator>();
        originY = transform.position.y;
        clickObj.SetActive(false);
    }

    void Update()
    {
        if(GlobalValue.userData.level <= 20)
        {
            if (clickTimer > 0.0f)
                clickTimer -= Time.deltaTime;

            if (clickTimer <= 0.0f)
            {
                clickTimer = 0.5f;
                clickObj.SetActive(!clickObj.activeSelf);
            }
        }

        if(animator.GetCurrentAnimatorStateInfo(0).IsName("HeartBalloonExplosion"))
        {
            if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
            {
                // 이펙트 생성
                FindObjectOfType<HeartGenerator>().BalloonParticleEffect(this);
                Destroy(gameObject);
            }
        }

        if(isUp)
        {
            if (transform.position.y - originY >= 0.05f)
            { 
                isUp = !isUp;
                ySpeed *= -1;
            }
        }
        else
        {
            if (originY - transform.position.y >= 0.05f)
            {
                isUp = !isUp;
                ySpeed *= -1;
            }
        }

        transform.position -= new Vector3(speed , ySpeed, 0f) * Time.deltaTime;

        if (transform.position.x < -10)
            Destroy(gameObject);

        if(FriendManager.isHeartCollector) // 만약 배치된 학생중 하트 콜렉터가 있다면...
        {
            if(transform.position.x >= -0.5 && transform.position.x <= 0.5)
            {
                if(isNetworking == false)
                { 
                    isNetworking = true;
                    FindObjectOfType<HeartGenerator>().DelegateGetHeartCo(this);
                    SoundManager.instance.PlaySFXSound(SFX.pop);
                }
            }
        }
    }
}
