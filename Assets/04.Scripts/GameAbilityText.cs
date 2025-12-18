using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Doozy.Engine.UI;
using KoreanTyper;
using UnityEngine.EventSystems;

public class GameAbilityText : MonoBehaviour
{
    public UIButton showBtn;
    public TextMeshProUGUI expValueText;
    public TextMeshProUGUI scoreValueText;
    public TextMeshProUGUI talentValueText;
    public TextMeshProUGUI heartValueText;

    public TextMeshProUGUI expDetailText;
    public TextMeshProUGUI scoreDetailText;
    public TextMeshProUGUI talentDetailText;
    public TextMeshProUGUI heartDetailText;

    public TextMeshProUGUI expDetailValueText;
    public TextMeshProUGUI scoreDetailValueText;
    public TextMeshProUGUI talentDetailValueText;
    public TextMeshProUGUI heartDetailValueText;


    public GameObject expContainer;
    public GameObject scoreContainer;
    public GameObject talentContainer;
    public GameObject heartContainer;

    public RectTransform panelRect;
    public AnimationCurve curve;
    public RectTransform containerTr;

    Coroutine showCo;
    bool isShow = false;
    bool touchThis = false;

    internal int textCoCount = 0;
    internal List<Coroutine> textCoList = new List<Coroutine>();

    public Color totalValueColor;
    public Color detailValueColor;

    PointerEventData eDCurPos;

