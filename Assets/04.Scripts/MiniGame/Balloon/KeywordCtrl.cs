using System.Collections;
using UnityEngine;
using TMPro;

public class KeywordCtrl : MonoBehaviour
{
    public GameObject bubble;
    public AnimationCurve corXCurve;
    public AnimationCurve corYCurve;
    Vector3 originPos;
    Vector3 targetPos;
    RectTransform rectTr;

    bool isMove = false;
    float damp = 0;

    TextMeshProUGUI tarKeyword;
    void Start()
    {
        bubble.SetActive(false);
        rectTr = GetComponent<RectTransform>();
    }

    void Update()
    {
        if(isMove)
        {
            damp += 1f * Time.deltaTime;

            // 방법 1
            //float Y = originPos.y + ((targetPos.y - originPos.y) * corYCurve.Evaluate(damp));
            //Vector3 result = new Vector3(rectTr.position.x, Y, corYCurve.Evaluate(damp));
            //rectTr.position = result;

            // 방법 2
            targetPos = Camera.main.ScreenToWorldPoint(tarKeyword.rectTransform.position);
            targetPos.z = 0;
            Vector3 dir = targetPos - rectTr.position;
            dir.Normalize();
            float speedY = corYCurve.Evaluate(damp);
            float speedX = corXCurve.Evaluate(damp);
            rectTr.position += new Vector3(dir.x * Time.deltaTime * speedX, dir.y * Time.deltaTime * speedY, 0);
            //Debug.LogWarning((targetPos - rectTr.position).magnitude);
            if ((targetPos - rectTr.position).magnitude < 0.4f)
            {
                isMove = false;
                tarKeyword.gameObject.SetActive(true);
                PuzzleBalloonManager.Instance.CheckAnswer();
                Destroy(gameObject);
            }
        }
    }

    // 처음 풍선을 터뜨렸을 때
    // 물방울에 갇힌채 1초 정도 유지 (이 때 원점을 중심으로 랜덤으로 사방으로 둥둥 떠다니고 좌우로 타겟 각도 정해서 기울어짐)

    // 정답일 때 움직임
    public void MoveCorrect(TextMeshProUGUI targetKeyword, Vector3 originPosition)
    {
        tarKeyword = targetKeyword;
        targetPos = Camera.main.ScreenToWorldPoint(tarKeyword.rectTransform.position);
        targetPos.z = 0;
        originPos = originPosition;
        transform.parent = null;
        rectTr.anchoredPosition = originPos;
        bubble.SetActive(true);
        StartCoroutine(IFloating());
    }

    IEnumerator IFloating()
    {
        float floatTimer = 1f;
        while (floatTimer > 0f)
        {
            Vector3 tarPos = GetFloatPos();
            tarPos.z = 0;
            float floatSpeed = 0f;
            while ((rectTr.position - tarPos).magnitude > 0.005f)
            {
                floatSpeed += 0.005f;
                floatTimer -= Time.deltaTime;
                if (floatTimer < 0f)
                    break;

                // 목표지점 도착할 때까지 반복
                Vector3 dir = tarPos - rectTr.position;
                dir.Normalize();
                rectTr.position += dir * floatSpeed * Time.deltaTime;
                yield return null;
            }

            floatTimer -= Time.deltaTime;
            yield return null;
        }

        isMove = true;
        yield break;
    }

    Vector3 GetFloatPos() // 둥둥 떠다니기 위해 다음 목적지를 구하기
    {
        float distance = Random.Range(0.025f, 0.075f); // 참고로 원점으로부터 거리임
        // 원점에서 현재위치 까지의 벡터
        Vector3 vecA = rectTr.position - originPos;
        if (vecA.magnitude == 0) // 현재 위치가 원점일 경우 초기세팅
            vecA = Vector3.up;
        // 원점을 중심으로 위 벡터를 랜덤값(최소 120도) 각도만큼 회전
        float randRot = Random.Range(120f, 210f);
        // 원점으로부터 새로운 위치에 대한 벡터
        Vector3 vecB = Quaternion.AngleAxis(randRot, Vector3.forward) * vecA * distance;

        // 내가 구하려는 위치           [ X - originPos = vecB ]    =>  [ X = vecB + originPos ]
        Vector3 tarPos = vecB + originPos;
        return tarPos;
    }

    IEnumerator IMoveToAnwer()
    {
        while(true)
        {
            damp = 0.1f * Time.deltaTime;
            rectTr.position = new Vector3(0f, Mathf.Lerp(originPos.y, targetPos.y, corYCurve.Evaluate(damp)), 0f);
            Debug.LogWarning(rectTr.position.y);
            if ((targetPos - rectTr.position).magnitude < 0.01f)
                yield break;

            yield return null;
        }
    }
}