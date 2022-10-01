//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Handel selecting a file slot (create a new file or give file options for the existing file)
// Applied to: The root of the File Select object on the title scene
// Notes: 
//
//=============================================================================

using System.IO;
using UnityEngine;

public class DAG13_Title_FileSelect : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=


    //=-----------------=
    // Private variables
    //=-----------------=
    private string dataPath; // The persistent data path to the save files


    //=-----------------=
    // Reference variables
    //=-----------------=
    private DAG13_System_SaveManager saveManager;
    private System_SceneManager sceneManager;
    [SerializeField] private GameObject fileOptionsScreen;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void OnEnable()
    {
	    Debug.LogWarning("The depreciated script "+GetType().Name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
	    sceneManager = FindObjectOfType<System_SceneManager>();
	    dataPath = Application.persistentDataPath;
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=

    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void SelectFile(int _fileIndex)
    {
	    var saveFile = dataPath + "/file" + _fileIndex + ".dasp";
	    if (!File.Exists(saveFile))
	    {
		    // Store the selected file index so it can be referenced in place of _fileIndex
		    saveManager.currentFile = _fileIndex;
		    // Create the file
		    saveManager.CreateNewFile(_fileIndex);
		    // Load default scene
		    sceneManager.LoadScene(saveManager.activeSaveFile.saveScene, 0f);
	    }
	    else
	    {
		    // Store the selected file index so it can be referenced in place of _fileIndex
		    saveManager.currentFile = _fileIndex;
		    // Show the file options screen
		    fileOptionsScreen.SetActive(true);
		    // Hide the file select screen
		    gameObject.SetActive(false);
	    }
    }
}
