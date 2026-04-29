using UnityEngine;
using Doozy.Engine.UI;

public class NewsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SANews();
    }

    // 단답식 퀴즈 뉴스
    void SANews()
    {
        if (PlayerPrefs.HasKey("News_SA"))
        {
            if (PlayerPrefs.GetInt("News_SA") != 1)
            {
                UIPopup newsPopup = UIPopup.GetPopup("News_SA");
                if (newsPopup != null)
                {
                    PlayerPrefs.SetInt("News_SA", 1);
                    newsPopup.Show();
                }
            }
        }
        else
        {
            UIPopup newsPopup = UIPopup.GetPopup("News_SA");
            if (newsPopup != null)
            {
                PlayerPrefs.SetInt("News_SA", 1);
                newsPopup.Show();
            }
        }
    }

    // 넌센스 뉴스
    void NonsenseNews()
    {
        if (PlayerPrefs.HasKey("News_Nonsense"))
        {
            if (PlayerPrefs.GetInt("News_Nonsense") != 1)
            {
                UIPopup newsPopup = UIPopup.GetPopup("News_Nonsense");
                if (newsPopup != null)
                {
                    PlayerPrefs.SetInt("News_Nonsense", 1);
                    newsPopup.Show();
                }
            }
        }
        else
        {
            UIPopup newsPopup = UIPopup.GetPopup("News_Nonsense");
            if (newsPopup != null)
            {
                PlayerPrefs.SetInt("News_Nonsense", 1);
                newsPopup.Show();
            }
        }
    }
}
