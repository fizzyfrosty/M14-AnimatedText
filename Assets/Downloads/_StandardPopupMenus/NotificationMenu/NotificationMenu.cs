using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using JFoundation;

public class NotificationMenu : MonoBehaviour
{
    [Header("Required Variables")]    
    public TMP_Text messageText;
    public Button okButton;
    public TMP_Text okButtonText;
    MenuAnimations _menuAnimations;

    [Header("Optional Variables")]
    public TMP_Text messageTitle;
    public Button backgroundButton;

    Action okAction;

    void Awake()
    {
        //DependencyLoader.DependencyCheck<TMP_Text>(dependency: messageTitle, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<TMP_Text>(dependency: messageText, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<Button>(dependency: okButton, this, gameObject, debugger:null);
        //DependencyLoader.DependencyCheck<Button>(dependency: backgroundButton, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<TMP_Text>(dependency: okButtonText, this, gameObject, debugger:null);
    }

    public void Show(string title, string message, Action okAction, string okButtonName = "Ok", Action onComplete = null)
    {
        this.okAction = okAction;

        gameObject.SetActive(true);

        SetOkButtonName(okButtonName);
        SetButtonActions();
        EnableAllButtons();
        CancelAllAnimations();
        SetMessageTitle(title);
        SetMessageText(message);

        CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();

        MenuAnimations menuAnimations = GetMenuAnimationsObject();
        if (menuAnimations)
        {
            menuAnimations.AnimateShow(canvasGroup: canvasGroup, onComplete);
        }
    }

    MenuAnimations GetMenuAnimationsObject()
    {
        if (_menuAnimations == null)
        {
            _menuAnimations = DependencyLoader.LoadGameObject<MenuAnimations>(prefabName: "MenuAnimations", this, gameObject) as MenuAnimations;
        }

        return _menuAnimations;
    }

    public void Hide(Action onComplete = null)
    {
        // Disable all buttons
        DisableAllButtons();
        CancelAllAnimations();

        CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();

        MenuAnimations menuAnimations = GetMenuAnimationsObject();
        if (menuAnimations)
        {
            menuAnimations.AnimateHide(canvasGroup: canvasGroup, onComplete);
        }
    }

    private void SetMessageTitle(string title)
    {
        if (this.messageTitle)
        {
            this.messageTitle.text = title;
        }
    }

    private void SetMessageText(string message)
    {
        this.messageText.text = message;
    }

    private void SetOkButtonName(string okButtonName)
    {
        okButtonText.text = okButtonName;
    }

    private void SetButtonActions()
    {
        if (backgroundButton)
        {
            backgroundButton.onClick.RemoveAllListeners();
            backgroundButton.onClick.AddListener( () => 
            {
                if (okAction != null)
                {
                    okAction();
                }

                DisableAllButtons();
            });
        }

        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(() => {
            if (okAction != null)
            {
                okAction();
            }

            DisableAllButtons();
        });
    }

    private void CancelAllAnimations()
    {
        LeanTween.cancel(gameObject);
    }

    public void EnableAllButtons()
    {
        SetAllButtonsActive(true);
    }

    public void DisableAllButtons()
    {
        SetAllButtonsActive(false);
    }

    private void SetAllButtonsActive(bool isInteractable)
    {
        okButton.interactable = isInteractable;
    }
}
