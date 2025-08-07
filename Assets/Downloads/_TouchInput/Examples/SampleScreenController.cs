using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;


/// <summary>
/// Copy this class to make your custom screen controller for touch input
/// </summary>
public class SampleScreenController : MonoBehaviour, ScreenInputDelegate
{
    [Header("Internal Variables")]
    public ScreenInputController screenInputController;
    
    Debugger debugger;

    void Awake()
    {
        debugger = DependencyLoader.LoadGameObject<Debugger>("Debugger", this, gameObject) as Debugger;

        screenInputController = gameObject.AddComponent<ScreenInputController>();
        screenInputController.SetDependencies(inputDelegate: this);
    }

    // --------------- Screen Input Notification Callbacks -------------------

    public void ScreenInputDidEnterPoint(Vector2 point)
    {
        debugger.Log($"First touched location on screen: {point}");
    }

    public void ScreenInputDidMovePoint(Vector2 currentPoint)
    {
        debugger.Log($"Touch-moved to location on screen: {currentPoint}");
    }

    public void ScreenInputDidReleasePoint(Vector2 endingPoint)
    {
        debugger.Log($"Released at location on Screen: {endingPoint}");
    }

    // --------------- End of Screen Input Notification Callbacks -------------------
}
