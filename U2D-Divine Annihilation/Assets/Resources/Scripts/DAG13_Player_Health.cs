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
using Unity.Collections;
using UnityEngine;

public class DAG13_Player_Health : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float maxHealth;

    //=-----------------=
    // Private Variables
    //=-----------------=
    [ReadOnly] [SerializeField] private float currentHealth;

    //=-----------------=
    // Reference Variables
    //=-----------------=

    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	
    }

    private void Update()
    {
		
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void KillPlayer()
    {
	    if (currentHealth == 0)
	    {
		    // Pause game
		    // Create player actor on top layer (so they appear above the fade)
		    // Fade death screen
		    // Change to gameover screen
	    }
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void AddHealth(float _amount)
    {
	    if (currentHealth + _amount > maxHealth)
	    {
		    currentHealth = maxHealth;
	    }
	    else if (currentHealth + _amount < 0)
	    {
		    currentHealth = 0;
		    KillPlayer();
	    }
	    else
	    {
		    currentHealth += _amount;
	    }
    }
    public float GetCurrentHealth()
    {
	    return currentHealth;
    }
}

