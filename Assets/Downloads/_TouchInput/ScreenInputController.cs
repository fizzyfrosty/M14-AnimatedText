using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace JFoundation
{
    /*

    */

    public interface KeyboardInputDelegate
    {
        void KeyboardInputDidPressKey(KeyCode keycode);
    }

    public interface ScreenInputDelegate
    {
        void ScreenInputDidEnterPoint(Vector2 point);
        void ScreenInputDidMovePoint(Vector2 currentPoint);
        void ScreenInputDidReleasePoint(Vector2 endingPoint);
    }

    public interface ScreenSpecialInputDelegate
    {
        // multitouch fingerIds are always 1 or higher (2nd touch or more)
        void ScreenInputMultiTouchDidEnterPoint(Vector2 point, int fingerId);
        void ScreenInputMultiTouchDidMovePoint(Vector2 currentPoint, int fingerId);
        void ScreenInputMultiTouchDidReleasePoint(Vector2 endingPoint, int fingerId);
        void ScreenInputDidLeftShiftMouseDown(Vector2 point);
    }

    // Not yet implemented
    public enum ScreenInputDirection{
        UP,
        DOWN,
        LEFT,
        RIGHT
    }

    public class ScreenInputController : MonoBehaviour, TouchControllerDelegate, SwipeControllerDelegate, PcInputDelegate
    {
        // Prefab dependencies
        public InputSettings inputSettings;
        string TOUCH_INPUT_SETTINGS_PATH = "TouchInput/iOS - Input Settings";
        string PC_INPUT_SETTINGS_FILEPATH = "TouchInput/PC - Input Settings";

        // Dependencies
        Debugger debugger;

        // Vars
        public TouchController touchController{get; private set;}
        public SwipeController swipeController{get; private set;}
        public PcInputController pcInputController{get; private set;}

        string TOUCH_INPUT_ENABLED = "Touch Input is enabled.";
        string PC_INPUT_ENABLED = "PC Input is enabled.";

        public ScreenInputDelegate inputDelegate;
        public ScreenSpecialInputDelegate specialInputDelegate;
        public KeyboardInputDelegate keyboardInputDelegate;

        bool isBlockedByUiElements = true;

        int tweenId;//

        void Awake()
        {
            debugger = DependencyLoader.LoadGameObject<Debugger>("Debugger", this, gameObject) as Debugger;
        }

        void Start()
        {
            SetInputSettingsAutomatically();

            DependencyLoader.DependencyCheck<InputSettings>(inputSettings, this, gameObject, debugger);

            if (inputSettings != null)
            {
                InitializeVarsAfterDependencies();

                if (inputSettings.isTouchInputEnabled)
                {
                    debugger.Log(TOUCH_INPUT_ENABLED);
                }
                if (inputSettings.isPcInputEnabled)
                {
                    debugger.Log(PC_INPUT_ENABLED);
                }
            }
        }

        public void SetDependencies(ScreenInputDelegate inputDelegate)
        {

            this.inputDelegate = inputDelegate;
        }

        public void DisableInput()
        {
            SetInputsAsEnabled(false);
        }
        

        void SetInputsAsEnabled(bool isEnabled)
        {
            if (touchController)
            {
                touchController.enabled = isEnabled;
            }

            if (pcInputController)
            {
                pcInputController.enabled = isEnabled;
            }
        }

        public void EnableInput()
        {
            SetInputsAsEnabled(true);
        }

        public void RemoveFromGameObject()
        {
            LeanTween.cancel(gameObject);
            
            if (touchController)
            {
                Destroy(touchController);
            }

            if (pcInputController)
            {
                Destroy(pcInputController);
            }

            Destroy(this);
        }

        // Can be called during Awake()
        public void SetIsBlockedByUiElements(bool isBlocked)
        {
            // We need to set this and activate for PC/Touch controller because they may not be initialized at startup if this is called on Awake()
            isBlockedByUiElements = isBlocked;

            if (touchController)
            {
                touchController.isBlockedByUiElements = isBlocked;
            }

            if (pcInputController)
            {
                pcInputController.isBlockedByUiElements = isBlocked;
            }
        }

        public void SimulateScreenInputOnTouchEnter(Vector2 touchPoint)
        {
            NotifyDelegateDidEnterPoint(touchPoint);
        }

        public void SimulateScreenInputOnTouchMoved(Vector2 touchPoint)
        {
            NotifyDelegateDidMovePoint(touchPoint);
        }

        public void SimulateScreenInputOnTouchReleased(Vector2 touchPoint)
        {
            NotifyDelegateDidReleasePoint(touchPoint);
        }

        public bool IsTablet()
        {
            bool isTablet = false;
#if UNITY_IOS
            bool deviceIsIpad = UnityEngine.iOS.Device.generation.ToString().Contains("iPad");

            if (deviceIsIpad) 
            {
                isTablet = true;
            }
#endif
        
            if(Application.platform==RuntimePlatform.Android || Application.platform == RuntimePlatform.OSXEditor)
            {
                float screenWidth = Screen.width / Screen.dpi;
                float screenHeight = Screen.height / Screen.dpi;
                float size = Mathf.Sqrt(Mathf.Pow(screenWidth, 2) + Mathf.Pow(screenHeight, 2));
                if(size >= 6.5f)
                {
                    isTablet = true;
                }
            }
       
            return isTablet;
        }

        // Has to happen after dependencies are set
        void InitializeVarsAfterDependencies()
        {
            if (inputSettings.isTouchInputEnabled)
            {
                this.swipeController = new SwipeController(inputSettings.swipeMinThreshold, inputSettings.subsequentSwipeMinThreshold);
                swipeController.SetDependencies(debugger, this, inputSettings);

                this.touchController = gameObject.AddComponent(typeof(TouchController)) as TouchController;
                touchController.SetDependencies(debugger, this);
                touchController.isBlockedByUiElements = isBlockedByUiElements;
            }

            if (inputSettings.isPcInputEnabled)
            {
                this.pcInputController = gameObject.AddComponent(typeof(PcInputController)) as PcInputController;
                pcInputController.SetDependencies(debugger, this);
                pcInputController.isBlockedByUiElements = isBlockedByUiElements;
            }
        }

        void SetInputSettingsAutomatically()
        {
            #if UNITY_IOS || UNITY_ANDROID
            // Load mobile touch input settings
            inputSettings = Resources.Load(TOUCH_INPUT_SETTINGS_PATH) as InputSettings;
            #else
            // Load PC input settings
            inputSettings = Resources.Load(PC_INPUT_SETTINGS_FILEPATH) as InputSettings;
            #endif

            if (Application.isEditor)
            {
                inputSettings = Resources.Load(PC_INPUT_SETTINGS_FILEPATH) as InputSettings;
            }
        }

        // **WARNING MESSAGE** This input script must be contained in its separate GameObject container, so that Leantween can cancel via gameObject, otherwise if we use tweenIds lagginess can make tweenid desync'd from the scheduled repeats, making it uncancellable 
        void NotifyDelegateDidEnterPoint(Vector2 point)
        {
            if (inputDelegate != null)
            {
                LeanTween.cancel(gameObject);
                inputDelegate.ScreenInputDidEnterPoint(point);

                // The way that touchscreens behave, if finger touches screen and does not move,
                // it reads no input. So we need to simulate a repeated input feed on Move()
                // after an initial touch, where a Release() will cancel the touch.
                NotifyDelegateDidMovePoint(point);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidMovePoint(Vector2 currentPoint)
        {
            if (inputDelegate != null)
            {
                LeanTween.cancel(gameObject);
                LeanTween.value(gameObject, from: 0, to: 1.0f, time: 1.0f).setOnUpdate( (float updateValue) => {
                    inputDelegate.ScreenInputDidMovePoint(currentPoint);
                }).setRepeat(-1);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidReleasePoint(Vector2 point)
        {
            if (inputDelegate != null)
            {
                LeanTween.cancel(gameObject);
                inputDelegate.ScreenInputDidReleasePoint(point);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidEnterMultiTouchPoint(Vector2 point, int fingerId)
        {
            if (specialInputDelegate != null)
            {
                specialInputDelegate.ScreenInputMultiTouchDidEnterPoint(point, fingerId);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenSpecialInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidMoveMultiTouchPoint(Vector2 point, int fingerId)
        {
            if (specialInputDelegate != null)
            {
                specialInputDelegate.ScreenInputMultiTouchDidMovePoint(point, fingerId);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenSpecialInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidReleaseMultiTouchPoint(Vector2 point, int fingerId)
        {
            if (specialInputDelegate != null)
            {
                specialInputDelegate.ScreenInputMultiTouchDidReleasePoint(point, fingerId);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenSpecialInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidLeftShiftMouseDown(Vector2 point)
        {
            if (specialInputDelegate != null)
            {
                specialInputDelegate.ScreenInputDidLeftShiftMouseDown(point);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, ScreenSpecialInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        void NotifyDelegateDidPressKey(KeyCode keycode)
        {
            if (keyboardInputDelegate != null)
            {
                keyboardInputDelegate.KeyboardInputDidPressKey(keycode);
            }
            else
            {
                debugger.WarnMissingDependency<ScreenInputController, KeyboardInputDelegate>(gameObject, inputSettings.showDebug);
            }
        }

        //------------------- Touch controller delegate----------------------------

        void TouchControllerDelegate.TouchDidEnterPoint(Vector2 point, int fingerId)
        {
            swipeController.AddPoint(point);

            if (fingerId == 0)
            {
                NotifyDelegateDidEnterPoint(point);
            }
            else
            {
                NotifyDelegateDidEnterMultiTouchPoint(point, fingerId);
            }

        }

        void TouchControllerDelegate.TouchDidMovePoint(Vector2 currentPoint, int fingerId)
        {
            swipeController.AddPoint(currentPoint);

            if (fingerId == 0)
            {
                NotifyDelegateDidMovePoint(currentPoint);
            }
            else
            {
                NotifyDelegateDidMoveMultiTouchPoint(currentPoint, fingerId);
            }

        }

        void TouchControllerDelegate.TouchDidReleasePoint(Vector2 endingPoint, int fingerId)
        {
            swipeController.ReleasePoints();

            if (fingerId == 0)
            {
                NotifyDelegateDidReleasePoint(endingPoint);
            }
            else
            {
                NotifyDelegateDidReleaseMultiTouchPoint(endingPoint, fingerId);
            }

        }

        // -------------------- Swipe Controller Delegate ----------------
        void SwipeControllerDelegate.DidSwipeWithDirectionVector(Vector2 startingPosition, Vector2 endingPosition, Vector2 dir)
        {
            // need something different here
        }
        // ------------------- PC Input Controller Delegate ------------------
        void PcInputDelegate.DidMouseDown(Vector2 pos)
        {
            NotifyDelegateDidEnterPoint(pos);
        }

        void PcInputDelegate.DidMoveWhileMouseDown(Vector2 pos)
        {
            NotifyDelegateDidMovePoint(pos);
        }

        void PcInputDelegate.DidMouseUp(Vector2 pos)
        {
            NotifyDelegateDidReleasePoint(pos);
        }

        void PcInputDelegate.DidLeftShiftMouseDown(Vector2 pos)
        {
            NotifyDelegateDidLeftShiftMouseDown(pos);
        }

        public void DidPressKey(KeyCode keycode)
        {
            NotifyDelegateDidPressKey(keycode);
        }
    }
}