    void Start()
    {
        expValueText.color = totalValueColor;
        scoreValueText.color = totalValueColor;
        talentValueText.color = totalValueColor;
        heartValueText.color = totalValueColor;

        expDetailValueText.color = detailValueColor;
        scoreDetailValueText.color = detailValueColor;
        talentDetailValueText.color = detailValueColor;
        heartDetailValueText.color = detailValueColor;


        panelRect.anchoredPosition = new Vector2(30.0f, panelRect.anchoredPosition.y);

        showBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            if(isShow == false) // 패널이 튀어나오고 있는 도중에는 다시 실행 불가
            {
                if (showCo != null) // 패널이 완전히 튀어나와있는 상태
                { 
                    StopCoroutine(showCo);
                    showCo = StartCoroutine(IShowPanel(true));
                }
                else // 패널이 들어가있는 상태
                    showCo = StartCoroutine(IShowPanel());
            }
        });
    }

    private void Update()
    {
        if (textCoCount > 0)
            showBtn.Interactable = false;
        else
            showBtn.Interactable = true;

        IsPointerOverUI();
    }

    public void InitGameAbilityText()
    {
        float expValue = 0;
        float scoreValue = 0;
        float talentValue = 0;
        float heartValue = 0;

        float expFriendValue = 0;
        float scoreFriendValue = 0;
        float talentFriendValue = 0;
        float heartFriendValue = 0;

        string expDetailStr = "";
        string scoreDetailStr = "";
        string talentDetailStr = "";
        string heartDetailStr = "";

        string expDetailValue = "";
        string scoreDetailValue = "";
        string talentDetailValue = "";
        string heartDetailValue = "";

        // 친구 능력치 정리
        foreach(FriendController nodeCtrl in FriendManager.assignedList)
        {
            if (nodeCtrl.friend.gameAbility != null)
            {
                int level = nodeCtrl.userFriend.level;

                for (int i = 0; i < nodeCtrl.friend.gameAbility.Length; i++)
                {
                    GameAbility gaNode = nodeCtrl.friend.gameAbility[i];
                    float addValue = (gaNode.startValue + ( ( (gaNode.endValue - gaNode.startValue) / 9) * (level - 1)));
                    if(addValue <= 0 )
                        continue;

                    if (nodeCtrl.friend.gameAbility[i].type == GameAbilityType.ExpBonus)
                    {
                        expValue += addValue;
                        expFriendValue += addValue;
                    }
                    else if(nodeCtrl.friend.gameAbility[i].type == GameAbilityType.ScoreBonus)
                    {
                        scoreValue += addValue;
                        scoreFriendValue += addValue;
                    }
                    else if (nodeCtrl.friend.gameAbility[i].type == GameAbilityType.TalentBonus)
                    {
                        talentValue += addValue;
                        talentFriendValue += addValue;
                    }
                    else if (nodeCtrl.friend.gameAbility[i].type == GameAbilityType.HeartBonus)
                    {
                        heartValue += addValue;
                        heartFriendValue += addValue;
                    }
                }
            }
        }

        if(expFriendValue > 0)
        { 
            expDetailStr = "친구\n";
            expDetailValue =expFriendValue.ToString("F1") + "%\n";
        }

        if (scoreFriendValue > 0)
        { 
            scoreDetailStr = "친구\n";
            scoreDetailValue =scoreFriendValue.ToString("F1") + "%\n";
        }
        if (talentFriendValue > 0)
        { 
            talentDetailStr = "친구\n";
            talentDetailValue =talentFriendValue.ToString("F1") + "%\n";
        }
        if (heartFriendValue > 0)
        { 
            heartDetailStr = "친구\n";
            heartDetailValue = heartFriendValue.ToString("F1") + "%\n";
        }

        // 공동체 능력치 정리
        if (GlobalValue.userData.churchNo > 1)
        {
            Community myCommu = new Community();
            for(int i =0; i < GlobalValue.communityList.Count; i++)
            {
                if(GlobalValue.communityList[i].no == GlobalValue.userData.churchNo)
                {
                    myCommu = GlobalValue.communityList[i];
                }
            }

            for (int i = 0; i < myCommu.gameAbility.Length; i++)
            {
                if (myCommu.gameAbility[i].startValue <= 0)
                    continue;

                if (myCommu.gameAbility[i].type == GameAbilityType.ExpBonus)
                {
                    expValue += myCommu.gameAbility[i].startValue;
                    expDetailStr += "공동체";
                    expDetailValue += myCommu.gameAbility[i].startValue + "%";
                }
                else if (myCommu.gameAbility[i].type == GameAbilityType.ScoreBonus)
                {
                    scoreValue += myCommu.gameAbility[i].startValue;
                    scoreDetailStr += "공동체";
                    scoreDetailValue += myCommu.gameAbility[i].startValue + "%";
                }
                else if (myCommu.gameAbility[i].type == GameAbilityType.TalentBonus)
                {
                    talentValue += myCommu.gameAbility[i].startValue;
                    talentDetailStr += "공동체";
                    talentDetailValue += myCommu.gameAbility[i].startValue + "%";
                }
                else if (myCommu.gameAbility[i].type == GameAbilityType.HeartBonus)
                {
                    heartValue += myCommu.gameAbility[i].startValue;
                    heartDetailStr += "공동체";
                    heartDetailValue += myCommu.gameAbility[i].startValue + "%";
                }
            }
        }

        if(expValue > 0)
        {
            expContainer.SetActive(true);
            string tempStr = expValue.ToString("F1") + "%";
            textCoList.Add(StartCoroutine(TypingScript(tempStr, expValueText)));
            if (!string.IsNullOrEmpty(expDetailStr))
            {
                textCoList.Add(StartCoroutine(TypingScript(expDetailStr, expDetailText)));
            }
            if(!string.IsNullOrEmpty(expDetailValue))
            {
                textCoList.Add(StartCoroutine(TypingScript(expDetailValue, expDetailValueText)));
            }
        }

        if (scoreValue > 0)
        {
            scoreContainer.SetActive(true);
            string tempStr = scoreValue.ToString("F1") + "%";
            textCoList.Add(StartCoroutine(TypingScript(tempStr, scoreValueText)));
            if (!string.IsNullOrEmpty(scoreDetailStr))
            {
                textCoList.Add(StartCoroutine(TypingScript(scoreDetailStr, scoreDetailText)));
            }
            if (!string.IsNullOrEmpty(scoreDetailValue))
            {
                textCoList.Add(StartCoroutine(TypingScript(scoreDetailValue, scoreDetailValueText)));
            }
        }

        if (talentValue > 0)
        {
            talentContainer.SetActive(true);
            string tempStr = talentValue.ToString("F1") + "%";
            textCoList.Add(StartCoroutine(TypingScript(tempStr, talentValueText)));
            if (!string.IsNullOrEmpty(talentDetailStr))
            {
                textCoList.Add(StartCoroutine(TypingScript(talentDetailStr, talentDetailText)));
            }
            if (!string.IsNullOrEmpty(talentDetailValue))
            {
                textCoList.Add(StartCoroutine(TypingScript(talentDetailValue, talentDetailValueText)));
            }
        }

        if (heartValue > 0)
        {
            heartContainer.SetActive(true);
            string tempStr = heartValue.ToString("F1") + "%";
            textCoList.Add(StartCoroutine(TypingScript(tempStr, heartValueText)));

            if (!string.IsNullOrEmpty(heartDetailStr))
            {
                textCoList.Add(StartCoroutine(TypingScript(heartDetailStr, heartDetailText)));
            }
            if (!string.IsNullOrEmpty(heartDetailValue))
            {
                textCoList.Add(StartCoroutine(TypingScript(heartDetailValue, heartDetailValueText)));
            }
        }

        string temp = expDetailStr + scoreDetailStr + talentDetailStr + heartDetailStr;

        if (string.IsNullOrEmpty(temp))
            GetComponent<CanvasGroup>().alpha = 0;
        else
            GetComponent<CanvasGroup>().alpha = 1;
    }

    public IEnumerator TypingScript(string str, TextMeshProUGUI textUI)
    {
        textCoCount++;

        int strTypingLength = str.GetTypingLength();
        textUI.text = "";

        // 텍스트 넣기
        for (int i = 0; i <= strTypingLength; i++)
        {
            textUI.text = str.Typing(i);
            yield return null;
        }

        textCoCount--;
    }

    internal void DelegateShowPanelCo()
    {
        if (showCo != null) // 패널이 완전히 튀어나와있는 상태
        {
            StopCoroutine(showCo);
            showCo = StartCoroutine(IShowPanel(true));
        }
        else // 패널이 들어가있는 상태
            showCo = StartCoroutine(IShowPanel());
    }

    IEnumerator IShowPanel(bool isShowing = false)
    {
        float timer = 0.0f;
        float hideTimer = 3.0f;
        isShow = true;

        if (isShowing == false)
        {
            while(true)
            { 
                timer += Time.deltaTime * 2.0f;
                panelRect.anchoredPosition = new Vector2(curve.Evaluate(timer), panelRect.anchoredPosition.y);

                if (timer > 1.0f)
                    break;

                yield return null;
            }
        }

        // 패널이 완전히 보여졌다면...
        isShow = false;
        
        // 몇 초 후 패널 사라지기
        while(hideTimer > 0)
        {
            if(!touchThis)
                hideTimer -= Time.deltaTime;
            yield return null;
        }
        
        //yield return new WaitForSeconds(3.0f);

        timer = 1.0f;

        while (true)
        {
            timer -= Time.deltaTime * 2.0f;
            panelRect.anchoredPosition = new Vector2(curve.Evaluate(timer), panelRect.anchoredPosition.y);
            if (timer <= 0.0f)
            {
                showCo = null;
                break;
            }

            yield return null;
        }
    }

    void IsPointerOverUI() // 현재 UI가 터치되고 있을 경우 하이드 타이머를 작동시키지 않음
    {
        eDCurPos = new PointerEventData(EventSystem.current);

        touchThis = false;

#if !UNITY_EDITOR && (UNITY_IPHONE || UNITY_ANDROID)
        if(Input.GetMouseButton(0))
        {
            List<RaycastResult> results = new List<RaycastResult>();
            for(int i =0; i< Input.touchCount; ++i)
            {
                eDCurPos.position = Input.GetTouch(i).position;
                results.Clear();
                EventSystem.current.RaycastAll(eDCurPos, results);
                if(results.Count > 0)
                {
                    for(int j = 0; j < results.Count; j++)
                    {
                        if(results[j].gameObject.name.Contains("GameAbilityText"))
                        {
                            touchThis = true;
                        }
                    }
                }
            }
        }
#else
        eDCurPos.position = Input.mousePosition;

        if(Input.GetMouseButton(0))
        {
            List<RaycastResult> results = new List<RaycastResult>();

            EventSystem.current.RaycastAll(eDCurPos, results);
            if(results.Count > 0)
            {
                for(int i =0; i < results.Count; i++)
                {
                    if(results[i].gameObject.name.Contains("GameAbilityText"))
                    {
                        touchThis = true;
                    }
                }
            }
        }
        #endif
    }
}