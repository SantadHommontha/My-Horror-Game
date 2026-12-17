using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class State : MonoBehaviour
{
    public enum StateTest
    {
        Idle,
        State1,
        State2,
        State3
    }
    public MeshRenderer meshRenderer;
    public Material red;
    public Material green;
    public Material blue;
    public StateTest currentState = StateTest.Idle;

    public Transform ff;
    public Rigidbody rb;

    public void StartState(StateTest newState)
    {
      
        currentState = newState;

        switch (newState)
        {
            case StateTest.Idle:
                // Code for Idle state
                break;
            case StateTest.State1:
                meshRenderer.material = red;
                break;
            case StateTest.State2:
                meshRenderer.material = green;
                break;
            case StateTest.State3:
                meshRenderer.material = blue;
                break;
            default:
                Debug.LogWarning("Unknown state: " + newState);
                break;
        }
    }

    private void UpdateState()
    {
        switch (currentState)
        {
            case StateTest.Idle:
               if(Input.GetKeyDown(KeyCode.Alpha1))
                {
                    StartState(StateTest.State1);
                }
                 if(Input.GetKeyDown(KeyCode.Alpha2))
                {
                    StartState(StateTest.State2);
                }
                 if(Input.GetKeyDown(KeyCode.Alpha3))
                {
                    StartState(StateTest.State3);
                }
                break;
            case StateTest.State1:
             if(Input.GetKeyDown(KeyCode.Alpha2))
                {
                    StartState(StateTest.State2);
                }
                 if(Input.GetKeyDown(KeyCode.Alpha3))
                {
                    StartState(StateTest.State3);
                }
               break;
            case StateTest.State2:
             
                break;
            case StateTest.State3:
              
                break;
            default:
                Debug.LogWarning("Unknown state: " + currentState);
                break;
        }
    }

    private void EndState()
    {
        switch (currentState)
        {
            case StateTest.State1:
                // Code for State1
                break;
            case StateTest.State2:
                // Code for State2
                break;
            case StateTest.State3:
                // Code for State3
                break;
            default:
                Debug.LogWarning("Unknown state: " + currentState);
                break;
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      UpdateState();
    }
}
