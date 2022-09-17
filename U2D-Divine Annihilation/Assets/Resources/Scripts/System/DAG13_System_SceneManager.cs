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

public class DAG13_System_SceneManager : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    [SerializeField] private string sceneID;


    //=-----------------=
    // Private variables
    //=-----------------=


    //=-----------------=
    // Reference variables
    //=-----------------=


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private static IEnumerator Load(string _sceneName, float _delayBeforeLoad)
    {
        if (_sceneName.ToLower() == "loading")
        {
            Debug.LogWarning("Attempted to load the loading screen... What the heck?!");
            SceneManager.LoadScene(0);
        }
        else if (SceneUtility.GetBuildIndexByScenePath(_sceneName) >= -1)
        {
            Debug.LogWarning("Couldn't find scene'" + _sceneName + "'");
            SceneManager.LoadScene(0);
        }
        else
        {
            PlayerPrefs.SetString("LoadingSceneID", _sceneName);
            yield return new WaitForSeconds(_delayBeforeLoad);
            SceneManager.LoadScene("Loading"); // Switch to loading screen  
        }
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void LoadScene(string _sceneName, float _delayBeforeLoad)
    {
        StartCoroutine(Load(_sceneName, _delayBeforeLoad));
    }
}
