using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class ThemeProduct : MonoBehaviour
{
    public ShelfView shelfView;
    public Transform maskObj;
    public GameObject soldOutObj;
    public Image paymentImg;
    public TextMeshProUGUI priceText;

    public Sprite[] paymentSprites;

    public ThemeKind themeKind;
    internal Theme theme;

    bool isBrought = false;
    UIButton myBtn;

    private void OnEnable()
    {
        for (int i = 0; i < GlobalValue.themeList.Count; i++)
        {
            if (GlobalValue.themeList[i].name == themeKind.ToString())
            {
                theme = GlobalValue.themeList[i];
                paymentImg.sprite = paymentSprites[(int)theme.payment];
                priceText.text = theme.price.ToString("#,##");

                SetSoldOut();
            }
        }
    }

    void Start()
    {
        myBtn = GetComponent<UIButton>();
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            // 프리뷰 띄우기
            shelfView.RefreshThemePreview(maskObj.gameObject, theme);
            GlobalValue.HapticVibration();
        });

    }

    public void SetSoldOut()
    {
        for (int i = 0; i < GlobalValue.userThemeList.Count; i++)
        {
            if (GlobalValue.userThemeList[i].themeId == theme.no)
            {
                // 구매상태의 경우 (SoldOut표기)
                isBrought = true;
                soldOutObj.gameObject.SetActive(true);
            }
        }
    }
}