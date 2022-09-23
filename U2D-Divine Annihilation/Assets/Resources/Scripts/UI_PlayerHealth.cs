//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose: Display the player's health bar if the player is present in the scene
// Applied to: The root of the UI health bar
// Notes: 
//
//=============================================================================

using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerHealth : MonoBehaviour
{
    //=-----------------=
    // Public Variables
    //=-----------------=


    //=-----------------=
    // Private Variables
    //=-----------------=
    
    
    //=-----------------=
    // Reference Variables
    //=-----------------=
    private Entity_Player player; // Reference to find the player's health
    private Image healthBar; // Reference to own bar image component (so getting the image component isn't in Update)


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    player = FindObjectOfType<Entity_Player>();
	    healthBar = gameObject.GetComponent<Image>();
    }

    private void Update()
    { 
	    // Assign the player's current health to the health bar
	    if (player) healthBar.fillAmount = player.health.current / player.health.maximum;
	    // Hide the health bar since the player wasn't found
	    else healthBar.enabled = false;
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

