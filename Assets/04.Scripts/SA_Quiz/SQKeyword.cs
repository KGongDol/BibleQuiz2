using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SQKeyword : MonoBehaviour
{
    public TextMeshProUGUI myKeyword;
    public Image myImg;
    private void Update()
    {
        if(string.IsNullOrWhiteSpace(myKeyword.text))
        {
            float alpha = myImg.color.a;
            if (alpha > 0.5f)
                alpha -= Time.deltaTime;
            // π›≈ı∏Ì
            myImg.color = new Color(1.0f, 1.0f, 1.0f, alpha);
        }
        else
        {
            float alpha = myImg.color.a;
            if (alpha < 0.8f)
                alpha += Time.deltaTime;
            myImg.color = new Color(1.0f, 1.0f, 1.0f, alpha);
        }
    }
}
