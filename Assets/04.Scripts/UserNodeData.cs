using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UserNodeData : MonoBehaviour
{
    public Button kickBtn;

    public TextMeshProUGUI numText;
    public TextMeshProUGUI partText;
    public TextMeshProUGUI nameText;

    internal int num;
    internal string part;
    internal string myName;

    internal int actNum = -1;

    // Start is called before the first frame update
    void Start()
    {
        numText.text = num.ToString();
        partText.text = part;
        nameText.text = myName;

        kickBtn.onClick.AddListener(() =>
        {
            GameManager gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        });
    }
}
