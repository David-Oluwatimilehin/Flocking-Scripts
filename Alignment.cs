
using UnityEngine;


public class Alignment
{
   public static  Vector2 ComputeAlignment(FlockingAgent myAgent, FlockingAgent[] flock)
   {
        Vector2 alignVec = Vector2.zero;

        foreach( var flockAgent in flock) 
        {
            if (flockAgent!= myAgent)
            {
                if(Vector2.Distance(myAgent.pos,flockAgent.pos) < myAgent.awarenessRadius)  // If distance between agent and neighbour is within its radius
                {
                    // Changes the agents velocity match its neighbour
                    alignVec.x += flockAgent.vel.x; 
                    alignVec.y += flockAgent.vel.y;

                    if (!myAgent.neighbours.Contains(flockAgent)) // Checks to see if neighbour exists within list
                    {
                        myAgent.neighbours.Add(flockAgent); 
                    }
                    
                }
                
            }        
        }

        if (myAgent.neighbours.Count == 0) // If agent has no neighbours return zero
           return alignVec;
        
        // Average the alignment vector by the neigbour count
        alignVec.x /= myAgent.neighbours.Count;
        alignVec.y /= myAgent.neighbours.Count;

        return alignVec;
   }
}
