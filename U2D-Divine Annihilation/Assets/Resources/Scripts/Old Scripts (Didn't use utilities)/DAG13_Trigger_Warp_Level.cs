//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Fade to black and load the player to a specified scene and position
// Applied to: The root of a level warp trigger
// Notes: 
//
//=============================================================================

using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DAG13_Trigger_Warp_Level : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    [Tooltip("The X & Y position the player will be at in the next level")]
    [SerializeField] private Vector2 exitPosition;
    [Tooltip("The string ID of the scene that will be loaded")]
    [SerializeField] private string sceneID;


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=
    private DAG13_UI_TransitionManager transitionManager;
    private System_SceneManager sceneManager;
    private DAG13_System_SaveManager saveManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    Debug.LogWarning("The depreciated script "+GetType().Name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    transitionManager = FindObjectOfType<DAG13_UI_TransitionManager>();
	    sceneManager = FindObjectOfType<System_SceneManager>();
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
	    if (!other.CompareTag("Player")) return;
	    
	    // Find this bastard again in case it failed to find it the first time
	    if (!sceneManager) sceneManager = FindObjectOfType<System_SceneManager>();

	    // Save the exit position
	    PlayerPrefs.SetFloat("savePositionX", exitPosition.x);
	    PlayerPrefs.SetFloat("savePositionY", exitPosition.y);
	    PlayerPrefs.SetInt("LoadingNewRoom", 1);
	    
	    // Transition Fadeout
	    if (transitionManager != null)
		    transitionManager.Fadeout(0);
	    
	    // Load scene
	    sceneManager.LoadScene(sceneID, 1);
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
}
