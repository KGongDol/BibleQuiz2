using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Doozy.Engine.UI;

public class UIManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowPopup(string name)
    {
        UIPopup popup = UIPopup.GetPopup(name);

        if (popup == null)
            return;

        popup.HideOnBackButton = true;
        popup.HideOnClickOverlay = true;

        popup.HideOnAnyButton = false;
        popup.HideOnClickContainer = false;
        popup.HideOnClickAnywhere = false;

        popup.Show();
    }
}
 