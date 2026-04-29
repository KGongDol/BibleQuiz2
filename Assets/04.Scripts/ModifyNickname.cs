using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using SimpleJSON;

public class ModifyNickname : MonoBehaviour
{
    [Header("닉네임 등록 패널")]
    public TMP_InputField nickNameIF;
    public TextMeshProUGUI nickNameTxt;
    public TextMeshProUGUI nickNameWarningTxt;
    public Button assignNickNameBtn;
    public Button cancelBtn;
    public GameObject warningMsgPrefab;
    public GameObject overlay;
    Transform canvasTr;

    string preNickText;
    bool isRegexNickname = false;
    string myStr;
    bool isOverlapNick = true;

    internal string userId;
    internal int userNo;

    public bool isIAP = false;

    public RectTransform containerRect;
    private void OnEnable()
    {
        GlobalValue.ResizeRect(containerRect, 0.8f);
    }

    void Start()
    {
        assignNickNameBtn.onClick.AddListener(() =>
        {
            if (!isIAP)
            {
                // 닉네임 재설정하기.
                StartCoroutine(IModifyNickname(userId, userNo, nickNameTxt.text));
            }
            else
            {
                // IAP 상품일 경우...
                IAPManager.Instance.DelegateOverlapCo(nickNameIF.text);
                Destroy(gameObject);
            }
        });

        if(cancelBtn != null)
        {
            cancelBtn.onClick.AddListener(() =>
            {
                Destroy(gameObject);
            });
        }

        canvasTr = GameObject.Find("Canvas").transform;
    }

    void Update()
    {
        // 닉네임 점검
        if (preNickText != nickNameTxt.text)
        {
            isRegexNickname = CheckNickNameIF();
            preNickText = nickNameTxt.text;
        }
    }

    Coroutine nickCheckCo;

    bool CheckNickNameIF()
    {
        Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
        Color enableColor = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);
        // 닉네임 정규식
        Regex regexNick = new Regex(@"^[가-힣a-zA-Z][가-힣a-zA-Z0-9]{1,11}$"); // 2글자이상 12글자이하
        nickNameIF.text = nickNameIF.text.Trim();

        myStr = Regex.Replace(nickNameTxt.text, @"[^가-힣ㆍᆞᆢa-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);
        myStr = myStr.Replace("<u>", string.Empty);
        myStr = myStr.Replace("</u>", string.Empty);
        nickNameIF.text = Regex.Replace(nickNameIF.text, @"[^가-힣ㆍᆞᆢa-zA-Z0-9ㄱ-ㅎㅏ-ㅣ<u></u>]", string.Empty, RegexOptions.Singleline);
        if (nickNameIF.isFocused)
        {
            nickNameWarningTxt.color = enableColor;
            assignNickNameBtn.interactable = true;

            if (System.Text.Encoding.Default.GetByteCount(myStr) < 4)
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.too_short");
                nickNameWarningTxt.color = disableColor;
                assignNickNameBtn.interactable = false;
                return false;
            }
            else if (System.Text.Encoding.Default.GetByteCount(myStr) > 24)
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.too_long");
                nickNameWarningTxt.color = disableColor;
                assignNickNameBtn.interactable = false;
                return false;
            }
            else if (regexNick.IsMatch(myStr))
            {
                // 정규식 닉네임 매치되는 경우
                // 중복검사
                if (nickNameIF.isFocused)
                {
                    // 아래 코드는 웹 코루틴에서 동작
                    if (nickCheckCo != null)
                        StopCoroutine(nickCheckCo);

                    nickCheckCo = StartCoroutine(ICheckOverlapNick(myStr));
                }
            }
            else
            {
                // 정규식 닉네임 매치되지 않는 경우
                nickNameWarningTxt.gameObject.SetActive(true);
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.invalid");
                nickNameWarningTxt.color = disableColor;
                assignNickNameBtn.interactable = false;
                return false;
            }
        }

        return true;
    }

    IEnumerator IModifyNickname(string userId, int userNo, string nickName)
    {
        WWWForm form = new WWWForm();

        form.AddField("Input_Id", userId);
        form.AddField("Input_UserNo", userNo);
        form.AddField("Input_NickName", nickName);

        if (string.IsNullOrWhiteSpace(nickName))
        {
            Instantiate(warningMsgPrefab, canvasTr).GetComponent<WarningMessageFade>().warningMsg.text = LocalizationTable.Get("nickname.inappropriate");
            yield break;
        }
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.ModifyNicknameUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("Success"))
            {
                // 유저 등록 성공

                GlobalValue.userData.nickName = nickName;
                GlobalValue.userData.id = userId;
                GlobalValue.userData.no = userNo;

                // 현재 팝업창 닫기
                Destroy(gameObject);
                LoadingSceneManager.LoadScene("03.Game");
            }
            else if (sz.Contains("Override"))
            {
                // 닉네임 중복
                WarningMessageFade wmsg = Instantiate(warningMsgPrefab, GameObject.Find("Canvas").transform).GetComponent<WarningMessageFade>();
                wmsg.warningMsg.text = LocalizationTable.Get("nickname.duplicate");
            }
            else
            {
                // 유저 등록 실패
                WarningMessageFade wmsg = Instantiate(warningMsgPrefab, GameObject.Find("Canvas").transform).GetComponent<WarningMessageFade>();
                wmsg.warningMsg.text = LocalizationTable.Get("error.account");
            }
        }
    }

    IEnumerator ICheckOverlapNick(string nick)
    {
        Color disableColor = new Color(253.0f / 255.0f, 125.0f / 255.0f, 199.0f / 255.0f);
        Color enableColor = new Color(146.0f / 255.0f, 253.0f / 255.0f, 125.0f / 255.0f);
        WWWForm form = new WWWForm();
        form.AddField("Input_Nick", nick.Trim());
        Debug.LogWarning(nick.Trim());
        UnityWebRequest www = UnityWebRequest.Post(GlobalValue.checkOverlapNickUrl, form);

        yield return www.SendWebRequest();

        if (www.error == null)
        {
            System.Text.Encoding enc = System.Text.Encoding.UTF8;
            string sz = enc.GetString(www.downloadHandler.data);

            if (sz.Contains("NickName already exist"))
            {
                // 중복되는 닉네임일 경우
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.duplicate");
                nickNameWarningTxt.color = disableColor;
                isOverlapNick = true;
                nickCheckCo = null;
                assignNickNameBtn.interactable = false;
                yield break;
            }
            else if (sz.Contains("It is usable NickName"))
            {
                // 사용가능한 닉네임일 경우
                nickNameWarningTxt.text = LocalizationTable.Get("nickname.available");
                nickNameWarningTxt.color = enableColor;
                isOverlapNick = false;
                nickCheckCo = null;
                assignNickNameBtn.interactable = true;
                yield break;
            }
            else
            {
                nickCheckCo = null;
                yield break;
            }
        }
        nickCheckCo = null;
        yield break;
    }
}
