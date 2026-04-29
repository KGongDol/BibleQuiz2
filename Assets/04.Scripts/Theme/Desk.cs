using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Desk : MonoBehaviour
{
    internal bool           isFilled = false;       // 자리에 유저가 앉아있는지
    internal int            deskIdx;
    internal float          distance = -1;          // 칠판과의 거리 (앞자리부터 채우기 위해)
    internal Vector2        position;
    internal string         stPart = "";            // 부서
    internal string         stName = "";            // 이름
    internal int actNr = -1;
    TextMeshProUGUI textFilled;

    private void Awake()
    {
        textFilled = GetComponentInChildren<TextMeshProUGUI>();
        textFilled.text = GlobalValue.userData.nickName;
        OnTextObj();
    }

    public void OffTextObj()
    {
        Color color = GetComponentInChildren<Image>().color;
        color.a = 0;
        GetComponentInChildren<Image>().color = color;
    }

    public void OnTextObj()
    {
        Color color = GetComponentInChildren<Image>().color;
        color.a = 0.6f ;
        GetComponentInChildren<Image>().color = color;
    }
}
