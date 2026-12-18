using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class Enemy2 : MonoBehaviour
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

   public enum State
    {
        idel,
        walk,
        run,
        Attack,
        stun,
        Dead
    }
    public State state = State.idel;
   // public string state = "idel";

    // 1 = idel
    // 2 = walk
   // public int state = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(state == State.idel)
        {
             if(Vector3.Distance(transform.position,target.position) <= distanceToMove )
            {
                state = State.walk;
            }
        }
        else if (state == State.walk)
        {
            agent.speed = moveSpeed;
            if(chaseTimer >= timeToChase)
            {
                state =State.run;
            }
            
        }
        else if(state == State.Attack)
        {
            agent.speed = chaseSpeed;
        }
        // else if(state == "Attack")
        // {
            
        // }
        //  else if(state == "4")
        // {
            
        // }
        // else if(state == "Dead")
        // {
            
        // }
    }
}
