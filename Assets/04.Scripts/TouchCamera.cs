using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchCamera : MonoBehaviour
{
    PointerEventData a_EDCurPos;

    public Transform trackTr;

    float orthoZoomSpeed = 0.4f;         //줌인,줌아웃할때 속도(OrthoGraphic모드 용)  
    float targetSize = 5;
    float timer = 0.0f;
    float result = 0.2f;
    float maxValue = 7.0f;
    float minValue = 2.0f;

    internal bool zoomTrigger = false; // 블랙스크린이 아웃되고 초기 카메라 줌과 오프셋 세팅을 끝마쳤을 때 확대 알고리즘이 진행될 수 있도록...
    void Update()
    {
        if (Input.touchCount == 2) //손가락 2개가 눌렸을 때
        {
            if (!IsPointerOverUIObject())
            { 
                Touch touchZero = Input.GetTouch(0); //첫번째 손가락 터치를 저장
                Touch touchOne = Input.GetTouch(1); //두번째 손가락 터치를 저장

                //터치에 대한 이전 위치값을 각각 저장함
                //처음 터치한 위치(touchZero.position)에서 이전 프레임에서의 터치 위치와 이번 프로임에서 터치 위치의 차이를 뺌
                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition; //deltaPosition는 이동방향 추적할 때 사용
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                // 각 프레임에서 터치 사이의 벡터 거리 구함
                float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude; //magnitude는 두 점간의 거리 비교(벡터)
                float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

                // 거리 차이 구함(거리가 이전보다 크면(마이너스가 나오면)손가락을 벌린 상태_줌인 상태)
                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                if (touchZero.phase == TouchPhase.Began || touchOne.phase == TouchPhase.Began)
                    deltaMagnitudeDiff = 0;

                targetSize = Camera.main.orthographicSize + deltaMagnitudeDiff * orthoZoomSpeed;

                timer = 0.8f;
            }
        }

        if(zoomTrigger)
        { 
            if (timer > 0.0f)
            {
                timer -= Time.deltaTime;
                result = Mathf.Lerp(Camera.main.orthographicSize, targetSize, 2.5f * Time.deltaTime);
            }

            if (result < minValue || result > maxValue)
            {
                result = Mathf.Lerp(Camera.main.orthographicSize, Mathf.Clamp(result, minValue, maxValue), 2.5f * Time.deltaTime);
            }

            Camera.main.orthographicSize = result;

            //----------------------------------------------------------------------------------------------------------------

            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, trackTr.position, 2.5f * Time.deltaTime);

                //if (finalPos.x < minX || finalPos.x > maxX || finalPos.y < minY || finalPos.y > maxY)
                //    finalPos = Vector3.Lerp(finalPos, new Vector3(Mathf.Clamp(finalPos.x, minX, maxX), Mathf.Clamp(finalPos.y, minY, maxY), -10), 50 * Time.deltaTime);

                //if (finalPos.y < minY || finalPos.y > maxY)
                //    finalPos.y = Mathf.Lerp(finalPos.y, Mathf.Clamp(finalPos.y, minY, maxY), 40f * Time.deltaTime);
        }
    }


    public bool IsPointerOverUIObject() //UGUI의 UI들이 먼저 피킹되는지 확인하는 함수
    {
        a_EDCurPos = new PointerEventData(EventSystem.current);
        int count = 0;
#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
 
            //using System.Collections.Generic;
            List<RaycastResult> results = new List<RaycastResult>();
            for (int i = 0; i < Input.touchCount; ++i)
            {
                a_EDCurPos.position = Input.GetTouch(i).position;  //new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                results.Clear();
                EventSystem.current.RaycastAll(a_EDCurPos, results);
                count = results.Count;
                if (results.Count > 0)
                {
                    for (int j = 0; j < results.Count; j++)
                    {
                        if (results[j].gameObject.name == "View - Header" || results[j].gameObject.name == "View - Footer" || results[j].gameObject.name == "View - QuizHeader" || results[j].gameObject.name == "View - QuizFooter")
                        {
                            count--;
                        }
                    }
                }
                if (0 < count)
                    return true;
            }
            return false;
#else
        a_EDCurPos.position = Input.mousePosition;
        //using System.Collections.Generic;
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(a_EDCurPos, results);
        count = results.Count;
        if (results.Count > 0)
        {
            for (int i = 0; i < results.Count; i++)
            {
                if (results[i].gameObject.name == "View - Header" || results[i].gameObject.name == "View - Footer" || results[i].gameObject.name == "View - QuizHeader" || results[i].gameObject.name == "View - QuizFooter")
                {
                    count--;
                }
            }
        }
        return count > 0;
#endif
        
    }
}