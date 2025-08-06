using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JFoundation;

public class ConfirmationMenu : MonoBehaviour
{
    [Header("Required Variables")]
    public TMP_Text messageText;
    public Button cancelButton;
    public Button okButton;
    public TMP_Text okButtonText;
    public Button redOkButton;
    public TMP_Text redOkButtonText;
    public Button backgroundButton;


    Action cancelAction = null;
    Action okAction = null;

    Debugger debugger;
    MenuAnimations _menuAnimations;


    void Awake()
    {
        debugger = DependencyLoader.LoadGameObject<Debugger>("Debugger", this, gameObject) as Debugger;

        DependencyLoader.DependencyCheck<TMP_Text>(dependency: messageText, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<Button>(dependency: cancelButton, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<Button>(dependency: okButton, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<TMP_Text>(dependency: okButtonText, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<Button>(dependency: redOkButton, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<TMP_Text>(dependency: redOkButtonText, this, gameObject, debugger);
        DependencyLoader.DependencyCheck<Button>(dependency: backgroundButton, this, gameObject, debugger);
    }

    public void Show(string message, Action okAction, Action cancelAction, bool isOkButtonRed = false, string okButtonName = "Ok", Action onComplete = null)
    {
        this.okAction = okAction;
        this.cancelAction = cancelAction;

        gameObject.SetActive(true);

        SetOkButtonName(okButtonName);
        EnableAllButtons();
        SetButtonActions();
        CancelAllAnimations();
        SetMessageText(message);
        SetOkButton(isButtonRed: isOkButtonRed);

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

    private void SetMessageText(string message)
    {
        this.messageText.text = message;
    }

    private void SetOkButton(bool isButtonRed)
    {
        okButton.gameObject.SetActive(!isButtonRed);
        redOkButton.gameObject.SetActive(isButtonRed);
    }

    private void SetOkButtonName(string okButtonName)
    {
        okButtonText.text = okButtonName;
        redOkButtonText.text = okButtonName;
    }

    private void SetButtonActions()
    {
        cancelButton.onClick.RemoveAllListeners();
        cancelButton.onClick.AddListener(() => {
            if (cancelAction != null)
            {
                cancelAction();
            }

            DisableAllButtons();
        });

        // backgroundButton.onClick.RemoveAllListeners();
        // backgroundButton.onClick.AddListener(() => {
        //     if (cancelAction != null)
        //     {
        //         cancelAction();
        //     }

        //     DisableAllButtons();
        // });

        okButton.onClick.RemoveAllListeners();
        okButton.onClick.AddListener(() => {
            if (okAction != null)
            {
                okAction();
            }

            DisableAllButtons();
        });

        redOkButton.onClick.RemoveAllListeners();
        redOkButton.onClick.AddListener(() => {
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
        cancelButton.interactable = isInteractable;
        backgroundButton.interactable = isInteractable;
    }
}

