using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Teacher : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject dialogueBox;

    // Update is called once per frame
    void Update()
    {
        if(string.IsNullOrEmpty(dialogueText.text))
        {
            dialogueBox.SetActive(false);
        }
        else
            dialogueBox.SetActive(true);
    }
}
