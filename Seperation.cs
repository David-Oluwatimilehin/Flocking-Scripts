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
                if (Vector2.Distance(myAgent.pos, flockAgent.pos) < myAgent.seperationRadius)
                {
                    seperVec.x += flockAgent.pos.x - myAgent.pos.x;
                    seperVec.y += flockAgent.pos.y - myAgent.pos.y;

                    if (!myAgent.neighbours.Contains(flockAgent))
                    {
                        myAgent.neighbours.Add(flockAgent);
                    }

                }

            }
        }

        if (myAgent.neighbours.Count == 0)
            return seperVec;

        seperVec.x /= myAgent.neighbours.Count;
        seperVec.y /= myAgent.neighbours.Count;

        seperVec.x *= -1f;
        seperVec.y*= -1f;

        seperVec.Normalize();

        return seperVec;
    }
}
