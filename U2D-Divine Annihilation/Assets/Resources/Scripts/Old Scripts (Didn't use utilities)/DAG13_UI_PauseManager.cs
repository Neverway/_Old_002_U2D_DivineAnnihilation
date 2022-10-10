//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Handel the pause menu functionality
// Applied to: The root of the Pause object in an overworld scene
// Notes: 
//
//=============================================================================

using UnityEngine;

public class DAG13_UI_PauseManager : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    public bool active;


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=
    private NUPInput input;
    private Menu_Pausing menuPausing;
    private System_MenuManager menuManager;
    private System_SceneManager sceneManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    Debug.LogWarning("The depreciated script "+GetType().Name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    input = FindObjectOfType<NUPInput>();
	    menuPausing = GetComponent<Menu_Pausing>();
	    menuManager = FindObjectOfType<System_MenuManager>();
	    sceneManager = FindObjectOfType<System_SceneManager>();
    }

    private void Update()
    {
	    menuPausing.active = active;
	    
	    // Open the pause screen
	    if (input.GetKeyDown("Start") && !active && !menuManager.menusOpen)
	    {
		    // Open the pause screen
		    gameObject.transform.GetChild(0).gameObject.SetActive(true);
		    // Reset the menu scrolling position
		    gameObject.transform.GetChild(0).gameObject.GetComponent<DAG13_Menu_Control_Text>().ResetScrollIndex();
		    // Set the menu's state to active so the MenuManager pauses the game
		    active = true;
	    }
	    // Close the pause screen
	    else if (input.GetKeyDown("Start") && active || input.GetKeyDown("Action") && active)
	    {
		    CloseMenu();
	    }
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void CloseMenu()
    {
	    // Close the pause screen
	    gameObject.transform.GetChild(0).gameObject.SetActive(false);
	    // Set the menu's state to inactive so the MenuManager unpaused the game
	    active = false;
    }

    public void QuitToTitle()
    {
	    // Confirm that the scene manager was found (if not, find it)
	    if (!sceneManager) sceneManager = FindObjectOfType<System_SceneManager>();
	    // Exit to the title screen
	    sceneManager.LoadScene("Title", 0);
    }
}
