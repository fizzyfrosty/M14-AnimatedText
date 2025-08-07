using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;


/// <summary>
/// Copy this class to make your custom Player Controller
/// </summary>
public class SamplePlayerController : MonoBehaviour, WorldInputDelegate
{
    [Header("Internal Variables")]
    public WorldInputController worldInputController;
    
    Debugger debugger;

    void Awake()
    {
        debugger = DependencyLoader.LoadGameObject<Debugger>("Debugger", this, gameObject) as Debugger;

        worldInputController = gameObject.AddComponent<WorldInputController>();
        worldInputController.SetDependencies(inputDelegate: this, screenCam: Camera.main);
    }

    // ------------- World Input Delegate Notification Callbacks --------------

    public void WorldInputDidEnterPoint(Vector3 point, RaycastHit raycastHit)
    {
        debugger.Log($"First touched location in world: {point}");

        // Perform additional raycasts to determine what we are touching based on layers
    }

    public void WorldInputDidMovePoint(Vector3 point, RaycastHit raycastHit)
    {
        debugger.Log($"Touch-moved to location in world: {point}");
    }

    public void WorldInputDidPressKey(KeyCode keycode)
    {
        debugger.Log($"Pressed key: {keycode.ToString()}");
    }

    public void WorldInputDidReleasePoint(Vector3 point, RaycastHit raycastHit)
    {
        debugger.Log($"Released at location in world: {point}");
    }

    // ------------- End of World Input Delegate Notification Callbacks --------------
}
