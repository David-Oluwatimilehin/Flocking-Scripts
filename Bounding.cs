
using UnityEngine;

public class Bounding
{
    public static Vector2 ComputeBounding(FlockingAgent agent, Vector3 center, float radius, float maxBoundingVelocity)
    {
        Vector2 boundVec = Vector2.zero;

        float distanceToCenter = Vector3.Distance(agent.transform.position, center);


        float boundingFactor = (distanceToCenter / radius);

        if (boundingFactor > 1)
        {
            boundingFactor = 1;
        }
        else if (boundingFactor < 0)
        {
            boundingFactor = 0;
        }


        Vector2 directionToCenter = ((Vector2)center - (Vector2)agent.transform.position).normalized;
        boundVec += (directionToCenter * maxBoundingVelocity) * boundingFactor;

        return boundVec;
    }
}
