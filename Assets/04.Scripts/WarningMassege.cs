using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class WarningMassege : MonoBehaviour
{
    public TextMeshProUGUI messageText;
    internal string message = "";

    void Start()
    {
        messageText.text = message;
    }

    public void ConfirmBtnFunc()
    {
        Destroy(this.gameObject);
    }
}
