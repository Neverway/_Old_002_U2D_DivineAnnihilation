//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Fade the screen to black, teleport the player, and fade from black
// Applied to: The root of a warp room trigger
// Notes: 
//
//=============================================================================

using System.Collections;
using UnityEngine;

public class DAG13_Trigger_Warp_Room : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    [Tooltip("The transform position the player will be moved to")]
    [SerializeField] private Transform exitPoint;


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=
    private DAG13_UI_TransitionManager transitionManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    Debug.LogWarning("The depreciated script "+GetType().Name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    transitionManager = FindObjectOfType<DAG13_UI_TransitionManager>();
    }

    private IEnumerator WarpOnObscured(GameObject _player)
    {
	    // Wait until the fade out transition is done (takes 0.75 seconds)
	    yield return new WaitForSeconds(0.75f);
	    // Teleport the player to the exit position
	    _player.transform.position = exitPoint.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    // Check if the player has entered the trigger
	    if (!other.CompareTag("Player")) return;
	    // Play the fade transition as long as the transition manager has been found
	    if (transitionManager != null) transitionManager.FadeTransition(0, 0);
	    // Start the teleportation coroutine
	    StartCoroutine(WarpOnObscured(other.gameObject));
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}
