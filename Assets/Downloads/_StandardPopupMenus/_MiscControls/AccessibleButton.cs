using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;
using TMPro;
using UnityEngine.UI;

public class AccessibleButton : MonoBehaviour
{
    [Header("Required Variables")]
    public TMP_Text buttonText;


    void Awake()
    {
        DependencyLoader.DependencyCheck<TMP_Text>(dependency: buttonText, this, gameObject, debugger:null);
    }

    public void SetName(string buttonName)
    {
        buttonText.text = buttonName;
    }

    public void SetAction(Action buttonAction)
    {
        Button thisButton = gameObject.GetComponent<Button>();

        if (thisButton)
        {
            thisButton.onClick.RemoveAllListeners();
            thisButton.onClick.AddListener(() => 
            {
                if (buttonAction != null)
                {
                    buttonAction();
                }
            });
        }
    }
}
