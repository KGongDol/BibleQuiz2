using UnityEngine;
using TMPro;
using System.Collections;

public class KeywordBalloon : MonoBehaviour
{
    internal char keyword;
    public TextMeshProUGUI keywordText;
    internal float speed = 0.25f;
    Animator animator;
    KeywordCtrl childCtrl;
    private void Awake()
    {
        childCtrl = GetComponentInChildren<KeywordCtrl>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        keywordText.text = keyword.ToString();
    }

    void Update()
    {
        transform.position += (Vector3.up * Time.deltaTime * speed);

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Explosion"))
        {
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f)
            {
                Destroy(this.gameObject);
            }
        }

        float size = Camera.main.orthographicSize;
        float offset = 0.8f;
        float minX = -size / 2 + offset;
        float maxX = size / 2 + offset;
        transform.position = new Vector3( Mathf.Clamp(transform.position.x, minX, maxX), transform.position.y, 0);

        if (transform.position.y > size + 0.5f)
        {
            Destroy(this.gameObject);
        }
    }

    public void ExplosionCorrect(TextMeshProUGUI keyword) // 맞는 풍선
    {
        // 첫번째 인자에는 정답 UI 네모의 월드 위치를 구해야함
        childCtrl.MoveCorrect(keyword, transform.position + new Vector3(0, 0.23f, 0));
        SoundManager.instance.PlaySFXSound(SFX.pop);
        animator.Play("Explosion");
    }

    public void ExplosionInCorrect() // 틀린풍선
    {
        SoundManager.instance.PlaySFXSound(SFX.pop);
        animator.Play("Explosion");
        keywordText.gameObject.SetActive(false);
    }

    public void ExplosionDelay()
    {
        float randVal = Random.Range(0, 0.25f);
        StartCoroutine(IExplosionDelay(randVal));
    }

    IEnumerator IExplosionDelay(float timer)
    {
        while(timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }

        SoundManager.instance.PlaySFXSound(SFX.pop);
        animator.Play("Explosion");
        yield break;
    }
}
