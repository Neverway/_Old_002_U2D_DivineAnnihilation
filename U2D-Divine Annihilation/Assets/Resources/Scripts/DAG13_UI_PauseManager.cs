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
    private DAG13_System_MenuManager menuManager;
    private DAG13_System_SceneManager sceneManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    input = FindObjectOfType<NUPInput>();
	    menuManager = FindObjectOfType<DAG13_System_MenuManager>();
	    sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
    }

    private void Update()
    {
	    if (input.GetKeyDown("Start") && !active && !menuManager.entitiesPaused)
	    {
		    // Open menu
		    gameObject.transform.GetChild(0).gameObject.SetActive(true);
		    gameObject.transform.GetChild(0).gameObject.GetComponent<DAG13_Menu_Control_Text>().ResetScrollIndex();
		    active = true;
	    }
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
	    gameObject.transform.GetChild(0).gameObject.SetActive(false);
	    active = false;
    }

    public void QuitToTitle()
    {
	    sceneManager.LoadScene("Title", 0);
    }
}
