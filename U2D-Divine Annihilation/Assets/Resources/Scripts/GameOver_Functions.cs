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
using UnityEngine.SceneManagement;

public class GameOver_Functions : MonoBehaviour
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
    private DAG13_System_SceneManager sceneManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
    }

    private void Update()
    {
	
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void TryAgain()
    {
	    
    }
    
    public void GiveUp()
    {
	    // Confirm that the scene manager was found (if not, find it)
	    if (!sceneManager) sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
	    // Load the title scene
	    sceneManager.LoadScene("Title", 0);
    }
}

