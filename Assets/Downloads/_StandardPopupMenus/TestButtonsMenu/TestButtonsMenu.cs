using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;
using UnityEngine.UI;

public class TestButtonsMenu : MonoBehaviour
{
    [Header("Required Variables")]
    public Transform testButtonsContainer;
    public Button backgroundButton;

    MenuAnimations _menuAnimations;

    void Awake()
    {
        DependencyLoader.DependencyCheck<Transform>(dependency: testButtonsContainer, this, gameObject, debugger:null);
        DependencyLoader.DependencyCheck<Button>(dependency: backgroundButton, this, gameObject, debugger:null);
    }

    public void Show(Action onComplete = null)
    {
        gameObject.SetActive(true);

        SetBackgroundButtonToHide();

        CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();

        MenuAnimations menuAnimations = GetMenuAnimationsObject();
        if (menuAnimations)
        {
            menuAnimations.AnimateShow(canvasGroup: canvasGroup, onComplete);
        }
    }

    public void Hide(Action onComplete = null)
    {
        CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();

        MenuAnimations menuAnimations = GetMenuAnimationsObject();
        if (menuAnimations)
        {
            menuAnimations.AnimateHide(canvasGroup: canvasGroup, onComplete);
        }
    }

    void SetBackgroundButtonToHide()
    {
        backgroundButton.onClick.RemoveAllListeners();
        backgroundButton.onClick.AddListener(()=>
        {
            Hide();
        });
    }

    MenuAnimations GetMenuAnimationsObject()
    {
        if (_menuAnimations == null)
        {
            _menuAnimations = DependencyLoader.LoadGameObject<MenuAnimations>(prefabName: "MenuAnimations", this, gameObject) as MenuAnimations;
        }

        return _menuAnimations;
    }

    public AccessibleButton GetButtonAtIndex(int index)
    {
        AccessibleButton button = null;

        if (testButtonsContainer.childCount > index)
        {
            Transform buttonTransform = testButtonsContainer.GetChild(index);

            AccessibleButton buttonComponent = buttonTransform.gameObject.GetComponent<AccessibleButton>();

            if (buttonComponent)
            {
                button = buttonComponent;
            }
        }

        return button;
    }

    public void SetButtonAtIndex(int index, string buttonName, Action buttonAction)
    {
        AccessibleButton button = GetButtonAtIndex(index);

        if (button)
        {
            button.SetName(buttonName);
            button.SetAction(buttonAction);
        }
        
    }
}
