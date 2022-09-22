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
    public bool debugActivate;


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
		// This will be overwritten by the save manager, but this is a fail safe
		health.current = health.maximum;
    }

    private void Update()
    {
	    if (debugActivate)
	    {
		    print("Current: " + health.current);
		    health.AddValue(5);
		    print("Add five: " + health.current);
		    health.AddValue(-5);
		    print("Add negative five: " + health.current);
		    health.SubtractValue(5);
		    print("Subtract five: " + health.current);
		    health.SubtractValue(-5);
		    print("Subtract negative five: " + health.current);
		    debugActivate = false;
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
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

