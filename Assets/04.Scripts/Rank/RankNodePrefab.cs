using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Doozy.Engine.UI;

public enum RankMode
{
    total,
    week,
    ourCommu,
    church
}

public class RankNodePrefab : MonoBehaviour
{
    public UIButton myBtn;

    public Image prizeImage;

    public Image headSkinImg;
    public Image bodySkinImg;

    public Image hairClothImg;
    public Image shirtClothImg;

    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;

    public Image eyeImg;
    public Image lipImg;


    //internal Sprite headSkinSprite;
    //internal Sprite bodySkinSprite;
    //internal Sprite legSkinSprite;

    //internal Sprite hairSprite;
    //internal Sprite shirtSprite;
    //internal Sprite pantsSprite;
    //internal Sprite shoesSprite;

    //internal Sprite glassesSprite;
    //internal Sprite earingSprite;
    //internal Sprite paintingSprite;
    //internal Sprite eyeSprite;
    //internal Sprite lipSprite;

    //internal Sprite effectSprite;


    
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI nickNameText;
    public TextMeshProUGUI churchText;
    public TextMeshProUGUI scoreText;

    [Header("공동체 랭크 변수")]
    public TextMeshProUGUI commuNameText;
    public TextMeshProUGUI commuMemberText;
    public TextMeshProUGUI commuScoreText;

    [Header("1,2,3등 스프라이트 이미지")]
    public Sprite[] prizeSprites;

    internal int rank;
    internal string nickName;
    internal string church;
    internal long score;

    internal string commuName;
    internal int commuMaxMember;
    internal int commuCurMember;
    internal long commuScore;
    internal int commuMarkIdx = 0;
    public Image commuMark;
    internal RankMode mode = RankMode.total;
    public Sprite[] commuMarkSprs;
    void Start()
    {
        churchText.text = church;
        if(rank == 1)
        {
            rankText.gameObject.SetActive(false);
            prizeImage.gameObject.SetActive(true);

            prizeImage.sprite = prizeSprites[0];
        }
        else if(rank == 2)
        {
            rankText.gameObject.SetActive(false);
            prizeImage.gameObject.SetActive(true);

            prizeImage.sprite = prizeSprites[1];
        }
        else if(rank == 3)
        {
            rankText.gameObject.SetActive(false);
            prizeImage.gameObject.SetActive(true);

            prizeImage.sprite = prizeSprites[2];
        }
        else
        {
            rankText.gameObject.SetActive(true);
            prizeImage.gameObject.SetActive(false);

            rankText.text = rank.ToString();
        }

        if (mode == RankMode.total)
        {
            nickNameText.text = nickName;
            //scoreText.text = score.ToString("#,##0") + " 점";
            scoreText.text = GlobalValue.GetUnitString(score) + " 점";
        }
        else if(mode == RankMode.week)
        {
            nickNameText.text = nickName;
            //scoreText.text = score.ToString("#,##0") + " 점";
            scoreText.text = GlobalValue.GetUnitString(score) + " 점";
        }
        else if(mode == RankMode.ourCommu)
        {
            nickNameText.text = nickName;
            //scoreText.text = score.ToString("#,##0") + " 점";
            scoreText.text = GlobalValue.GetUnitString(score) + " 점";
        }
        else if(mode == RankMode.church)
        {
            commuMark.sprite = commuMarkSprs[commuMarkIdx];
            
            commuNameText.text = commuName;
            commuMemberText.text = commuCurMember + " / " + commuMaxMember;
            
            commuScoreText.text = GlobalValue.GetUnitString(commuScore) + " 점";
        }

        myBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if (mode == RankMode.total || mode == RankMode.week)
            {
                GlobalValue.HapticVibration();
                ShowUserData();
            }
            else
            {
                GlobalValue.HapticVibration();
                ShowCommuData();
            }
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
        rud.nickName = nickName;
        popup.Show();
    }

    void ShowCommuData()
    {

    }
}
