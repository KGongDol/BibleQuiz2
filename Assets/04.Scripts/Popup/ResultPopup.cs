using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;

public class ResultPopup : MonoBehaviour
{
    public TextMeshProUGUI correctNumTxt;
    public TextMeshProUGUI scoreTxt;
    public TextMeshProUGUI expTxt;
    public TextMeshProUGUI talentTxt;
    public TextMeshProUGUI heartTxt;
    public GameObject lvUpPrefab;
    public UIButton okBtn;
    public Slider expSlider;

    [Header("������ �̹���")]
    public Image headImg;
    public Image bodyImg;
    public Image legImg;

    public Image hairImg;
    public Image shirtImg;
    public Image pantsImg;
    public Image shoesImg;

    public Image glassesImg;
    public Image earingImg;
    public Image paintingImg;

    public Image eyeImg;
    public Image lipImg;

    internal int totalQuiz;
    internal int correctQuiz;
    internal int score;
    internal int exp;
    internal int talent;
    internal int heart;

    internal int quizStep = 0;

    bool isSkip = false;

    public RectTransform containerRect;
    int reviewCount = 4;
    private void Awake()
    {
        expSlider.value = ((float)GlobalValue.userData.exp / (float)GlobalValue.needExpArray[GlobalValue.userData.level - 1]);
        //SetProfile();
    }

    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.7f);
    }

    void Start()
    {
        okBtn.Interactable = false;
        okBtn.OnClick.OnTrigger.Event.AddListener(() => {
            GameManager gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            gameManager.GetComponent<GameManager>().EmptyText();
            StartCoroutine(FindObjectOfType<PlayerController>().AvatarMode(true));
            
            // ������ ��� 8�� �̻��� ��� ���鱤�� ����
            if(quizStep >= 8 && (GlobalValue.quizChallengeNum % 3 == 2) && !GlobalValue.userData.removeAd)
            {
                GoogleAdmob admob = FindObjectOfType<GoogleAdmob>();
                if(admob != null)
                {
                    admob.LoadFrontAd();
                }
            }
            else
            {
                // ���� ���� (2�� �̻�) -> ������ ��� 6���� �� �ؾ� ���� ����
                reviewCount += GlobalValue.quizChallengeNum;
                if(reviewCount % 5 == 0 && (totalQuiz - correctQuiz) < 4
                    && PlayerPrefs.GetInt("Review", 0) == 0)
                {
                    UIPopup popup = UIPopup.GetPopup("ReviewPopup");
                    if(popup != null)
                    {
                        popup.Show();
                    }
                }
            }
            gameManager.ClearSAKeyword();

            for (int i = 0; i < FriendManager.assignedList.Count; i++)
            {
                FriendManager.assignedList[i].myText.color = Color.black;
                FriendManager.assignedList[i].myText.fontStyle = TMPro.FontStyles.Normal;
            }

            okBtn.Interactable = false;
            GlobalValue.quizChallengeNum++;

            gameManager.ReturnMoneyBack();
            gameManager.UpdateUserMoney();

            GlobalValue.HapticVibration();
            GetComponent<UIPopup>().Hide();
        });

        StartCoroutine(ICorrectQuiz());
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            isSkip = true;
    }

    void SetProfile()
    {
        PlayerController pc = FindObjectOfType<PlayerController>();

        headImg.sprite = pc.headSkinImg.sprite;
        bodyImg.sprite = pc.bodySkinImg.sprite;
        legImg.sprite = pc.legStand.sprite;

        hairImg.sprite = pc.hairImg.sprite;
        shirtImg.sprite = pc.shirtImg.sprite;
        pantsImg.sprite = pc.pantsStandCloth.sprite;
        shoesImg.sprite = pc.shoesStandCloth.sprite;

        eyeImg.sprite = pc.eyeImg.sprite;
        lipImg.sprite = pc.lipImg.sprite;

        glassesImg.sprite = pc.glassesImg.sprite;
        earingImg.sprite = pc.earingImg.sprite;
        paintingImg.sprite = pc.paintingImg.sprite;

        if (glassesImg.sprite == null)
            glassesImg.gameObject.SetActive(false);

        if (earingImg.sprite == null)
            earingImg.gameObject.SetActive(false);

        if (paintingImg.sprite == null)
            paintingImg.gameObject.SetActive(false);


    }

    IEnumerator ICorrectQuiz() // ���� ���� ����
    {
        int correctCount = 0;
        while (true)
        {
            if (isSkip)
            {
                correctCount = correctQuiz;
                isSkip = false;
            }

            correctNumTxt.text = correctCount + "/" + totalQuiz;

            if (correctCount >= correctQuiz)
            {
                // ���� ���� ����
                StartCoroutine(IGetScore());
                yield break;
            }
            else
            {
                correctCount++;
                yield return new WaitForSeconds(0.1f);
            }
        }
    }

    IEnumerator IGetScore()
    {
        int getScore = 0;
        while (true)
        {
            if (isSkip)
            {
                getScore = score;
                isSkip = false;
            }

            scoreTxt.text = getScore.ToString("#,##0") + " ��";

            if(getScore >= score)
            {
                // ���� ����
                StartCoroutine(IGetTalent());

                yield break;
            }
            else
            {
                getScore++;
                yield return new WaitForSeconds(0.001f);
            }
        }
    }

    IEnumerator IGetExp()
    {
        int getExp = 0;
        int curLevel = GlobalValue.userData.level;
        float curExp = (float)GlobalValue.userData.exp;
        while (true)
        {
            if (isSkip)
            {
                getExp = exp;
                isSkip = false;
            }

            expTxt.text = getExp.ToString("#,##0") + "exp";
            expSlider.value = ((float)(curExp) / (float)GlobalValue.needExpArray[curLevel - 1]);

            if(expSlider.value >=1)
            {
                // ������ ����
                expSlider.value = 0;
                curLevel++;
                curExp = 0;
                Instantiate(lvUpPrefab, expSlider.transform);
            }

            if (getExp >= exp)
            {
                // ��������
                okBtn.Interactable = true;
                yield break;
            }
            else
            {
                getExp++;
                curExp+=1;
                yield return new WaitForSeconds(0.001f);
            }
        }
    }

    IEnumerator IGetTalent()
    {
        int getTalent = 0;
        while(true)
        {
            if (isSkip)
            {
                getTalent = talent;
                isSkip = false;
            }

            talentTxt.text = getTalent.ToString("#,##0");

            if(getTalent >= talent)
            {
                StartCoroutine(IGetHeart());
                yield break;
            }
            else
            {
                getTalent++;
                yield return new WaitForSeconds(0.001f);
            }
        }
    }

    IEnumerator IGetHeart()
    {
        int getHeart = 0;
        while (true)
        {
            if (isSkip)
            {
                getHeart = heart;
                isSkip = false;
            }

            heartTxt.text = getHeart.ToString("#,##0");

            if (getHeart >= heart)
            {
                okBtn.Interactable = true;
                StartCoroutine(IGetExp());
                yield break;
            }
            else
            {
                getHeart++;
                yield return new WaitForSeconds(0.001f);
            }
        }
    }
}
