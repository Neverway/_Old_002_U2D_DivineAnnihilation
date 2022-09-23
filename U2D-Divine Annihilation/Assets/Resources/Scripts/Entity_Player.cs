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


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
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
		    alive = false;
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    public void OnDeath()
    {
	    if (health.current < 0)
	    {
		    // Do death things
		    print("Player has perished!");
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

