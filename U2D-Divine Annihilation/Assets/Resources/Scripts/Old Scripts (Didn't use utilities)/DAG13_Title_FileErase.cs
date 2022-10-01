//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Handel the confirm deletion option on the file select screen
// Applied to: The root of the File Erase object on the title scene
// Notes: 
//
//=============================================================================

using TMPro;
using UnityEngine;

public class DAG13_Title_FileErase : MonoBehaviour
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
    [SerializeField] private TMP_Text selectedFileTitle; // The component to show the currently selected file
    
    
    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    Debug.LogWarning("The depreciated script "+name+" on "+gameObject.name+" is currently in use. Please replace with the newer system");
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
    }

    private void Update()
    {
	    // Update the text component to show which file is asking to be deleted
	    selectedFileTitle.text = "_File " + saveManager.currentFile + "_";
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=


    //=-----------------=
    // External Functions
    //=-----------------=
    public void EraseCurrentFile()
    {
	    // Confirm deletion of the currently selected file
	    saveManager.DeleteFile(saveManager.currentFile);
    }
}
