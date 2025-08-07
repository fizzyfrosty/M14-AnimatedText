using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Febucci.UI;
using JFoundation;
using UnityEngine;
using UnityEngine.Events;


public enum AnimatedTextManagerState
{
    Done,
    ShowingText,
    Disabled,
}

public class AnimatedTextManager : MonoBehaviour, ScreenInputDelegate
{
    [Header("Internal Variables")]
    public ScreenInputController screenInput;

    public TypewriterByCharacter typewriter;

    AnimatedTextManagerState typingState;

    public event Action OnPlayerTouchedScreenWhenFinished;
    public event Action OnDidFinishShowingText;

    Action onFinishedShowingText;
    Action onTouchedWhenCompleted;


    ScreenInputController GetInput()
    {
        if (screenInput == null)
        {
            screenInput = gameObject.AddComponent<ScreenInputController>();
        }

        return screenInput;
    }

    TypewriterByCharacter GetCurrentTypewriter()
    {
        // if (typewriter == null)
        // {
        //     Debug.LogError("Current typewriter is null. Need to assign.");
        //     typewriter = gameObject.AddComponent<TypewriterByCharacter>();
        // }

        return typewriter;
    }

    public void SetTypewriter(TypewriterByCharacter typewriter)
    {
        this.typewriter = typewriter;
        // clear the appearances 
        if (this.typewriter.TextAnimator.Appearances.Count() > 0)
        {
            for (int i = 0; i < this.typewriter.TextAnimator.Appearances.Count(); i++)
            {
                this.typewriter.TextAnimator.Appearances[i] = null;
            }
        }

        this.typewriter.waitLong = this.typewriter.waitForNormalChars;
        this.typewriter.waitMiddle = this.typewriter.waitForNormalChars;
        this.typewriter.disappearanceSpeedMultiplier = 40;

        this.typewriter.onMessage.RemoveAllListeners();
        this.typewriter.onMessage.AddListener(OnMessage);

        this.typewriter.onTypewriterStart.RemoveAllListeners();
        this.typewriter.onTypewriterStart.AddListener(OnTypewriterStart);

        this.typewriter.onTextShowed.RemoveAllListeners();
        this.typewriter.onTextShowed.AddListener(OnTextShown);

        GetInput().SetDependencies(inputDelegate: this); // set up the input
    }

    public void ShowText(string textToShow, Action onFinishedShowingText = null, Action onTouchedWhenCompleted = null)
    {
        this.onFinishedShowingText = onFinishedShowingText;
        this.onTouchedWhenCompleted = onTouchedWhenCompleted;
        GetCurrentTypewriter().ShowText(textToShow);
        SetTypingState(AnimatedTextManagerState.ShowingText);
    }

    public void ClearTypewriter()
    {
        typewriter = null;
        screenInput.RemoveFromGameObject();
    }

    public void ShowAllCurrentTextImmediately()
    {
        GetCurrentTypewriter().SkipTypewriter();
        SetTypingState(AnimatedTextManagerState.Done);
    }

    void SetTypingState(AnimatedTextManagerState typingState)
    {
        this.typingState = typingState;
    }

    // ----------------------- Typewriter OnMessage callback ----------------------

    void OnMessage(Febucci.UI.Core.Parsing.EventMarker eventData)
    {
        // switch (eventData)
        // {
        //     case 
        // }
    }

    void OnTypewriterStart()
    {

    }

    void OnTextShown()
    {
        if (OnDidFinishShowingText != null)
        {
            OnDidFinishShowingText();
        }

        if (onFinishedShowingText != null)
        {
            onFinishedShowingText();
        }
    }

    // ----------------------- End of Typewriter OnMessage callback ----------------------

    // ------------------------ Touch Input Delegate ----------------------- 

    void ScreenInputDelegate.ScreenInputDidEnterPoint(Vector2 point)
    {
        if (GetCurrentTypewriter() != null)
        {

            switch (typingState)
            {
                case AnimatedTextManagerState.Done:
                    if (OnPlayerTouchedScreenWhenFinished != null)
                    {
                        OnPlayerTouchedScreenWhenFinished();
                    }

                    if (onTouchedWhenCompleted != null)
                    {
                        onTouchedWhenCompleted();
                    }
                    break;

                case AnimatedTextManagerState.ShowingText:
                    ShowAllCurrentTextImmediately();
                    break;
                case AnimatedTextManagerState.Disabled:
                    // do nothing if disabled
                    break;
            }
        }
    }

    void ScreenInputDelegate.ScreenInputDidMovePoint(Vector2 currentPoint)
    {
        // throw new System.NotImplementedException();
    }

    void ScreenInputDelegate.ScreenInputDidReleasePoint(Vector2 endingPoint)
    {
        // throw new System.NotImplementedException();
    }
    // ------------------------ Endn of Touch Input Delegate -----------------------
}
