//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
//
// Purpose:
//          Contain a float that's clamped between a min & max and can be added
//          and subtracted within that range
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
public struct Numeric_Range
{
    //=-----------------=
    // Public Variables
    //=-----------------=
    public float maximum; // Define an upper limit to the value value
    public float minimum; // Define a lower limit to the value value
    [Header("READ-ONLY")]
    public float current; // Store the current value value

    //=-----------------=
    // Private Variables
    //=-----------------=


    //=-----------------=
    // Functions
    //=-----------------=
    public Numeric_Range(float minimum = 0, float maximum = 100, float current = float.NaN)
    {
        // if (minimum < maximum) use this value if true : use this value if false
        // ? ends the if statement
        this.minimum = (minimum < maximum) ? minimum : maximum; // Clamp minimum value from being greater than the maximum
        this.maximum = (minimum < maximum) ? maximum : minimum; // Clamp maximum value from being less than the minimum
        this.current = (float.IsNaN(current)) ? this.maximum : current; // Assign maximum value as default current value if no current value is specified
    }

    // Add a user defined amount to the current value, and clamp the value between the upper and lower limits
    public static Numeric_Range operator +(Numeric_Range a, float _amount) // _amount is b (operator = a+b)
    {
        // Add the values
        var result = a.current + _amount;
        // Clamp current value from exceeding the upper limit
        if (result > a.maximum) result = a.maximum;
        // Clamp current value from exceeding the lower limit
        else if (result < a.minimum) result = a.minimum;
        // Return the result as the new current value
        return new Numeric_Range(a.minimum, a.maximum, result);
    }
    
    // Subtract a user defined amount to the current value, and clamp the value between the upper and lower limits
    public static Numeric_Range operator -(Numeric_Range a, float _amount) // _amount is b (operator = a+b)
    {
        // Subtract the values
        var result = a.current - _amount;
        // Clamp current value from exceeding the upper limit
        if (result > a.maximum) result = a.maximum;
        // Clamp current value from exceeding the lower limit
        else if (result < a.minimum) result = a.minimum;
        // Return the result as the new current value
        return new Numeric_Range(a.minimum, a.maximum, result);
    }
    
    // Add two numeric ranges together
    public static Numeric_Range operator +(Numeric_Range a, Numeric_Range b)
    {
        return a + b;
    }
}

