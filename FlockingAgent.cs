using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class FlockingAgent : MonoBehaviour 
{
    public Vector2 pos;
    public Vector2 vel;

    public Transform t;
    public float speed;
    public float awarenessRadius;
    public float seperationRadius;
    public List<FlockingAgent> neighbours;
    
    public void Start()
    {
        pos = transform.position;
        t= GetComponent<Transform>();
    }

    public void Update()
    {



        pos += vel * Time.deltaTime;
        t.position = pos;
    }
    
}