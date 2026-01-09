
using UnityEngine;

public class Bounding
{
    public static Vector2 ComputeBounding(FlockingAgent agent, Vector3 center, float radius, float maxBoundingVelocity)
    {
        Vector2 boundVec = Vector2.zero;
        float threshold = 0.8f; // Starts constraints at 80 percent through

        float distanceToCenter = Vector3.Distance(agent.transform.position, center);
        float t = distanceToCenter / radius;

        // If agent is outside the inner buffer zone
        if (t > threshold)
        {
            // Determine the force from 0 to 1 at radius edge
            float boundingFactor = (t - threshold) / (1 - threshold);
            boundingFactor = Mathf.Clamp01(boundingFactor);

            // Calculate direction and apply force
            Vector2 directionToCenter = ((Vector2)center - (Vector2)agent.transform.position).normalized;
            boundVec = directionToCenter * maxBoundingVelocity * boundingFactor;
        }

        return boundVec;
    }
}
