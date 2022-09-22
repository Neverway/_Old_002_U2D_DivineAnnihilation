//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose: 
// Applied to: 
// Editor script: 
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
	    if (player)
	    {
		    healthBar.fillAmount = player.health.current / player.health.maximum;
	    }
	    else
	    {
		    healthBar.enabled = false;
	    }
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}

