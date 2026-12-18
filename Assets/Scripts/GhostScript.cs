using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class GhostScript : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    private NavMeshAgent agent;
    
    public float distanToMove = 50f;

    public float speedToChase = 15f;
    public float timeToChase = 5f;
    public float chaseTimer = 5f;

    public float timeToAttack = 2f;
    public float attackTimer = 0f;

    private bool isAttack = false;
    public float distanToAttack = 5f;
    [SerializeField] private float detectionRange = 10f;
    

    void Start()
    {
         Debug.Log("Start");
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

       if(Vector3.Distance(target.position,transform.position) <= distanToMove && isAttack == false)
        {
             agent.SetDestination(target.position);
             agent.isStopped = false;
             agent.speed = speed;
             if(chaseTimer >= timeToChase)
            {
                agent.speed = speedToChase;
            }
            else
            {
                chaseTimer += Time.deltaTime;
            }
        }
        else
        {
            chaseTimer = 0;
            agent.isStopped = true;
        }
        // Debug.Log($"Distance:{Vector3.Distance(target.position,transform.position)}");
     
        if(Vector3.Distance(target.position,transform.position) <= distanToAttack)
        {

              if(attackTimer >= timeToAttack)
            {
                 Debug.Log("Attack");
                 isAttack = true;
                 attackTimer = 0;
            }
            else
            {
                  isAttack = false;
                attackTimer += Time.deltaTime;
            }
           
        }
   
    }
}
