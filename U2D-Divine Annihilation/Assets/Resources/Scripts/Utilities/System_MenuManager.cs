//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose:
//			Run a Unity event for pausing entities if any "target menus" are open
// Applied to:
//			The persistent system manager
// Notes: 
//			Target menus are defined by adding the Menu_Pausing script, &
//			the menu's respective scripts should reference Menu_Pausing to
//			set it's "active" state to reflect if the menu is open
//
//=============================================================================

using UnityEngine;

public class System_MenuManager : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=


    //=-----------------=
    // Private variables
    //=-----------------=
    public bool menusOpen;


    //=-----------------=
    // Reference variables
    //=-----------------=
    private Menu_Pausing[] menus;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
        // Clear the array of menus
        menus = null;
        // Add all menu objects
        menus = FindObjectsOfType<Menu_Pausing>();
    }

    private void Update()
    {
        menusOpen = PausingMenusOpen();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private bool PausingMenusOpen()
    {
        // Define a return value "result" that defaults to false
        var result = false;
        // If any menu is active, set result to true (else result will remain false)
        foreach (var menu in menus) if (menu.active) result = true;
        return result;
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}
