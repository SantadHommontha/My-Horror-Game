using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent;
    [Header("Target")]
    public Transform target;

[Space]
[Header("Move and MoveSpeed")]
    public float moveSpeed = 5;
    public float chaseSpeed = 20f;
    public float distanceToMove = 20f;
    public float timeToChase = 3f;
    private float chaseTimer = 0f;

[Space]
[Header("Attack")]
    public float distanceToAttack = 5f;

    private bool isAttack = false;
    private bool isStun = false;
    [Space]
    [Header("Gizmos")]
    public bool showGizmos = true;
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {

        if(Vector3.Distance(transform.position,target.position) <= distanceToMove && isAttack == false && isStun == false)
        {
            agent.isStopped = false;
            
            agent.SetDestination(target.position);

            if(chaseTimer >= timeToChase)
            {
                agent.speed = chaseSpeed;
            }
            else
            {
                chaseTimer += Time.deltaTime;
            }
        }
        else
        {
          //  agent.SetDestination(transform.position);
             agent.speed = moveSpeed;
            agent.isStopped = true;
            chaseTimer = 0;
        }

        if(Vector3.Distance(transform.position,target.position) <= distanceToAttack && isStun == false)
        {
            Debug.Log("Attack");
            isAttack = true;
        }
        else
        {
            isAttack = false;
        }



        
    }

    void OnDrawGizmos()
    {
        if(showGizmos == false) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position,distanceToMove);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,distanceToAttack);
    }
}
