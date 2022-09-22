//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
//
// Purpose: 
// Applied to: 
// Editor script: 
// Notes: 
//
//=============================================================================

using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NUP_DevConsole : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    [SerializeField] private InputField inputField;
    [SerializeField] private GameObject consoleMessage;
    [SerializeField] private Transform consoleMessageTransform;
    [SerializeField] private LayerMask collidersLayer;
    [SerializeField] private LayerMask triggersLayer;


    //=-----------------=
    // Private variables
    //=-----------------=
    private bool showCollidersEnabled;
    private bool showTriggersEnabled;
    private bool consoleOpen;


    //=-----------------=
    // Reference variables
    //=-----------------=
    private DAG13_System_SceneManager sceneManager;
    
    // GAME SPECIFIC REFERENCES
    //=----------------------=
    private DAG13_Entity_Health playerHealth;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void Start()
    {
	    sceneManager = FindObjectOfType<DAG13_System_SceneManager>();

	    // GAME SPECIFIC REFERENCES
	    //=----------------------=
	    playerHealth = FindObjectOfType<DAG13_Entity_Health>();
    }

    private void Update()
    {
	    if (Input.GetKeyDown(KeyCode.Return) && consoleOpen) SendCommandInput();
	    
	    if (!Input.GetKeyDown(KeyCode.BackQuote)) return;
	    var console = transform.GetChild(0).gameObject;
	    console.SetActive(!console.activeInHierarchy);
	    consoleOpen = console.activeInHierarchy;
	    if (console.activeInHierarchy)
	    {
		    inputField.ActivateInputField();
	    }
	    else
	    {
		    inputField.text = "";
	    }
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    private void ConsolePrint(string _output)
    {
	    var message = Instantiate(consoleMessage, consoleMessageTransform);
	    message.transform.GetChild(0).GetComponent<Text>().color = Color.white;
	    message.transform.GetChild(0).GetComponent<Text>().text = "> "+_output;
    }
    private void ConsolePrint(string _output, Color _color)
    {
	    var message = Instantiate(consoleMessage, consoleMessageTransform);
	    message.transform.GetChild(0).GetComponent<Text>().color = _color;
	    message.transform.GetChild(0).GetComponent<Text>().text = "> "+_output;
    }
    
    private void ExecuteCommandEvent(string _commandInput)
    {
	    var firstWord = _commandInput.Split(' ')[0];
	    var firstParameter = "";
	    try { firstParameter = _commandInput.Split(' ')[1]; }
	    catch (IndexOutOfRangeException) { }
	    switch (firstWord.ToLower())
	    {
		    case "help":
		    {
			    help();
			    return;
		    }
		    case "clear":
		    {
			    clear();
			    return;
		    }
		    case "noclip":
		    {
			    noclip();
			    return;
		    }
		    case "showcolliders":
		    {
			    showColliders();
			    return;
		    }
		    case "showtriggers":
		    {
			    showTriggers();
			    return;
		    }
		    case "scenes":
		    {
			    scenes();
			    return;
		    }
		    case "loadscene":
		    {
			    loadScene(firstParameter);
			    return;
		    }
		    case "gamecommands":
		    {
			    gameCommands();
			    return;
		    }
		    
		    // GAME SPECIFIC COMMANDS
		    //=----------------------=
		    case "addhealth":
		    {
			    AddHealth(firstParameter);
			    return;
		    }
		    
		    default:
		    {
			    ConsolePrint("ERR: Unknown command '" + firstWord + "' try using 'help' to list valid commands", new Color(1, 0, 0, 1));
			    return;
		    }
	    }
    }
    
    private void help()
    {
	    ConsolePrint("");
	    ConsolePrint("Console Commands");
	    ConsolePrint("----------------");
	    ConsolePrint("noclip - toggle player collision");
	    ConsolePrint("showColliders - toggle visibility of collision layer");
	    ConsolePrint("showTriggers - toggle visibility of trigger layer");
	    ConsolePrint("scenes - list loadable scenes by name");
	    ConsolePrint("loadScene <scene> - load a scene by name");
	    ConsolePrint("clear - clear the developer console");
	    ConsolePrint("gameCommands - show commands specific to this game project");
	    ConsolePrint("");
    }
    
    private void clear()
    {
	    for (int i = 0; i < consoleMessageTransform.childCount; i++)
	    {
		    Destroy(consoleMessageTransform.GetChild(i).gameObject);
	    }
    }
    
    private void noclip()
    {
	    if (!GameObject.FindWithTag("Player"))
	    {
		    ConsolePrint("WAR: Could not find GameObject tagged 'Player'", new Color(1, 0.5f, 0, 1)); 
		    return;
	    }

	    // Find Collider2D on GameObject tagged with "Player"
	    if (GameObject.FindWithTag("Player").GetComponent<Collider2D>())
	    {
		    var playerCollider = GameObject.FindWithTag("Player").GetComponent<Collider2D>();
		    if (playerCollider.enabled) { playerCollider.enabled = false; ConsolePrint("Noclip ON"); }
		    else { playerCollider.enabled = true; ConsolePrint("Noclip OFF"); }
	    }
	    // Find Collider on GameObject tagged with "Player"
	    else if (GameObject.FindWithTag("Player").GetComponent<Collider>())
	    {
		    var playerCollider = GameObject.FindWithTag("Player").GetComponent<Collider>();
		    if (playerCollider.enabled) { playerCollider.enabled = false; ConsolePrint("Noclip ON"); }
		    else { playerCollider.enabled = true; ConsolePrint("Noclip OFF"); }
	    }
	    else
	    {
		    ConsolePrint("WAR: Could not find GameObject tagged 'Player' that contains a collider in parent", new Color(1, 0.5f, 0, 1));
		    ConsolePrint("(You can ignore this warning if there is a collider on a child of the 'Player' object)", new Color(1, 0.5f, 0, 1));
	    }
	    
	    // Find any child colliders
	    for (int i = 0; i < GameObject.FindWithTag("Player").transform.childCount; i++)
	    {
		    // Find Collider2D on GameObject tagged with "Player"
		    if (GameObject.FindWithTag("Player").transform.GetChild(i).GetComponent<Collider2D>())
		    {
			    var playerCollider = GameObject.FindWithTag("Player").transform.GetChild(i).GetComponent<Collider2D>();
			    if (playerCollider.enabled) { playerCollider.enabled = false; }
			    else { playerCollider.enabled = true; }
		    }
		    // Find Collider on GameObject tagged with "Player"
		    else if (GameObject.FindWithTag("Player").transform.GetChild(i).GetComponent<Collider>())
		    {
			    var playerCollider = GameObject.FindWithTag("Player").transform.GetChild(i).GetComponent<Collider>();
			    if (playerCollider.enabled) { playerCollider.enabled = false; }
			    else { playerCollider.enabled = true; }
		    }
	    }
    }
    
    private void showColliders()
    {
	    showCollidersEnabled = !showCollidersEnabled;
	    if (showCollidersEnabled)
	    {
		    Camera.main.cullingMask += collidersLayer; 
		    ConsolePrint("Toggled colliders ON");
	    }
	    else if (!showCollidersEnabled)
	    {
		    Camera.main.cullingMask -= collidersLayer; 
		    ConsolePrint("Toggled colliders OFF");
	    }
    }
    
    private void showTriggers()
    {
	    showTriggersEnabled = !showTriggersEnabled;
	    if (showTriggersEnabled)
	    {
		    Camera.main.cullingMask += triggersLayer; 
		    ConsolePrint("Toggled triggers ON");
	    }
	    else if (!showTriggersEnabled)
	    {
		    Camera.main.cullingMask -= triggersLayer; 
		    ConsolePrint("Toggled triggers OFF");
	    }
    }
    
    private void scenes()
    {
	    ConsolePrint("");
	    string[] scenes = new string[SceneManager.sceneCountInBuildSettings];
	    for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
	    {  
		    ConsolePrint(scenes[i] = SceneUtility.GetScenePathByBuildIndex(i));
	    }
	    ConsolePrint("");
    }
    
    private void loadScene(string _sceneName)
    {
	    sceneManager = FindObjectOfType<DAG13_System_SceneManager>();
	    if (!sceneManager) { ConsolePrint("ERR: Scene manager could not be located", new Color(1, 0, 0, 1)); return; }
	    sceneManager.LoadScene(_sceneName, 0f);
    }
    
    // GAME SPECIFIC COMMANDS
    //=----------------------=
    private void gameCommands()
    {
	    ConsolePrint("");
	    ConsolePrint("Game Commands");
	    ConsolePrint("----------------");
	    ConsolePrint("AddHealth <float> - Add health to the player character (value can also be negative)");
	    ConsolePrint("");
    }
    
    private void AddHealth(string _health)
    {
	    if (!playerHealth) { ConsolePrint("WAR: Player Health could not be located! Is the player character present in this scene?", new Color(1, 0.5f, 0, 1));  return; }
	    var value = float.TryParse(_health, out var n);
	    if (!value) { ConsolePrint("ERR: "+_health+" is not a float", new Color(1, 0, 0, 1)); return; }
	    if (_health == "") { ConsolePrint("ERR: The parameter for <float> cannot be left blank", new Color(1, 0, 0, 1)); return; }
	    playerHealth.AddHealth(float.Parse(_health));
	    ConsolePrint("Current health: " + playerHealth.GetCurrentHealth());
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    private void SendCommandInput()
    {
	    ExecuteCommandEvent(inputField.text);
	    inputField.text = "";
    }
}
