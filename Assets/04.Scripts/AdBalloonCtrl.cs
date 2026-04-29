using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdBalloonCtrl : MonoBehaviour
{
    internal int heartValue = 10;
    internal bool isNetworking = false;

    Animator animator;
    float speed = 0.25f;
    float originY = 0;
    bool isUp = true;
    float ySpeed = -0.1f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        originY = transform.position.y;
    }

    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("HeartBalloonExplosion"))
        {
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
            {
                // 이펙트 생성
                FindObjectOfType<HeartGenerator>().AdBalloonParticleEffect(this);
                Destroy(gameObject);
            }
        }

        if (isUp)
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

        transform.position -= new Vector3(speed, ySpeed, 0f) * Time.deltaTime;

        if (transform.position.x < -10)
            Destroy(gameObject);

        if (FriendManager.isHeartCollector && GlobalValue.userData.removeAd) // 만약 배치된 학생중 하트 콜렉터가 있다면... + 광고풍선의 경우 광고제거 구입하면 발동
        {
            if (transform.position.x >= -0.5 && transform.position.x <= 0.5)
            {
                if (isNetworking == false)
                {
                    isNetworking = true;
                    // 이펙트중단
                    FindObjectOfType<HeartGenerator>().DelegateGetHeartCo(this);
                    SoundManager.instance.PlaySFXSound(SFX.pop);
                }
            }
        }
    }


}
