using System.Collections;
using System.Collections.Generic;
//#if !UNITY_INCLUDE_TESTS
using TMPro;
//#endif
using UnityEngine;
using UnityEngine.UI;

namespace JFoundation
{
    public class Debugger : MonoBehaviour
    {
        /*
            Setup:
            1) Attach to Debugger.cs to GameObject prefab
            2) Attach a DebuggerSettings to prefab
            3) Place Debugger GameObject in scene

            How to use (in another Object):
            1) Create a public/private reference, and set it
            2) If private reference, call debugger = GameObject.Find(DEBUGGER_OBJECT_NAME).GetComponent<Debugger>() as Debugger;
        */

        // Prefab Dependencies
        [Header("Required Variables")]
        //#if !UNITY_INCLUDE_TESTS
        public Button debugButton;
        public TMP_Text debuggerButtonText;
        //#endif

        [Header("Internal Variables - Required in Resources")]
        public DebuggerSettings debuggerSettings;
        string DEBUG_SETTINGS_WARNING = "Warning: Debugger settings not set! Required in Resources/Debugger/Debugger Settings (Debugger not initialized.)";

        ScreenDebugger screenDebugger;
        string SCREEN_DEBUGGER_NOT_SET_MESSAGE = "Warning: Screen Debugger not set!";
        string SCREEN_DEBUGGER_STARTED = "Screen Debugger started.";
        string SCREEN_DEBUGGER_STOPPED = "Screen Debugger stopped.";

        string CONSOLE_DEBUGGER_STARTED = "Console Debugger started.";
        string CONSOLE_DEBUGGER_STOPPED = "Console Debugger stopped.";

        bool isScreenDebuggerActivated = false;
        bool isConsoleDebuggerActivated = false;

        bool isDebuggerInitialized = false;

        string RESOURCE_PATH = "Debugger/Debugger Settings";

        public static Debugger GetFirstInstance()
        {
            Debugger _debugger = null;
            _debugger = GameObject.FindAnyObjectByType<JFoundation.Debugger>();

            if (_debugger == null)
            {
                // Create a new debugger game object and add the script
                GameObject debuggerObject = new GameObject("Debugger");
                _debugger = debuggerObject.AddComponent<Debugger>();
            }

            return _debugger;
        }

        void Awake()
        {
            #if !UNITY_INCLUDE_TESTS
            DependencyLoader.DependencyCheck<TMP_Text>(dependency: debuggerButtonText, this, gameObject, debugger: this);
            DependencyLoader.DependencyCheck<Button>(dependency: debugButton, this, gameObject, debugger: this);
            #endif
        }

        void Start()
        {
            ActivateDebuggers();
            ShowOrHideDebugButton();
        }

        void ShowOrHideDebugButton()
        {
            #if !UNITY_INCLUDE_TESTS
            if (debuggerSettings.shouldShowDebugButton == true)
            {
                debugButton.gameObject.SetActive(true);
            }
            else
            {
                debugButton.gameObject.SetActive(false);
            }
            #endif
        }

        void ActivateDebuggers()
        {
            if (isDebuggerInitialized == false)
            {
                debuggerSettings = Resources.Load<DebuggerSettings>(RESOURCE_PATH);

                isDebuggerInitialized = true;
                
                if(debuggerSettings)
                {
                    if (debuggerSettings.isConsoleDebuggerEnabled)
                    {
                        ActivateConsoleDebugger();
                    }

                    if (debuggerSettings.isScreenDebuggerEnabled)
                    {
                        ActivateScreenDebugger();
                    }
                }
                else
                {
                    Debug.Log(DEBUG_SETTINGS_WARNING);
                }
            }
            
        }

        // Optional public methods to turn on
        public void ActivateConsoleDebugger()
        {
            isConsoleDebuggerActivated = true;
            this.Log(CONSOLE_DEBUGGER_STARTED);
        }

        // Optional public methods to turn on
        public void ActivateScreenDebugger()
        {
            if (screenDebugger == null)
            {
                screenDebugger = gameObject.AddComponent(typeof(ScreenDebugger)) as ScreenDebugger;
            }
            isScreenDebuggerActivated = true;
            screenDebugger.Enable();
            screenDebugger.SetYOffset(debuggerSettings.yOffset);
            screenDebugger.SetFontSize(debuggerSettings.fontSize);

            this.Log(SCREEN_DEBUGGER_STARTED);
        }

        public void DeactivateConsoleDebugger()
        {
            this.Log(CONSOLE_DEBUGGER_STOPPED);
            isConsoleDebuggerActivated = false;
        }

        public void DeactivateScreenDebugger()
        {
            this.Log(SCREEN_DEBUGGER_STOPPED);
            isScreenDebuggerActivated = false;
            screenDebugger.Disable();
        }

