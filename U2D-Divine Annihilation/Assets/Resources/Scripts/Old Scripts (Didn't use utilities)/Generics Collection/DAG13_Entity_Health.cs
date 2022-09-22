//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: contains a user defined maximum value, a public function for
// adding/subtracting the current value, a public function for returning the
// current value, and a public unity event for when the current value is equal
// to zero (the OnDeath() event)
//
//=============================================================================

using UnityEngine;
using UnityEngine.Events;

public class DAG13_Entity_Health : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    [SerializeField] private float maximumHealth;
    [SerializeField] private bool allowNegativeHealth;
    [SerializeField] private UnityEvent OnDeath;


    //=-----------------=
    // Private Variables
    //=-----------------=
    private float currentHealth;
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void AddHealth(float _amount)
    {
	    // Keep current health from going over the maximum
	    if (currentHealth + _amount > maximumHealth)
	    {
		    currentHealth = maximumHealth;
	    }
	    // Keep current health from going below zero (if allowing negative health is disabled)
	    else if (currentHealth + _amount < 0 && !allowNegativeHealth)
	    {
		    currentHealth = 0;
		    OnDeath.Invoke();
	    }
	    // No special cases were found, just apply the amount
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

