using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GhostScript : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    private NavMeshAgent agent;
   

    [SerializeField] private float detectionRange = 10f;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
       
        if(agent)
        {
            agent.speed = speed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(agent == null) return;


        agent.SetDestination(target.position);
    }
}
