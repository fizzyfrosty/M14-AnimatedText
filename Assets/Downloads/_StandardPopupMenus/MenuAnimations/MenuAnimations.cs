using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuAnimations : MonoBehaviour
{
    private float showTime = 0.25f;
    private float hideTime = 0.25f;

    public void AnimateShow(CanvasGroup canvasGroup, Action onComplete = null)
    {
        // Set initial alpha
        canvasGroup.alpha = 0;

        // Fade in 
        LeanTween.alphaCanvas(canvasGroup, to: 1.0f, time: showTime).setEase(LeanTweenType.easeOutSine).setOnComplete(onComplete).setIgnoreTimeScale(true);
    }

    public void AnimateHide(CanvasGroup canvasGroup, Action onComplete = null)
    {
        // Fade out
        LeanTween.alphaCanvas(canvasGroup, to: 0, time: hideTime).setOnComplete(() => {
            
            canvasGroup.gameObject.SetActive(false);

            if (onComplete != null)
            {
                onComplete();
            }
        }).setIgnoreTimeScale(true);
    }
}
