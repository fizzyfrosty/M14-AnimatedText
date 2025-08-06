using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JFoundation;
using UnityEngine.UI;

public class SampleUnitTestSceneController : MonoBehaviour
{
    [Header("Required Variables")]
    public Button testButton;
    public PopupMenusContainer popupMenus;
    Debugger debugger;

    void Awake()
    {
        debugger = DependencyLoader.LoadGameObject<Debugger>(prefabName: "Debugger", this, gameObject) as Debugger;
    }

    // Start is called before the first frame update
    void Start()
    {
        popupMenus.DisableAllPopupMenus();

        SetupTestButton();
    }

    void SetupTestButton()
    {
        testButton.onClick.RemoveAllListeners();
        testButton.onClick.AddListener(() => 
        {
            popupMenus.testButtonsMenu.Show();
        });

        popupMenus.testButtonsMenu.SetButtonAtIndex(index: 0, buttonName: "Create New", buttonAction: () => 
        {

        });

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
