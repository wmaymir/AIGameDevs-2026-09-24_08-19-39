using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankPlayerAi : TankPlayer
{
    const float kMinPowerRange = (kMaxPower / 4);
    const float kLowPowerRange = (kMaxPower / 2);
    const float kMediumPowerRange = kMaxPower - (kMaxPower / 4);
    const float kStrongPowerRange = kMaxPower;

    const float kLowAngleRange = 90.0f;
    const float kMediumAngleRange = 60.0f;
    const float kHighAngleRange = 30.0f;

    public float fTurretRotationSpeed = 20.0f;

    bool bChosenAim = false;
    float fDesiredAngle = 0.0f;
    bool bChosenPower = false;
    float fDesiredPower = 0.0f;

    float fCurrentAngle = 0.0f;

    //--------------------------------------------------------------------------------------------------

    private void Reset()
    {
        bChosenAim = false;
        bChosenPower = false;
        fCurrentAngle = 0.0f;
        fDesiredPower = 0.0f;
        fFirePower = 0.0f;

        powerBar.transform.gameObject.SetActive(false);
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Aim()
    {
        if (!bChosenAim)
        {
            //Set turret to face up, so we can rotate it into position.
            RotateCannon(0.0f, 1);

            //Get the desired power for the shot.
            SetAim();
        }
        else
        {
            if (fCurrentAngle < fDesiredAngle)
            {
                fCurrentAngle += fTurretRotationSpeed * Time.deltaTime;

                RotateCannon(fCurrentAngle, 1);
            }
            else
            {
                //Get the vector in current direction.
                float radian = Mathf.Deg2Rad * fCurrentAngle;

                Vector2 vEndOfTurretPos = (Vector2)transform.position + Vector2.up;
                vFireDirection = VectorMath.RotateAroundAPoint((Vector2)transform.position, vEndOfTurretPos, radian);
                vFireDirection = VectorMath.Normalize(vFireDirection);

                powerBar.transform.gameObject.SetActive(true);

                //We are facing the correct direction.
                return true;
            }
        }

        //return true when at correct angle.
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    void SetAim()
    {
        Vector3 vecToOpp = Vector3.zero;

        //----------------------------------------------------------------------------------------------
        //Get the other tank - Both should be children of the same parent.
        Transform parent = transform.parent;
        for (int iTankIdx = 0; iTankIdx < parent.childCount; iTankIdx++)
        {
            //If the current tank is not us, then it must be the other tank.
            if (parent.GetChild(iTankIdx) != transform)
            {
                vecToOpp = transform.position - parent.GetChild(iTankIdx).position;
                break;
            }
        }
        //----------------------------------------------------------------------------------------------

        //ELEVATION FUZZY MANIFOLD

        //Holds the height difference to the opponent
        float fElevation = vecToOpp.y;

        //Shifts values by 75.
        //This is so that we only work with positive values for the fuzzysets to read.
        //This is necessary because there are negative coordinates in the map below 0, 0
        float fElevationShift = 75.0f;
        fElevation += fElevationShift;

        //Uses the functions we made in the fuzzyfunctions script
        //Gets the membership for the below set (which is a downwards slope)
        float fElevation_Below = FuzzyFunctions.ReverseGradient(fElevation, fElevationShift, 0.0f);

        //Gets the membership for the same set (which is triangular)
        float fElevation_Same = FuzzyFunctions.Triangle(fElevation, fElevationShift - 32.5f, fElevationShift, fElevationShift + 32.5f);

        //Gets the membership for the above set (which is an upwards slope)
        float fElevation_Above = FuzzyFunctions.Gradient(fElevation, fElevationShift, fElevationShift + 75.0f);


        //WIND FUZZY MANIFOLD

        //AI is always on the right;
        //Negative wind always means towards the player and positive wind always is towards the AI
        float fWindStrength = environment.fWindStrength;

        //We add the maximum wind stregnth allowed to have usable number that is never negative
        fWindStrength += Environment.kMaxWindStrength;

        //Gets the membership for the fast and with set
        float fWind_Fast_With = FuzzyFunctions.ReverseGradient(fWindStrength, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength - 5.0f);
        //Gets the membership for the slow and with set
        float fWind_Slow_With = FuzzyFunctions.Triangle(fWindStrength, Environment.kMaxWindStrength - 5.0f, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength + 2.5f);
        //Gets the membership for the slow and against set
        float fWind_Slow_Against = FuzzyFunctions.Triangle(fWindStrength, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength + 2.5f, Environment.kMaxWindStrength + 5.0f);
        //Gets the membership for the fast and against set
        float fWind_Fast_Against = FuzzyFunctions.Gradient(fWindStrength, Environment.kMaxWindStrength + 2.5f, Environment.kMaxWindStrength + 5.0f);


        //FUZZY RULES CALCULATION

        //all outcomes for fast against
        float fRule1 = FuzzyFunctions.AND(fElevation_Above, fWind_Fast_Against);
        float fRule2 = FuzzyFunctions.AND(fElevation_Same, fWind_Fast_Against);
        float fRule3 = FuzzyFunctions.AND(fElevation_Below, fWind_Fast_Against);

        //all outcomes for slow against
        float fRule4 = FuzzyFunctions.AND(fElevation_Above, fWind_Slow_Against);
        float fRule5 = FuzzyFunctions.AND(fElevation_Same, fWind_Slow_Against);
        float fRule6 = FuzzyFunctions.AND(fElevation_Below, fWind_Slow_Against);

        //all outcomes for slow with
        float fRule7 = FuzzyFunctions.AND(fElevation_Above, fWind_Slow_With);
        float fRule8 = FuzzyFunctions.AND(fElevation_Same, fWind_Slow_With);
        float fRule9 = FuzzyFunctions.AND(fElevation_Below, fWind_Slow_With);

        //all outcomes for fast with
        float fRule10 = FuzzyFunctions.AND(fElevation_Above, fWind_Fast_With);
        float fRule11 = FuzzyFunctions.AND(fElevation_Same, fWind_Fast_With);
        float fRule12 = FuzzyFunctions.AND(fElevation_Below, fWind_Fast_With);


        //ANGLE CALCULATIONS
        //lowest angle is 90' (left), and highest is 0' (up)

        //Uses the OR function from the fuzzy functions script
        //Set low angle
        float fAngle_Low = FuzzyFunctions.OR(fRule1, FuzzyFunctions.OR(fRule2, FuzzyFunctions.OR(
            fRule3, FuzzyFunctions.OR(fRule9, FuzzyFunctions.OR(fRule10, FuzzyFunctions.OR(fRule11, fRule12))))));

        //Set Medium angle
        float fAngle_Medium = FuzzyFunctions.OR(fRule4, FuzzyFunctions.OR(fRule6, fRule8));

        //Set High angle
        float fAngle_High = FuzzyFunctions.OR(fRule5, fRule7);


        //OUTCOME (makes the AI random rather than traditional defuzzification
        if (fAngle_Low > fAngle_Medium && fAngle_Low > fAngle_High)
        {
            //Sets the angle as a random "low value"
            fDesiredAngle = Random.Range(kMediumAngleRange, kLowAngleRange);
        }
        else if (fAngle_Medium > fAngle_High)
        {
            //Sets the angle as a random "medium value"
            fDesiredAngle = Random.Range(kHighAngleRange, kMediumAngleRange);
        }
        else
        {
            //Sets the angle as a random "high value"
            fDesiredAngle = Random.Range(0.0f, kHighAngleRange);
        }

        //We now have our angle.
        bChosenAim = true;

        //YOUR DID IT!!!!
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Fire()
    {
        if(!bChosenPower)
        {
            //Get the desired power for the shot.
            SetPower();
        }
        else
        {
            if (powerBar != null)
            {
                //Power of shot increases whilst we are not at the right power.
                if (fFirePower < fDesiredPower)
                {
                    fFirePower += 50.0f;

                    //Fill the power bar the required amount.
                    powerBar.value = fFirePower / kMaxPower;
                }

                //When power is set - Fire a rocket.
                else
                {
                    FireRocket();

                    //Reset internal variables to allow us to recalculate next turn.
                    Reset();

                    return true;
                }
            }
        }
       
        //return true when at correct power.
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    void SetPower()
    { 
        Vector3 vecToOpp = Vector3.zero;

        //----------------------------------------------------------------------------------------------
        //Get the other tank - Both should be children of the same parent.
        Transform parent = transform.parent;
        for (int iTankIdx = 0; iTankIdx < parent.childCount; iTankIdx++)
        {
            //If the current tank is not us, then it must be the other tank.
            if (parent.GetChild(iTankIdx) != transform)
            {
                vecToOpp = parent.GetChild(iTankIdx).position - transform.position;
                break;
            }
        }
        //----------------------------------------------------------------------------------------------


        //Create a local variable to hold distance to oponent
        float fDistance = vecToOpp.magnitude;

        float fDistance_Near = FuzzyFunctions.ReverseGradient(fDistance, 105.0f, 52.5f);
        float fDistance_Medium = FuzzyFunctions.Triangle(fDistance, 52.5f, 105.0f, 157.5f);
        float fDistance_Far = FuzzyFunctions.Gradient(fDistance, 105.0f, 157.5f);

        //Calculate wind strength
        float fWindStrength = environment.fWindStrength;
        fWindStrength += Environment.kMaxWindStrength;

        float fWind_Fast_With = FuzzyFunctions.ReverseGradient(fWindStrength, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength - 5.0f);
        float fWind_Slow_With = FuzzyFunctions.Triangle(fWindStrength, Environment.kMaxWindStrength - 5.0f, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength + 2.5f);
        float fWind_Slow_Against = FuzzyFunctions.Triangle(fWindStrength, Environment.kMaxWindStrength - 2.5f, Environment.kMaxWindStrength + 2.5f, Environment.kMaxWindStrength + 5.0f);
        float fWind_Fast_Against = FuzzyFunctions.Gradient(fWindStrength, Environment.kMaxWindStrength + 2.5f, Environment.kMaxWindStrength + 5.0f);

        //Calculate values for each rule
        float fRule1 = FuzzyFunctions.AND(fDistance_Near, fWind_Fast_Against);
        float fRule2 = FuzzyFunctions.AND(fDistance_Medium, fWind_Fast_Against);
        float fRule3 = FuzzyFunctions.AND(fDistance_Far, fWind_Fast_Against);

        float fRule4 = FuzzyFunctions.AND(fDistance_Near, fWind_Slow_Against);
        float fRule5 = FuzzyFunctions.AND(fDistance_Medium, fWind_Slow_Against);
        float fRule6 = FuzzyFunctions.AND(fDistance_Far, fWind_Slow_Against);

        float fRule7 = FuzzyFunctions.AND(fDistance_Near, fWind_Slow_With);
        float fRule8 = FuzzyFunctions.AND(fDistance_Medium, fWind_Slow_With);
        float fRule9 = FuzzyFunctions.AND(fDistance_Far, fWind_Slow_With);

        float fRule10 = FuzzyFunctions.AND(fDistance_Near, fWind_Fast_With);
        float fRule11 = FuzzyFunctions.AND(fDistance_Medium, fWind_Fast_With);
        float fRule12 = FuzzyFunctions.AND(fDistance_Far, fWind_Fast_With);

        //Combine rules to give us a single crisp value
        float fPower_Light = FuzzyFunctions.OR(fRule4, FuzzyFunctions.OR(fRule7, FuzzyFunctions.OR(fRule10, fRule11)));
        float fPower_Medium = FuzzyFunctions.OR(fRule1, FuzzyFunctions.OR(fRule5, FuzzyFunctions.OR(fRule6, FuzzyFunctions.OR(fRule8, FuzzyFunctions.OR(fRule9, fRule12)))));
        float fPower_Strong = FuzzyFunctions.OR(fRule2, fRule3);

        //Check if Light was highest score
        if (fPower_Light > fPower_Medium && fPower_Light > fPower_Strong)
        {
            fDesiredPower = Random.Range(kMinPowerRange, kLowPowerRange);
        }

        //Medium?
        else if (fPower_Medium > fPower_Strong)
        {
            fDesiredPower = Random.Range(kLowPowerRange, kMediumPowerRange);
        }

        //Strong is the only option left
        else
        {
            fDesiredPower = Random.Range(kMediumPowerRange, kStrongPowerRange);
        }

        //We now have our power.
        bChosenPower = true;
    }

    //--------------------------------------------------------------------------------------------------
}
