using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuzzyFunctions
{
    //--------------------------------------------------------------------------------------------------
    //Set Operators

    static public float AND(float a, float b)
    {

        // Returns the lower of two values.

        return Mathf.Min(a, b);
    }

    //--------------------------------------------------------------------------------------------------

    static public float OR(float a, float b)
    {

        // Returns the greater of two values.

        return Mathf.Max(a, b);
    }

    //--------------------------------------------------------------------------------------------------

    static public float NOT(float a)
    {

        // Returns a membership that isn't part of the set.

        return 1.0f - a;
    }

    //--------------------------------------------------------------------------------------------------
    //Fuzzy Set functions.

    static public float Gradient(float fValue, float fLow, float fHigh)
    {

        // The gradient is effectively the slope of a line that connects a specified low and high point.
        // If the input value is less than the start of the gradient, the membership returns as 0.

        if (fValue <= fLow)
        {

            return 0.0f;
        }

        // If the input is too high for the gradient, it returns 1 instead.

        else if (fValue >= fHigh)
        {

            return 1.0f;
        }

        // Handles everything within the possible gradient.

        else
        {

            float fDifference = fHigh - fLow;
            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return ((fValue - fLow) / fDifference);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    static public float ReverseGradient(float fValue, float fLow, float fHigh)
    {

        // Contains effectively the same logic as the Gradient, just reversed.
        // Highs and Lows were swapped around as well as the return values for when the value exceeds the high / low.

        if (fValue <= fHigh)
        {

            return 1.0f;
        }

        else if (fValue >= fLow)
        {

            return 0.0f;
        }

        else
        {

            float fDifference = fLow - fHigh;
            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return ((fValue - fHigh) / fDifference);
            }
        }
}

    //--------------------------------------------------------------------------------------------------

    static public float Triangle(float fValue, float fLowStart, float fHigh, float fLowEnd)
    {
        
        // Triangles have two gradients with two different low ends which surround a single high end.
        // Zero membership returns if the input is less than the left gradient start or right gradient end.

        if (fValue <= fLowStart || fValue >= fLowEnd)
        {

            return 0.0f;
        }

        // This handles the line for the left gradient.

        else if ((fValue > fLowStart) && (fValue < fHigh))
        {

            float fDifference = fHigh - fLowStart;

            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return ((fValue - fLowStart) / fDifference);
            }
        }

        // The right gradient is effectively the same with the inverse logic.

        else
        {

            float fDifference = fLowEnd - fHigh;

            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return ((fValue - fHigh) / fDifference);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    static public float BinaryStep(float fValue, float fCutoff, bool bPositiveIfGreaterThanCutoff)
    {

        // Checks to see if the input is higher than the specified cutoff or not.

        if (bPositiveIfGreaterThanCutoff)
        {

            if (fValue >= fCutoff)
            {

                return 1.0f;
            }

            else
            {

                return 0.0f;
            }
        }

        // The reverse check.

        else
        {

            if (fValue < fCutoff)
            {

                return 1.0f;
            }

            else
            {

                return 0.0f;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    static public float Trapezoid(float fValue, float fLowStart, float fHighStart, float fHighEnd, float fLowEnd)
    {
        
        // The trapezoid is similar to the triangle, but it has two low point and two high points instead.
        // The high points are still surrounded by the low points.

        // Tests for being outside the left gradient.

        if (fValue <= fLowStart)
        {

            return 0.0f;
        }

        else if ((fValue >= fHighStart) && (fValue <= fHighEnd))
        {

            return 1.0f;
        }

        // Tests for being outside the right gradient.

        else if (fValue >= fLowEnd)
        {

            return 0.0f;
        }

        // Handles the left gradient.

        else if ((fValue > fLowStart) && (fValue < fHighStart))
        {

            float fDifference = fHighStart - fLowStart;
            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return ((fValue - fLowStart) / fDifference);
            }
        }

        // Handles the right gradient.

        else
        {

            float fDifference = fLowEnd - fHighEnd;
            if (fDifference == 0.0f)
            {

                return 0.0f;
            }

            else
            {

                return 1.0f - ((fValue - fHighEnd) / fDifference);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------
}
