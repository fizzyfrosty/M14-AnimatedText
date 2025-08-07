using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;
using UnityEngine.UI;
using Febucci.UI;

public class SampleAnimatedTextSceneController : MonoBehaviour
{
    [Header("Required Variables")]
    public Button testButton;
    public PopupMenusContainer popupMenus;
    Debugger debugger;
    public TypewriterByCharacter typewriter;

    [Header("Internal Variables")]
    public AnimatedTextManager textManager;

    // Add a Text Animator, and a TypeWriter to TextMeshPro object. Then animate.

    void Awake()
    {
        debugger = DependencyLoader.LoadGameObject<Debugger>(prefabName: "Debugger", this, gameObject) as Debugger;
    }

    // Start is called before the first frame update
    void Start()
    {
        popupMenus.DisableAllPopupMenus();

        SetupTestButton();
        // SetupTextAnimatorWhenCompleted();
    }

    AnimatedTextManager GetTextManager()
    {
        if (textManager == null)
        {
            textManager = gameObject.AddComponent<AnimatedTextManager>();
        }

        return textManager;
    }

    string GetText()
    {
        string text = "This is a test <wiggle a=0.1 f=5>animated</> text. This is the next text. ";
        text += "This is a really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really, really ";
        text += "long line of text.";

        return text;
    }

    void SetupTextAnimatorWhenCompleted()
    {
        GetTextManager().OnPlayerTouchedScreenWhenFinished += () =>
        {
            OnAnimatedTextTouchedWhenCompleted();    
        };
    }

    void OnAnimatedTextTouchedWhenCompleted()
    {
        // typewriter.StartDisappearingText();
        GetTextManager().ShowText("");
        GetTextManager().ClearTypewriter();
    }

    void ShowAnimatedText()
    {
        GetTextManager().SetTypewriter(typewriter);
        GetTextManager().ShowText(GetText(), onFinishedShowingText: () =>
            {
                Debug.Log("Finished showing text. Can display buttons or whatnot.");
            },
        onTouchedWhenCompleted: () =>
            {
                OnAnimatedTextTouchedWhenCompleted();
            });
    }

    void SetupTestButton()
    {
        testButton.onClick.RemoveAllListeners();
        testButton.onClick.AddListener(() =>
        {
            ShowAnimatedText();
            // popupMenus.testButtonsMenu.Show();
        });

        // popupMenus.testButtonsMenu.SetButtonAtIndex(index: 0, buttonName: "Create New", buttonAction: () => 
        // {

        // });

        // popupMenus.testButtonsMenu.SetButtonAtIndex(index: 1, buttonName: "Save", buttonAction: () => 
        // {

        // });

        // popupMenus.testButtonsMenu.SetButtonAtIndex(index: 2, buttonName: "Load", buttonAction: () => 
        // {

        // });

        // popupMenus.testButtonsMenu.SetButtonAtIndex(index: 3, buttonName: "Delete Save", buttonAction: () => 
        // {

        // });

        // popupMenus.testButtonsMenu.SetButtonAtIndex(index: 4, buttonName: "Generate Data", buttonAction: () => 
        // {

        // });
    }

}
