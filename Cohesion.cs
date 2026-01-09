using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cohesion
{
    public static Vector2 ComputeCohesion(FlockingAgent myAgent, FlockingAgent[] flock)
    {
        Vector2 cohesVec = Vector2.zero;

        foreach (var flockAgent in flock)
        {
            if (flockAgent != myAgent)
            {
                if (Vector2.Distance(myAgent.pos, flockAgent.pos) < myAgent.awarenessRadius) // Checks if other agent is within range
                {
                    // Accumulatates positions of neigbours within the awareness radius
                    cohesVec.x += flockAgent.pos.x;
                    cohesVec.y += flockAgent.pos.y;

                    if (!myAgent.neighbours.Contains(flockAgent)) // Adds the neigbour if not already within list
                    {
                        myAgent.neighbours.Add(flockAgent);
                    }

                }

            }
        }
        // If there are no neighbours return vector
        if (myAgent.neighbours.Count == 0)
            return cohesVec;
        // Takes the average positions to determine the center of mass
        cohesVec.x /= myAgent.neighbours.Count;
        cohesVec.y /= myAgent.neighbours.Count;

        // Moves the agent toward the center of mass
        cohesVec -= myAgent.pos;
        cohesVec.Normalize();
        
        return cohesVec;
    }
}