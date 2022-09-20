//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
//
// Purpose: Handel the confirm or cancel options when deleting a file on the title screen
// Applied to: 
// Editor script: 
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
    [SerializeField] private TMP_Text selectedFileTitle;
    
    
    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    saveManager = FindObjectOfType<DAG13_System_SaveManager>();
    }

    private void Update()
    {
	    // Update the text to show which file it's asking to delete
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
	    // Confirm deletion of the file
	    saveManager.DeleteFile(saveManager.currentFile);
    }
}
