using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class Seperation
{
    public static Vector2 CalculateSeperation(FlockingAgent myAgent, FlockingAgent[] flock)
    {
        Vector3 seperVec = Vector3.zero;

        foreach (var flockAgent in flock)
        {
            if (flockAgent != myAgent)
            {
                if (Vector2.Distance(myAgent.pos, flockAgent.pos) < myAgent.seperationRadius) // Checks if neigbour is within seperation distance
                {
                    // Calculate an offset from the agent to the neigbour
                    seperVec.x += flockAgent.pos.x - myAgent.pos.x;
                    seperVec.y += flockAgent.pos.y - myAgent.pos.y;

                    if (!myAgent.neighbours.Contains(flockAgent)) // Adds neigbour to list if not tracked
                    {
                        myAgent.neighbours.Add(flockAgent);
                    }

                }

            }
        }

        if (myAgent.neighbours.Count == 0)
            return seperVec;
        // Finds the relative offset of the close neighbours
        seperVec.x /= myAgent.neighbours.Count;
        seperVec.y /= myAgent.neighbours.Count;
        // Inverts the vector ato have it point away from it's neigbours
        seperVec.x *= -1f;
        seperVec.y *= -1f;
        // Vector is normalized to ensure smooth directional steering 
        seperVec.Normalize();

        return seperVec;
    }
}