        // For use with testing, turning on/off in-game.
        public void ToggleConsoleDebugger()
        {
            if (isConsoleDebuggerActivated == true)
            {
                this.DeactivateConsoleDebugger();
            }
            else
            {
                this.ActivateConsoleDebugger();
            }
        }

        public void ToggleScreenDebugger()
        {
            if (isScreenDebuggerActivated == true)
            {
                this.DeactivateScreenDebugger();
            }
            else
            {
                this.ActivateScreenDebugger();
            }
        }

        public void PressDebuggerButton()
        {
            ToggleConsoleDebugger();
            ToggleScreenDebugger();

            if (isScreenDebuggerActivated)
            {
                SetDebuggerButtonText("Debug On");
            }
            else
            {
                SetDebuggerButtonText("Debug Off");
            }
        }

        void SetDebuggerButtonText(string buttonName)
        {
            #if !UNITY_INCLUDE_TESTS
            debuggerButtonText.text = buttonName;
            #endif
        }

        // May be deprecated due to dependency loader's dependency checks
        public void WarnMissingDependency<Class, Dependency>(GameObject gameObject, bool optionalToggleOn = true)
        {
            if (optionalToggleOn)
            {
                string loggingString = string.Format("Warning: '{2}'s component {0} has no {1} set.", typeof(Class).ToString(), typeof(Dependency).ToString(), gameObject.name);

                LogWarn(loggingString, optionalToggleOn);
            }
        }

        public void LogError(string loggingString, object sender, GameObject gameObject)
        {
            string logWithSource = string.Format("Error for GameObject {1}'s component {0}: " + loggingString, sender.GetType(), gameObject.name);

            LogError(logWithSource, true);
        }

        public void LogError(string loggingString, bool optionalToggleOn = true)
        {
            ActivateDebuggers();

            if (optionalToggleOn)
            {
                if (isConsoleDebuggerActivated)
                {
                    Debug.LogError(loggingString);
                }

                if (isScreenDebuggerActivated)
                {
                    if (screenDebugger)
                    {
                        screenDebugger.Log(loggingString);
                    }
                    else
                    {
                        Debug.LogWarning(SCREEN_DEBUGGER_NOT_SET_MESSAGE);
                    }
                }
            }
        }

        public void LogWarn(string loggingString, object sender, GameObject gameObject)
        {
            string warningWithSource = string.Format("Warning for GameObject {1}'s component {0}: " + loggingString, sender.GetType(), gameObject.name);

            LogWarn(warningWithSource, true);
        }

        public void LogWarn(string loggingString, bool optionalToggleOn = true)
        {
            ActivateDebuggers();
            
            if (optionalToggleOn)
            {
                if (isConsoleDebuggerActivated)
                {
                    Debug.LogWarning(loggingString);
                }

                if (isScreenDebuggerActivated)
                {
                    if (screenDebugger)
                    {
                        screenDebugger.Log(loggingString);
                    }
                    else
                    {
                        Debug.LogWarning(SCREEN_DEBUGGER_NOT_SET_MESSAGE);
                    }
                }
            }
        }

        public void Log(string loggingString, object sender, GameObject gameObject, bool optionalToggleOn = true)
        {
            if (optionalToggleOn)
            {
                Log(loggingString, sender, gameObject);
            }
        }

        public void Log(string loggingString, object sender, GameObject gameObject)
        {
            string objectName = "[null-object]";
            if (gameObject != null)
            {
                objectName = gameObject.name;
            }

            string loggingWithSource = string.Format("{1}'s component {0}: {2}", sender.GetType(), objectName, loggingString);

            Log(loggingWithSource);
        }

        public void Log(string loggingString, GameObject gameObject, bool optionalToggleOn = true)
        {
            if (optionalToggleOn)
            {
                string finalLoggingString = string.Format("{0}: " + loggingString, gameObject.name);

                Log(finalLoggingString);
            }
        }

        public void Log(string loggingString, bool optionalToggleOn = true)
        {
            if (optionalToggleOn)
            {
                Log(loggingString);
            }
        }

        public void Log(string loggingString)
        {
            ActivateDebuggers();

            // Print Screen Debug Message
            if (isScreenDebuggerActivated)
            {
                if (screenDebugger == null)
                {
                    // If screen debugger somehow gets unhooked, show warning.
                    Debug.Log(SCREEN_DEBUGGER_NOT_SET_MESSAGE);
                }
                else
                {
                    // Normal conditions, set screen debugger, print
                    screenDebugger.Log(loggingString);
                }
            }

            // Print Console Debug Message
            if (isConsoleDebuggerActivated)
            {
                Debug.Log(loggingString);
            }
        }

    }
}

