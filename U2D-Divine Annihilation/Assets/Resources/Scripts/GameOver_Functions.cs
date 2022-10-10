//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Purpose:
//			Give functionality to the "Try Again" & "Give Up" options on the
//			game over scene
// Applied to: 
//			The root of the game over UI element
// Notes: 
//
//=============================================================================

using UnityEngine;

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
    private System_SceneManager sceneManager;
    private DAG13_System_SaveManager saveManager;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    sceneManager = FindObjectOfType<System_SceneManager>();
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
    }
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void TryAgain()
    {
	    // Reload the last save for the current file
	    saveManager.LoadFile(saveManager.currentFile);
	    // Load the file's saved scene
	    sceneManager.LoadScene(saveManager.activeSaveFile.saveScene, 0f);
    }
    
    public void GiveUp()
    {
	    // Confirm that the scene manager was found (if not, find it)
	    if (!sceneManager) sceneManager = FindObjectOfType<System_SceneManager>();
	    // Load the title scene
	    sceneManager.LoadScene("Title", 0);
    }
}

