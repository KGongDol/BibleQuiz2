using UnityEngine;
using Doozy.Engine.UI;

public class ReviewPopup : MonoBehaviour
{
    public RectTransform containerRect;

    public UIButton okBtn;
    public UIButton cancelBtn;

    UIPopup popup;

    void Start()
    {
        popup = GetComponent<UIPopup>();

        GlobalValue.ResizeRect(containerRect, 0.8f);

        okBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();

#if UNITY_ANDROID
            GoogleReview.Instance?.GooglePlayReview();
#elif UNITY_IOS
            Application.OpenURL("https://apps.apple.com/app/id<YOUR_APP_ID>");
#endif

            string prevVal = GameManager.Instance.heartText.text;
            prevVal = prevVal.Replace(",", "");

            if (int.TryParse(prevVal, out int result))
            {
                GameManager.Instance.GetQuizHeart(50, GameManager.Instance.lobbyHeartImg.transform, GameManager.Instance.heartText, result, GameManager.Instance.quizTalentEmitterPos);
            }

            // ���
            PlayerPrefs.SetInt("Review", 1);

            popup.Hide();
        }); 

        cancelBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();
            popup.Hide();
        });
    }
}
