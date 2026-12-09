using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ฌGhostScript : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;

    private NavMeshAgent agent;
    // Start is called before the first frame update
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
