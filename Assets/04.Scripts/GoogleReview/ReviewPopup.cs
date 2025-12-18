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
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.Soonta.BibleQuizChallenge");
#endif

            GameManager gameManager = FindObjectOfType<GameManager>();
            string prevVal = gameManager.heartText.text;
            prevVal = prevVal.Replace(",", "");

            if (int.TryParse(prevVal, out int result))
            {
                gameManager.GetQuizHeart(50, gameManager.lobbyHeartImg.transform, gameManager.heartText, result, gameManager.quizTalentEmitterPos);
            }

            // ±â·Ï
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
