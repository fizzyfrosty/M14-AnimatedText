using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;

public class PopupMenusContainer : MonoBehaviour
{
    [Header("Required Variables")]
    public NotificationMenu notificationMenu;
    public ConfirmationMenu confirmationMenu;
    public TestButtonsMenu testButtonsMenu;

    void Awake()
    {
        DependencyLoader.DependencyCheck<NotificationMenu>(dependency: notificationMenu, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<ConfirmationMenu>(dependency: confirmationMenu, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<TestButtonsMenu>(dependency: testButtonsMenu, this, gameObject, debugger:null);
    }

    public void DisableAllPopupMenus()
    {
        notificationMenu.gameObject.SetActive(false);
        confirmationMenu.gameObject.SetActive(false);
        testButtonsMenu.gameObject.SetActive(false);
    }
}
