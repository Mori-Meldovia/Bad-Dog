using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class OwnerController : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Insert Character Controller")]
    private CharacterController controller;

    [SerializeField]
    [Tooltip("Insert Animator Controller")]
    private Animator ownerAnimator;

    [SerializeField]
    [Tooltip("Insert Tracked Object (Player)")]
    private Transform tracked;

    [SerializeField]
    private float currSpeed = 1.0f;

    private float startSpeed = 1.0f;

    private float maxSpeed = 10.0f;

    private float timeInterval = 15.0f;
    private float timeClock = 0.0f;

    private float speedIncrement = 0.5f;

    private float speedToRun = 4.0f;

    private float swipeDistance = 1.5f;

    public float updateInterval = 0.2f;

    private bool isOnPoop;

    private NavMeshAgent agent;
    private float trackDogTimer;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currSpeed = startSpeed;
        timeClock = 0.0f;
        trackDogTimer = 0.0f;
        isOnPoop = false;
    }

    // Update is called once per frame
    void Update()
    {
        timeClock += Time.deltaTime;
        trackDogTimer += Time.deltaTime;

        if (trackDogTimer >= updateInterval)
        {
            agent.SetDestination(tracked.position);
            trackDogTimer = 0f;
        }

        float playerSpeed = agent.velocity.magnitude;

        UpdateAnimator(playerSpeed);
        UpdateSpeed();
    }

    public IEnumerable activatePoopAnimation()
    {
        ownerAnimator.SetBool("isOnPoop", true);
        isOnPoop = true;
        // Wait one frame for the Animator to enter the new state
        yield return null;

        float duration = ownerAnimator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(duration);

        ownerAnimator.SetBool("isOnPoop", false);
        isOnPoop = false;

        // needs method to know when its not on poop
    }

    private void UpdateAnimator(float movement)
    {
        // Priority of Animations: Poop (Not in this animator), Swipe, Movement: run, walk
        if (!isOnPoop && getPlayerProximity() <= swipeDistance)
        {
            ownerAnimator.SetBool("isNearPlayer", true);
            ownerAnimator.SetBool("isMoving", false);
        }

        else if (!isOnPoop && movement > 0 && currSpeed > speedToRun)
        {
            ownerAnimator.SetBool("isNearPlayer", false);
            ownerAnimator.SetBool("isMoving", true);
            ownerAnimator.SetBool("isFast", true);
        }

        else if (!isOnPoop && movement > 0 && currSpeed > 0)
        {
            ownerAnimator.SetBool("isNearPlayer", false);
            ownerAnimator.SetBool("isMoving", true);
            ownerAnimator.SetBool("isFast", false);
        }

        else
        {
            ownerAnimator.SetBool("isNearPlayer", false);
            ownerAnimator.SetBool("isMoving", false);
        }
    }

    private void UpdateSpeed()
    {
        if (timeClock >= timeInterval && currSpeed <= maxSpeed)
        {
            timeClock = 0;
            currSpeed += speedIncrement;
        }
    }


    // returns player's speed!
    private float getPlayerProximity()
    {
        return Vector3.Distance(controller.transform.position, tracked.position);
    }
}
