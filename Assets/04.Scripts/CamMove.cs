using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CamMove : MonoBehaviour
{
    PointerEventData a_EDCurPos;

    Touch touch;
    int fingerID = -99;
    Vector2 tarPos;
    float moveSpeed = 0.025f;
    Vector3 resultPos;

    float maxX;
    float minX;

    float maxY;
    float minY;

    Vector2 offset;
    public TouchCamera touchCam;
    public GameObject teacherObj;

    float damp = 500.0f;

    private void Start()
    {
        tarPos = transform.position;
        resultPos = transform.position;
    }

    void Update()
    {
        // 확대될 수록 댐프가 커지도록 (화면에서 손가락을 떼도 너무 계속 움직이면 불편하므로)
        damp = 500 / (Camera.main.orthographicSize*2);
        
        
        maxY = 5.0f - Camera.main.orthographicSize;

        // 확대될 수록 느려지도록
        moveSpeed = 0.025f * (Camera.main.orthographicSize / 5);

        if (maxY < 0)
            maxY = 0;

        minY = -maxY;

        //maxX = (5.0f / Screen.height * Screen.width) - (Camera.main.orthographicSize / Screen.height * Screen.width);
        maxX = maxY*2;
        if (maxX < 0)
            maxX = 0;

        minX = -maxX;

        if (!IsPointerOverUIObject())
        {
            if (Input.touchCount == 1)
            {
                if (!touchCam.IsPointerOverUIObject())
                { 
                    touch = Input.GetTouch(0);

                    if (touch.phase == TouchPhase.Began)
                    {
                        fingerID = touch.fingerId;
                    }

                    Vector2 curPos = tarPos;

                    if (touch.fingerId == fingerID)
                    {
                        if (touch.phase == TouchPhase.Began)
                            tarPos = curPos;
                        else
                            tarPos = curPos - (touch.deltaPosition * moveSpeed);
                    }
                }
            }
        }

        if (tarPos.x < minX)
            tarPos.x = Mathf.Lerp(tarPos.x, minX, damp * Time.deltaTime);
        if(tarPos.x > maxX)
            tarPos.x = Mathf.Lerp(tarPos.x, maxX, damp * Time.deltaTime);

        if(tarPos.y < minY)
            tarPos.y = Mathf.Lerp(tarPos.y, minY, damp * Time.deltaTime);
        if(tarPos.y > maxY)
            tarPos.y = Mathf.Lerp(tarPos.y, maxY, damp * Time.deltaTime);

        resultPos = new Vector3(tarPos.x + offset.x, tarPos.y + offset.y, -10);
        transform.position = resultPos;
    }

    // 게임 시작할 때 한 번 호출
    // 책상을 구매할 때마다 호출
    // 테마를 변경할 때마다 호출 (각 테마마다 선생님 캐릭터를 적절한 위치에 배치하기 위해)
    public void InitCamOffset()
    {
        touchCam.zoomTrigger = true;

        if (GlobalValue.userData.deskCount == 1)
        {
            offset = new Vector2(-0.25f, -0.75f);
            Camera.main.orthographicSize = 3.5f;
            teacherObj.transform.position = new Vector2(-1.182f, -2.2f);
        }
        else if(GlobalValue.userData.deskCount == 2)
        {
            offset = new Vector2(-0.25f, -0.75f);
            Camera.main.orthographicSize = 4.0f;
            teacherObj.transform.position = new Vector2(-1.182f, -2.2f);
        }
        else if (GlobalValue.userData.deskCount == 3)
        {
            offset = new Vector2(0.25f, -0.75f);
            Camera.main.orthographicSize = 4.5f;
            teacherObj.transform.position = new Vector2(-1.09f, -1.89f);
        }
        else if (GlobalValue.userData.deskCount == 4)
        {
            offset = new Vector2(0.25f, -0.75f);
            Camera.main.orthographicSize = 4.5f;
            teacherObj.transform.position = new Vector2(-1.24f, -2.94f);
        }
        else if (GlobalValue.userData.deskCount == 5)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.21f);
        }
        else if (GlobalValue.userData.deskCount == 6)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.21f);
        }
        else if (GlobalValue.userData.deskCount == 7 )
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 8)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 9)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 10)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 11)
        {
            offset = new Vector2(0, -0.75f);
            Camera.main.orthographicSize = 5.2f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 12)
        {
            offset = new Vector2(0.4f, -0.75f);
            Camera.main.orthographicSize = 5.8f;
            teacherObj.transform.position = new Vector2(-1.61f, -3.72f);
        }
        else if (GlobalValue.userData.deskCount == 13)
        {
            offset = new Vector2(0.0f, -0.75f);
            Camera.main.orthographicSize = 6.3f;
            teacherObj.transform.position = new Vector2(-2.09f, -3.09f);
        }
        else if (GlobalValue.userData.deskCount == 14)
        {
            offset = new Vector2(0.0f, -0.75f);
            Camera.main.orthographicSize = 6.5f;
            teacherObj.transform.position = new Vector2(-2.09f, -3.09f);
        }

        // 현재 적용중인 테마가 패스트푸드이며 레벨이 4이상이라 카운터가 존재할 경우
        if (ThemeDirector.userTheme.themeId == 3 && ThemeDirector.userTheme.level >= 4)
        {
            teacherObj.transform.position = new Vector2(-2.219f, -3.262f);
        }

        // 현재 적용중인 테마가 우주선이며 레벨이 5이상이라 스탠드 모니터가 존재할 경우
        if (ThemeDirector.userTheme.themeId == 4 && ThemeDirector.userTheme.level >= 5)
        {
            teacherObj.transform.position = new Vector2(-1.863f, -3.347f);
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