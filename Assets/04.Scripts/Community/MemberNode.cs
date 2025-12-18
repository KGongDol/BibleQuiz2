using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class MemberNode : MonoBehaviour
{
    [Header("Cloth Info GUI Params")]
    public Image headSkinClothImg;
    public Image bodySkinClothImg;
    public Image legSkinClothImg;

    public Image eyesClothImg;
    public Image lipClothImg;

    public Image hairClothImg;
    public Image shirtClothImg;
    public Image pantsClothImg;
    public Image shoesClothImg;

    public Image glassesClothImg;
    public Image earingClothImg;
    public Image paintingClothImg;

    [Header("Leader")]
    public GameObject leaderObj;

    [Header("NickName")]
    public TextMeshProUGUI nickNameTxt;

    [Header("Button")]
    public UIButton myBtn;

    private void OnDestroy()
    {
        if (headSkinClothImg.sprite != null)
            Addressables.Release(headSkinClothImg.sprite);
        if (bodySkinClothImg.sprite != null)
            Addressables.Release(bodySkinClothImg.sprite);
        if (legSkinClothImg.sprite != null)
            Addressables.Release(legSkinClothImg.sprite);

        if (eyesClothImg.sprite != null)
            Addressables.Release(eyesClothImg.sprite);
        if (lipClothImg.sprite != null)
            Addressables.Release(lipClothImg.sprite);

        if (hairClothImg.sprite != null)
            Addressables.Release(hairClothImg.sprite);
        if (shirtClothImg.sprite != null)
            Addressables.Release(shirtClothImg.sprite);
        if (pantsClothImg.sprite != null)
            Addressables.Release(pantsClothImg.sprite);
        if (shoesClothImg.sprite != null)
            Addressables.Release(shoesClothImg.sprite);

        if (glassesClothImg.sprite != null)
            Addressables.Release(glassesClothImg.sprite);
        if (earingClothImg.sprite != null)
            Addressables.Release(earingClothImg.sprite);
        if (paintingClothImg.sprite != null)
            Addressables.Release(paintingClothImg.sprite);
    }

    void Start()
    {
        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            ShowUserData();
        });  
    }

    void ShowUserData()
    {
        UIPopup popup = UIPopup.GetPopup("RankUserData");
        if (popup == null)
            return;

        RankUserData rud = popup.GetComponent<RankUserData>();
        if (rud == null)
            return;

        rud.nickName = nickNameTxt.text;
        popup.Show();
    }
}
