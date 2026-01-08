
using UnityEngine;


public class Alignment
{
   public static  Vector2 ComputeAlignment(FlockingAgent myAgent, FlockingAgent[] flock)
   {
        Vector2 alignVec= Vector2.zero;

        foreach( var flockAgent in flock) 
        {
            if (flockAgent!= myAgent)
            {
                if(Vector2.Distance(myAgent.pos,flockAgent.pos) < myAgent.awarenessRadius)
                {
                    alignVec.x += flockAgent.vel.x;
                    alignVec.y += flockAgent.vel.y;

                    if (!myAgent.neighbours.Contains(flockAgent))
                    {
                        myAgent.neighbours.Add(flockAgent);
                    }
                    
                }
                
            }        
        }

        if (myAgent.neighbours.Count == 0)
           return alignVec;
        
        alignVec.x /= myAgent.neighbours.Count;
        alignVec.y /= myAgent.neighbours.Count;

        return alignVec;
   }
}
