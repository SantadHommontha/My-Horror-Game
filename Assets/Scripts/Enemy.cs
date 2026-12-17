using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
   public enum EnemyState
    {
        Idle,
        Walk,
        Run,
        Attack,
        Dead
    }
    
    [Header("Target & Stats")]
    public Transform target;
    public float hp = 100f;
    public bool isDead = false;

    [Header("Ranges & Speeds")]
    public float detectRange = 12f;      // ระยะที่เริ่มรับรู้เป้าหมาย
    public float attackRange = 2f;       // ระยะโจมตี
    public float walkSpeed = 2.5f;       // ความเร็วตอนเดิน
    public float runSpeed = 6f;          // ความเร็วตอนวิ่ง

    [Header("Timers")]
    public float walkToRunDuration = 3f; // เดินตามกี่วินาทีถึงเปลี่ยนเป็นวิ่ง
    public float attackCooldown = 1.2f;  // เวลารอระหว่างการโจมตีแต่ละครั้ง

    [Header("Current State")]
    public EnemyState currentState = EnemyState.Idle;

    private NavMeshAgent agent;
    private float followTimer;
    private float attackTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        StartState(EnemyState.Idle);
    }

    void Update()
    {
        // เช็คตายจากส่วนกลาง ถ้า HP <= 0 ให้เปลี่ยนเป็น Dead ทันที
        if (!isDead && hp <= 0f)
        {
            isDead = true;
            ChangeState(EnemyState.Dead);
        }

        UpdateState(currentState);
    }

    // ตัวกลางสำหรับเปลี่ยน State: เรียก EndState ของอันเก่าก่อน แล้วค่อยเรียก StartState ของอันใหม่
    public void ChangeState(EnemyState nextState)
    {
        if (currentState == nextState && currentState != EnemyState.Idle) return;

        EndState(currentState);
        currentState = nextState;
        StartState(currentState);
    }

    // ทำงานครั้งเดียวตอนเริ่มเข้า State นั้นๆ
    private void StartState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Idle:
                followTimer = 0f;
                agent.ResetPath();
                agent.isStopped = true;
                Debug.Log("State -> Idle");
                break;

            case EnemyState.Walk:
                followTimer = 0f;
                agent.isStopped = false;
                agent.speed = walkSpeed;
                Debug.Log("State -> Walk");
                break;

            case EnemyState.Run:
                agent.isStopped = false;
                agent.speed = runSpeed;
                Debug.Log("State -> Run");
                break;

            case EnemyState.Attack:
                followTimer = 0f;
                attackTimer = 0f; // ให้โจมตีได้ทันทีเมื่อเข้าสู่ระยะโจมตี
                agent.ResetPath();
                agent.isStopped = true;
                Debug.Log("State -> Attack");
                break;

            case EnemyState.Dead:
                agent.ResetPath();
                agent.isStopped = true;
                agent.enabled = false;
                Debug.Log("State -> Dead");
                break;
        }
    }

    // ทำงานตลอดเวลา (ทุกเฟรม) ตาม State ปัจจุบัน
    private void UpdateState(EnemyState state)
    {
        float distanceToTarget = GetDistanceToTarget();

        switch (state)
        {
            case EnemyState.Idle:
                // ถ้ามี target และอยู่ในระยะตรวจจับ -> เริ่มเดินตาม
                if (HasTargetInRange(detectRange))
                {
                    ChangeState(EnemyState.Walk);
                }
                break;

            case EnemyState.Walk:
                // หลุดจากระยะตรวจจับหรือไม่มี target -> หยุดและกลับไป Idle
                if (!HasTargetInRange(detectRange))
                {
                    ChangeState(EnemyState.Idle);
                    return;
                }

                // ถึงระยะโจมตี -> เปลี่ยนเป็น Attack
                if (distanceToTarget <= attackRange)
                {
                    ChangeState(EnemyState.Attack);
                    return;
                }

                // เดินไล่ตาม target และนับเวลาเพื่อเปลี่ยนเป็นวิ่ง
                agent.SetDestination(target.position);
                followTimer += Time.deltaTime;

                if (followTimer >= walkToRunDuration)
                {
                    ChangeState(EnemyState.Run);
                }
                break;

            case EnemyState.Run:
                // หลุดจากระยะตรวจจับหรือไม่มี target -> หยุดวิ่งและกลับไป Idle
                if (!HasTargetInRange(detectRange))
                {
                    ChangeState(EnemyState.Idle);
                    return;
                }

                // ถึงระยะโจมตี -> เปลี่ยนเป็น Attack
                if (distanceToTarget <= attackRange)
                {
                    ChangeState(EnemyState.Attack);
                    return;
                }

                // วิ่งไล่ตาม target
                agent.SetDestination(target.position);
                break;

            case EnemyState.Attack:
                if (target == null)
                {
                    ChangeState(EnemyState.Idle);
                    return;
                }

                // หันหน้าเข้าหา target ขณะโจมตี
                FaceTarget();

                // นับคูลดาวน์และสั่งโจมตีเมื่ออยู่ในระยะ
                attackTimer -= Time.deltaTime;
                if (distanceToTarget <= attackRange && attackTimer <= 0f)
                {
                    Debug.Log("Attack");
                    attackTimer = attackCooldown;
                }

                // ถ้า target เดินหนีออกจากระยะโจมตี
                if (distanceToTarget > attackRange)
                {
                    if (distanceToTarget <= detectRange)
                    {
                        ChangeState(EnemyState.Run);
                    }
                    else
                    {
                        ChangeState(EnemyState.Idle);
                    }
                }
                break;

            case EnemyState.Dead:
                // ตายแล้ว ไม่ต้องทำอะไรต่อ
                break;
        }
    }

    // ทำงานก่อนจะเปลี่ยนไป State ถัดไป
    private void EndState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Idle:
                agent.isStopped = false;
                break;

            case EnemyState.Walk:
                // เผื่อต้องล้างค่าชั่วคราวก่อนออกจาก Walk
                break;

            case EnemyState.Run:
                // เผื่อต้องลดค่าชั่วคราวก่อนออกจาก Run
                break;

            case EnemyState.Attack:
                attackTimer = 0f;
                agent.isStopped = false;
                break;

            case EnemyState.Dead:
                break;
        }
    }

    private bool HasTargetInRange(float range)
    {
        return target != null && GetDistanceToTarget() <= range;
    }

    private float GetDistanceToTarget()
    {
        if (target == null) return Mathf.Infinity;
        return Vector3.Distance(transform.position, target.position);
    }

    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position);
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    // วาดเส้นระยะตรวจจับและระยะโจมตีใน Scene View เพื่อช่วยกะระยะง่ายๆ
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
