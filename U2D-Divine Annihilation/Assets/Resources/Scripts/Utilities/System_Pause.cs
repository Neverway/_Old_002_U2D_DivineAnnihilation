//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose:
//			If System_MenuManager's menusOpen is true, freeze all targeted entities
// Applied to: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class System_Pause : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    private bool entitiesPaused; // Used to keep the pause entities function from continuously firing
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private System_MenuManager menuManager;
    private NUPTopdownController playerCharacter;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
        menuManager = FindObjectOfType<System_MenuManager>();
        if (!playerCharacter) playerCharacter = FindObjectOfType<NUPTopdownController>();
    }

    private void Update()
    {
        // Set entitiesPaused = IsMenuOpen
        if (menuManager.menusOpen) PauseEntities();
        else UnpauseEntities();
	    
        // Continue to look for unassigned components
        if (!playerCharacter) playerCharacter = FindObjectOfType<NUPTopdownController>();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=

    private void PauseEntities()
    {
        // Keep the function from firing more than once
        if (entitiesPaused) return;
        entitiesPaused = true;
	    
        // Pause player movement
        playerCharacter.SetNewMovement(0,0,0);
    }

    private void UnpauseEntities()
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

