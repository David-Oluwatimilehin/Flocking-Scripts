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
                if (Vector2.Distance(myAgent.pos, flockAgent.pos) < myAgent.awarenessRadius)
                {
                    cohesVec.x += flockAgent.pos.x;
                    cohesVec.y += flockAgent.pos.y;

                    if (!myAgent.neighbours.Contains(flockAgent))
                    {
                        myAgent.neighbours.Add(flockAgent);
                    }

                }

            }
        }

        if (myAgent.neighbours.Count == 0)
            return cohesVec;

        cohesVec.x /= myAgent.neighbours.Count;
        cohesVec.y /= myAgent.neighbours.Count;

        cohesVec -= myAgent.pos;
        cohesVec.Normalize();
        
        return cohesVec;
    }
}