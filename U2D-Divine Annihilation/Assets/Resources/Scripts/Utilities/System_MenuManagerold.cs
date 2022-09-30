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

public class System_MenuManagerold : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    public bool externalPause; // Used by the Player Health script to pause entities on death


    //=-----------------=
    // Private variables
    //=-----------------=
    public bool entitiesPaused; // Entities reference this to see if they can move


    //=-----------------=
    // Reference variables
    //=-----------------=
    private NUPTopdownController playerCharacter; // Player reference for stopping movement when entities are paused
    private DAG13_UI_TextboxManager textboxManager; // Textbox reference for checking if it's open
    private DAG13_UI_PauseManager pauseManager; // Pause menu reference for checking if it's open


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Awake()
    {
	    textboxManager = FindObjectOfType<DAG13_UI_TextboxManager>();
	    pauseManager = FindObjectOfType<DAG13_UI_PauseManager>();
	    playerCharacter = FindObjectOfType<NUPTopdownController>();
    }

    private void Update()
    {
	    // Set entitiesPaused = IsMenuOpen
	    if (IsMenuOpen()) PauseEntities();
	    else UnPauseEntities();
	    
	    // Continue to look for unassigned components
	    if (!textboxManager) textboxManager = FindObjectOfType<DAG13_UI_TextboxManager>();
	    if (!pauseManager) pauseManager = FindObjectOfType<DAG13_UI_PauseManager>();
	    if (!playerCharacter) playerCharacter = FindObjectOfType<NUPTopdownController>();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private bool IsMenuOpen()
    {
	    // Check if any menu is active (first half checks if the menu exists, second half checks if it's open)
	    return textboxManager && textboxManager.active || pauseManager && pauseManager.active || externalPause;
    }

    private void PauseEntities()
    {
	    // Keep the function from firing more than once
	    if (entitiesPaused) return;
	    entitiesPaused = true;
	    
	    // Pause player movement
	    playerCharacter.SetNewMovement(0,0,0);
    }

    private void UnPauseEntities()
    {
	    // Keep the function from firing more than once
	    if (!entitiesPaused) return;
	    entitiesPaused = false;
	    
	    // UnPause player movement
	    playerCharacter.ResetMovement();
    }


    //=-----------------=
    // External Functions
    //=-----------------=
}
