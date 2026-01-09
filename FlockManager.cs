


using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows.Speech;

public class FlockManager : MonoBehaviour
{
    // Bunch of settings for the simulation
    private Vector2 spawnPos;
        
    [Header("Initialisation")]
    public int amountOfAgents;
    public float spawnRadius;
    public float minSpeed;
    public float maxSpeed;
    public Transform parent;


    public FlockingAgent[] agentArray;
    public GameObject agentPrefab;
    

    [Header("Debuging")]
    public bool ShowSpawnRadius;
    public bool ShowPlayerAwareness;
    public bool ShowPlayerSeperation;
    public bool ShowBoundingDist;
    


    [Header("Flocking Behaviours")]
    [Range(0.0f, 1f)] public float SeperationWeight;
    [Range(0.0f, 1f)] public float CohesionWeight;
    [Range(0.0f, 1f)] public float AlignmmentWeight;
    [Range(0.0f, 1f)] public float BoundingWeight;

    [Range(0.0f, 1f)] public float randWeightOne;
    [Range(0.0f, 1f)] public float randWeightTwo;

    public float boundingVolume;

    public Transform t;

    void Start()
    {
        t = GetComponent<Transform>(); 
        InitialiseFlock();
    }

    private void InitialiseFlock()
    {
        agentArray = new FlockingAgent[amountOfAgents];
        // Creates an  aray full of agents with randomised positions and velocities
        for (int i = 0;i<amountOfAgents; i++)
        {
            spawnPos += (Vector2)t.position;
            spawnPos = Random.insideUnitSphere * spawnRadius;
            
            agentPrefab.name = "Agent: " + (i + 1);
            agentPrefab=Instantiate(agentPrefab, spawnPos, Quaternion.identity);
            agentPrefab.transform.SetParent(t,false);

            agentArray[i]=agentPrefab.GetComponent<FlockingAgent>();
            agentArray[i].vel = new Vector2(Random.Range(minSpeed, maxSpeed), Random.Range(minSpeed,maxSpeed));
            
        }
    }

    void Update()
    {

        foreach (var agent in agentArray)
        {
            var align = Alignment.ComputeAlignment(agent, agentArray);
            var cohes = Cohesion.ComputeCohesion(agent, agentArray);
            var seper = Seperation.CalculateSeperation(agent, agentArray);
            var bounds = Bounding.ComputeBounding(agent,transform.position,boundingVolume,maxSpeed);

            // Adds random weighting the application of the forces to the velocity. 
            agent.vel.x += (align.x * AlignmmentWeight* Random.Range(randWeightOne, randWeightTwo)) + 
                (cohes.x * CohesionWeight  * Random.Range(randWeightOne, randWeightTwo)) + 
                (seper.x * SeperationWeight * Random.Range(randWeightOne,randWeightTwo) + 
                (bounds.x * BoundingWeight));
            agent.vel.y += (align.y * AlignmmentWeight * Random.Range(randWeightOne, randWeightTwo)) + 
                (cohes.y * CohesionWeight * Random.Range(randWeightOne, randWeightTwo)) + 
                (seper.y * SeperationWeight * Random.Range(randWeightOne, randWeightTwo)) + 
                (bounds.y * BoundingWeight);

            agent.speed = Mathf.Sqrt((agent.vel.x * agent.vel.x) + (agent.vel.y * agent.vel.y));

            // Accelerates and decellerates the agents as need should they be go too fast or slow
            if (agent.speed < minSpeed)
            {
                agent.vel.x = (agent.vel.x / agent.speed) * minSpeed;
                agent.vel.y = (agent.vel.y / agent.speed) * minSpeed;
            }
            if (agent.speed > maxSpeed)
            {
                agent.vel.x = (agent.vel.x / agent.speed) * maxSpeed;
                agent.vel.y = (agent.vel.y / agent.speed) * maxSpeed;
            }

        }
    }


    void OnDrawGizmos()
    {
        // Draws boundaries and agent awareness radii for debugging purposes
        if (ShowSpawnRadius)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
        
        if(ShowPlayerAwareness)
        {
            Gizmos.color=Color.yellow;
            foreach(var agent in agentArray)
            {
                Gizmos.DrawWireSphere(agent.pos, agent.awarenessRadius);
            }   
        }
        if(ShowPlayerSeperation)
        {
            Gizmos.color = Color.red;
            foreach (var agent in agentArray)
            {
                Gizmos.DrawWireSphere(agent.pos, agent.seperationRadius);
            }
        }

        if(ShowBoundingDist)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, boundingVolume);
            
        }

        
    }


}
