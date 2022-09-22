//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// [G13]
// Purpose: Allow button inputs to scroll through and interact with a menu
// Applied to: The root of a UI menu
// Notes: 
//
//=============================================================================

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DAG13_Menu_Control_Sprites : MonoBehaviour
{
    //=-----------------=
    // Public variables
    //=-----------------=
    [Header("Colors")]
    [Tooltip("The color of the sprite when it's selected")]
    [SerializeField] private Color selectedColor = new Color(1,1,1,1);
    [Tooltip("The color of the sprite when it's not selected")]
    [SerializeField] private Color unselectedColor = new Color(0.25f,0.25f,0.25f,1);
    
    
    [Header("Options")]
    [Tooltip("If true, when reaching the end of the list, wrap back around to the other side")]
    [SerializeField] private bool wrapAroundScrolling;
    [Tooltip("If true, the left and right keys are used to navigate the menu instead of the up and down keys")]
    [SerializeField] private bool horizontalScrolling;
    [Tooltip("The selectable options that will be scrolled through")]
    [SerializeField] private SpriteOptions[] spriteOptions;
    [Tooltip("Executes when the back key is pressed and the menu is active")]
    [SerializeField] private UnityEvent onBack;
    
    
    [Header("Sound Effects")]
    [Tooltip("The sound that's played when scrolling through the menu")]
    [SerializeField] private AudioSource scroll;
    [Tooltip("The sound that's played when selecting an enabled menu option")]
    [SerializeField] private AudioSource selectSuccess;
    [Tooltip("The sound that's played when selecting a disabled menu option")]
    [SerializeField] private AudioSource selectDenied;


    //=-----------------=
    // Private variables
    //=-----------------=
    private int scrollIndex; // The current position in the menu
    private int indexLimit; // The length of the menu array
    private bool acceptingInput = true; // Used for the keypress delay (Holding the button scrolls down, waits, & repeats)


    //=-----------------=
    // Reference variables
    //=-----------------=
    private NUPInput input;


    //=-----------------=
    // Mono Functions
    //=-----------------=
    private void OnDisable()
    {
	    StopCoroutine(RepeatPressDelay());
	    acceptingInput = true;
    }
    
    private void Start()
    {
	    input = FindObjectOfType<NUPInput>();
	    indexLimit = spriteOptions.Length-1;
    }

    private IEnumerator RepeatPressDelay()
    {
	    yield return new WaitForSeconds(0.2f);
	    acceptingInput = true;
    }

    private void Update()
    {
	    IndexControl();
	    SetColorAndImage();
	    SelectControl();
    }
    
    
    //=-----------------=
    // Internal Functions
    //=-----------------=
    // Control scrolling through the menu and firing onHover events
    private void IndexControl()
    {
	    // Scroll up and down through the menu
	    if (!horizontalScrolling)
		{
			if (input.GetKey("Menu Up") || input.GetAxis("Menu Vertical") < -0.01f)
			{
				if (!acceptingInput) { return; }
				acceptingInput = false;
				if (scrollIndex > 0 && !wrapAroundScrolling) { scrollIndex--; PlayAudio("Scroll"); }
				else if (scrollIndex == 0 && wrapAroundScrolling) { scrollIndex = indexLimit; PlayAudio("Scroll"); }
				spriteOptions[scrollIndex].onHovered.Invoke();
				StartCoroutine(RepeatPressDelay());
			}
			else if (input.GetKey("Menu Down") || input.GetAxis("Menu Vertical") > 0.01f)
			{
				if (!acceptingInput) { return; }
				acceptingInput = false;
				if (scrollIndex < indexLimit && !wrapAroundScrolling) { scrollIndex++; PlayAudio("Scroll"); }
				else if (scrollIndex == indexLimit && wrapAroundScrolling) { scrollIndex = 0; PlayAudio("Scroll"); }
				spriteOptions[scrollIndex].onHovered.Invoke();
				StartCoroutine(RepeatPressDelay());
			}
		}
	    
	    // Scroll left and right through the menu
		else
		{
			if (input.GetKey("Menu Left") || input.GetAxis("Menu Horizontal") < -0.01f)
			{
				if (!acceptingInput) { return; }
				acceptingInput = false;
				if (scrollIndex > 0 && !wrapAroundScrolling) { scrollIndex--; PlayAudio("Scroll"); }
				else if (scrollIndex == 0 && wrapAroundScrolling) { scrollIndex = indexLimit; PlayAudio("Scroll"); }
				spriteOptions[scrollIndex].onHovered.Invoke();
				StartCoroutine(RepeatPressDelay());
			}
			else if (input.GetKey("Menu Right") || input.GetAxis("Menu Horizontal") > 0.01f)
			{
				if (!acceptingInput) { return; }
				acceptingInput = false;
				if (scrollIndex < indexLimit && !wrapAroundScrolling) { scrollIndex++; PlayAudio("Scroll"); }
				else if (scrollIndex == indexLimit && wrapAroundScrolling) { scrollIndex = 0; PlayAudio("Scroll"); }
				spriteOptions[scrollIndex].onHovered.Invoke();
				StartCoroutine(RepeatPressDelay());
			}
		}
    }

    // Set the colors of the sprite objects based on weather they are selected or not
    private void SetColorAndImage()
    {
	    for (int i = 0; i < indexLimit+1; i++)
	    {
		    if (i != scrollIndex)
		    {
			    spriteOptions[i].spriteObject.GetComponent<Image>().color = unselectedColor;
			    spriteOptions[i].spriteObject.GetComponent<Image>().sprite = spriteOptions[i].spriteNormal;
		    }
		    else
		    {
			    spriteOptions[i].spriteObject.gameObject.GetComponent<Image>().color = selectedColor;
			    spriteOptions[i].spriteObject.GetComponent<Image>().sprite = spriteOptions[i].spriteSelected;
		    }
	    }
    }

    // Handel selecting a menu option or hitting the back button
    private void SelectControl()
    {
	    if (input.GetKeyDown("Interact"))
	    {
		    PlayAudio("Select"); 
		    if (spriteOptions[scrollIndex].selectable) spriteOptions[scrollIndex].onSelected.Invoke();
	    }
	    else if (input.GetKeyDown("Action"))
	    {
		    onBack.Invoke();
	    }
    }

    // Play sound effects for different menu actions
    private void PlayAudio(string audioSource)
    {
	    switch (audioSource)
	    {
		    case "Scroll":
		    {
			    if (scroll) scroll.Play();
			    return;
		    }
		    case "Select":
		    {
			    switch (spriteOptions[scrollIndex].selectable)
			    {
				    case true when selectSuccess:
					    selectSuccess.Play();
					    break;
				    case false when selectDenied:
					    selectDenied.Play();
					    break;
			    }
			    return;
		    }
	    }
    }
    
    [Serializable]
    public class SpriteOptions
    {
	    [Tooltip("The sprite to display normally")]
	    public Sprite spriteNormal;
	    [Tooltip("The sprite to switch to when it's index is selected (use the same sprite as above if you just want to use shading to indicate selection)")]
	    public Sprite spriteSelected;
	    [Tooltip("If true, the select success sound will play and onSelected will be executed")]
	    public bool selectable = true;
	    [Tooltip("The target that the sprite and color will be applied to (must have an image component)")]
	    public GameObject spriteObject;
	    [Tooltip("Executes when the current index becomes active")]
	    public UnityEvent onHovered;
	    [Tooltip("Executes if the menu selection key is pressed and the index is selectable")]
	    public UnityEvent onSelected;
    }
    
    
    //=-----------------=
    // External Functions
    //=-----------------=
    public void ResetScrollIndex()
    {
	    scrollIndex = 0;
    }
}
