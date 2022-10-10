//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Handel the continue option on the file select screen
// Applied to: The root of the File Options object on the title scene
// Notes: 
//
//=============================================================================

using TMPro;
using UnityEngine;

public class DAG13_Title_FileOptions : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=
    private DAG13_System_SaveManager saveManager;
    private System_SceneManager sceneManager;
    [SerializeField] private TMP_Text selectedFileTitle; // The component to show the currently selected file


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    Debug.LogWarning("The depreciated script "+name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
	    sceneManager = FindObjectOfType<System_SceneManager>();
    }

    private void Update()
    {
	    // Update the text component to show which file is selected
	    selectedFileTitle.text = "_File " + saveManager.currentFile + "_";
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void ContinueGame()
    {
	    // Load the currently selected file
	    saveManager.LoadFile(saveManager.currentFile);
	    
	    // Load the file's saved scene
	    sceneManager.LoadScene(saveManager.activeSaveFile.saveScene, 0f);
    }
}
