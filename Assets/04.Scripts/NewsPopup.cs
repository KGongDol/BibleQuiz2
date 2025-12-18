using UnityEngine;
using UnityEngine.UI;
using Doozy.Engine.UI;

public class NewsPopup : MonoBehaviour
{
    public UIButton nextBtn;
    public UIButton prevBtn;
    public UIButton closeBtn;

    public GameObject[] newsImgList;

    public RectTransform containerTr;

    int curIdx = 0;

    void OnEnable()
    {
        float width = Screen.width * 1f;
        float height = width / containerTr.sizeDelta.x * containerTr.sizeDelta.y;
        containerTr.sizeDelta = new Vector2(width, height);
        prevBtn.gameObject.SetActive(false);
        closeBtn.gameObject.SetActive(false);

        for (int i =0; i < newsImgList.Length; i++)
        {
            if(i > 0)
            {
                newsImgList[i].SetActive(false);
            }
        }
    }

    void Start()
    {
        nextBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();

            if (curIdx < newsImgList.Length-1)
            {
                curIdx++;
                
                for(int i =0; i < newsImgList.Length; i++)
                {
                    int index = i;
                    if(index == curIdx)
                        newsImgList[index].SetActive(true);
                    else
                        newsImgList[index].SetActive(false);
                }
            }

            if(curIdx == newsImgList.Length -1)
            {
                closeBtn.gameObject.SetActive(true);
                nextBtn.gameObject.SetActive(false);
            }
            prevBtn.gameObject.SetActive(true);
            if (curIdx > newsImgList.Length -1)
                curIdx = newsImgList.Length - 1;
        });

        prevBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();

            if (curIdx > 0)
            {
                curIdx--;

                for(int i =0; i < newsImgList.Length; i++)
                {
                    int index = i;

                    if (index == curIdx)
                        newsImgList[index].SetActive(true);
                    else
                        newsImgList[index].SetActive(false);
                }
            }

            if (curIdx < newsImgList.Length - 1)
            {
                closeBtn.gameObject.SetActive(false);
            }
            nextBtn.gameObject.SetActive(true);

            if(curIdx == 0)
                prevBtn.gameObject.SetActive(false);

            if (curIdx < 0)
                curIdx = 0;
        });

        closeBtn.OnClick.OnTrigger.Event.AddListener(() =>
        {
            GlobalValue.HapticVibration();

            GetComponent<UIPopup>().Hide();
        });
    }
}
