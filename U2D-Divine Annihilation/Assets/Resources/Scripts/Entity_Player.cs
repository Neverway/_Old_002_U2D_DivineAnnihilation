//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_Player : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public Numeric_Range health;
    public bool debugAddValue;
    public bool debugSubtractValue;
    public float debugValue;


    //=-----------------=
    // Private Variables
    //=-----------------=
    public bool alive = true;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private DAG13_System_SceneManager sceneManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
		// This will be overwritten by the save manager, this is a fail safe for setting the player's starting health
		health.current = health.maximum;
    }

    private void Update()
    {
	    if (debugAddValue) { health += debugValue; debugAddValue = false; }
	    if (debugSubtractValue) { health -= debugValue; debugSubtractValue = false; }

	    if (health.current <= 0 && alive)
	    {
		    print("Player has perished!");
		    OnDeath();
		    alive = false;
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void OnDeath()
    {
	    // Make sure player health is still zero
	    if (!(health.current <= 0)) return;
	    // Do death things //
	    print("Player has perished!");
	    // Confirm that the scene manager was found (if not, find it)
	    if (!sceneManager) sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
	    // Load the game over scene
	    sceneManager.LoadScene("GameOver", 0);
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

