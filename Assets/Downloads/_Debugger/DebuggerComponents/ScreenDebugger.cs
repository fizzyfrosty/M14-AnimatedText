using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenDebugger : MonoBehaviour
{
    /*
        How to use:
        1) Attach to a gameObject
        2) Set to Debugger as the screen debugger
        3) Profit!

    */
    public string labelText{get;internal set;}
    private float yOffset;

    private int labelFontSize = 16;

    private bool isEnabled = true;

    void OnGUI()
    {
        if (isEnabled)
        {
            GUI.skin.label.fontSize = labelFontSize;
            GUI.Label(new Rect(10, 10 - yOffset, 500, 500), labelText);
        }
        
        /*if (GUI.Button(new Rect(10, 10, 150, 100), "I am a button"))
        {
            print("You clicked the button!");
        }*/
    }

    public void Log(string loggingString)
    {
        labelText = loggingString + "\n" + labelText;
    }

    public void SetYOffset(float yOffset)
    {
        this.yOffset = yOffset;
    }

    public void SetFontSize(int fontSize)
    {
        labelFontSize = fontSize;
    }

    public void Enable()
    {
        isEnabled = true;
    }

    public void Disable()
    {
        isEnabled = false;
    }
}
