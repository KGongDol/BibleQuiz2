using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemeShelfPageNode : MonoBehaviour
{
    // 하위의 각 상품 배치 역할
    RectTransform rect;
    Vector3[] v = new Vector3[4];

    void Start()
    {
        //rect = GetComponent<RectTransform>();

        //rect.GetWorldCorners(v);
        //v[0].z = 1.0f;

        //float width = v[2].x - v[0].x;
        //float height = v[2].y - v[0].y;
    }

    private void Update()
    {
        //rect.GetWorldCorners(v);
        //v[0].z = 1.0f;

        // 이거 넓이 제대로 안나옴
        //float width = v[2].x - v[0].x;
        //float height = v[2].y - v[0].y;

        //float width = rect.rect.width;
        //float height = rect.rect.height;

        //int childCount = transform.childCount;
        //for (int i = 0; i < childCount; i++)
        //{
        //    RectTransform childRect = rect.GetChild(i).GetComponent<RectTransform>();
        //    childRect.localPosition = Vector2.zero;

        //    if (i == 0)
        //    {
        //        childRect.localPosition += new Vector3(-(width / 4), (height / 4));
        //    }
        //    else if (i == 1)
        //    {
        //        childRect.localPosition += new Vector3((width / 4), (height / 4));
        //    }
        //    else if (i == 2)
        //    {
        //        childRect.localPosition += new Vector3(-(width / 4), -(height / 4));
        //    }
        //    else if (i == 3)
        //    {
        //        childRect.localPosition += new Vector3((width / 4), -(height / 4));
        //    }
        //}
    }
}
