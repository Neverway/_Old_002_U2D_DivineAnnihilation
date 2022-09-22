//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
// 
// Requirements: 
//          Value MUST be numeric
//          Value MUST have a maximum value
//          Value MUST have a minimum value
//          Value MAY increase
//          Value MAY decrease
//          Value MAY be negative
//          Value SHOULD have a starting value
//          Value SHOULD have a default maximum value
//          Value SHOULD have a default minimum value
// Notes: 
//          AddValue and SubtractValue functions can be passed negative and
//          positive values respectively
//
//=============================================================================

using System;
using UnityEngine;

[Serializable]
public class Numeric_Range
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float maximum = 100; // Define an upper limit to the value value
    public float minimum = 0; // Define a lower limit to the value value
    [Header("READ-ONLY")]
    public float current; // Store the current value value

    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Functions
    //=-----------------=
    // Add a user defined amount to the current value, and clamp the value between the upper and lower limits
    public void AddValue(float _amount)
    {
        // Clamp current value from exceeding the upper limit
        if (current + _amount > maximum) current = maximum;
        // Keep current value from going below zero (if allowing negative value is disabled)
        else if (current + _amount < minimum) current = 0;
        // No special cases were found, just add the amount to current value
        else current += _amount;
    }
    
    // Subtract a user defined amount to the current value, and clamp the value between the upper and lower limits
    public void SubtractValue(float _amount)
    {
        // Clamp current value from exceeding the upper limit
        if (current - _amount > maximum) current = maximum;
        // Keep current value from going below zero (if allowing negative value is disabled)
        else if (current - _amount < minimum) current = 0;
        // No special cases were found, just subtract the amount from current value
        else current -= _amount;
    }
}

