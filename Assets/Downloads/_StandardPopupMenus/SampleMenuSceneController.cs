using System;
using System.Collections;
using System.Collections.Generic;
using JFoundation;
using UnityEngine;
using UnityEngine.UI;

public class SampleMenuSceneController : MonoBehaviour
{
    [Header("Required Variables")]
    public PopupMenusContainer popupMenus;
    public Button testButton;

    // Start is called before the first frame update

    void Awake()
    {
        DependencyLoader.DependencyCheck<PopupMenusContainer>(dependency: popupMenus, this, gameObject, debugger: null);
    }

    void Start()
    {
        popupMenus.DisableAllPopupMenus();
        SetupMainTestButton();
        SetupTestButtonOne();
        SetupTestButtonTwo();
    }

    void ShowNotificationMenu()
    {
        string message = "This is an important message!";
        Action okAction = () => 
        {
            popupMenus.notificationMenu.Hide();
        };

        popupMenus.notificationMenu.Show(title: "", message: message, okAction: okAction, okButtonName: "Got it!");
    }

    void ShowConfirmationMenu()
    {
        string message = "Would you like to?";
        Action okAction = () => 
        {
            popupMenus.confirmationMenu.Hide();
        };

        Action cancelAction = () => 
        {
            popupMenus.confirmationMenu.Hide();
        };

        popupMenus.confirmationMenu.Show(message: message, okAction: okAction, cancelAction: cancelAction, isOkButtonRed: false, okButtonName: "Okdoke", onComplete: null);
    }

    void SetupTestButtonOne()
    {
        popupMenus.testButtonsMenu.SetButtonAtIndex(index:0, buttonName:"Notification", buttonAction: () => 
        {
            ShowNotificationMenu();
        });
    }

    void SetupTestButtonTwo()
    {
        popupMenus.testButtonsMenu.SetButtonAtIndex(index:1, buttonName:"Confirmation", buttonAction: () => 
        {
            ShowConfirmationMenu();
        });
    }

    void SetupMainTestButton()
    {
        testButton.onClick.RemoveAllListeners();
        testButton.onClick.AddListener(()=>
        {
            popupMenus.testButtonsMenu.Show();
        });
    }
}
