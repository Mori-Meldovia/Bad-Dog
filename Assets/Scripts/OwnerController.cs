using System.Collections;
using System.Collections.Generic;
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
    private UIManager uiManager;

    [SerializeField]
    private float currSpeed;

    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private float startingAgentSpeed;

    private float startSpeed = 1.5f;

    private float maxSpeed = 10.0f;

    private float timeInterval = 10.0f;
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
        startingPosition = transform.position;
        startingRotation = transform.rotation;
        startingAgentSpeed = agent.speed;
    }

    // Update is called once per frame
    void Update()
    {
        timeClock += Time.deltaTime;
        trackDogTimer += Time.deltaTime;

        if (!isOnPoop && trackDogTimer >= updateInterval)
        {
            agent.SetDestination(tracked.position);
            trackDogTimer = 0f;
        }

        float playerSpeed = agent.velocity.magnitude;

        UpdateAnimator(playerSpeed);
        UpdateSpeed();
    }

    public void Restart()
    {
        // Cancel a poop stumble in progress
        StopAllCoroutines();
        isOnPoop = false;
        ownerAnimator.SetBool("isOnPoop", false);
        ownerAnimator.SetBool("isNearPlayer", false);
        ownerAnimator.SetBool("isMoving", false);

        // Back to round-one speed
        currSpeed = startSpeed;
        agent.speed = startingAgentSpeed;
        timeClock = 0f;
        trackDogTimer = 0f;

        // A NavMeshAgent drives the transform itself and snaps it back to its own
        // position, so setting transform.position does nothing. Warp moves the agent.
        agent.ResetPath();
        agent.Warp(startingPosition);
        transform.rotation = startingRotation;
        agent.isStopped = false;
    }

    public IEnumerator activatePoopAnimation(GameObject poopObject)
    {
        ownerAnimator.SetBool("isOnPoop", true);
        isOnPoop = true;
        agent.isStopped = true; // Pauses the Owner while stepping in poop

        yield return null;

        float duration = ownerAnimator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(duration + 1);

        ownerAnimator.SetBool("isOnPoop", false);
        isOnPoop = false;
        agent.isStopped = false; // Resumes chasing the player

        // Destroy the poop object if it still exists
        if (poopObject != null)
        {
            Destroy(poopObject);
        }
    }

    private void UpdateAnimator(float movement)
    {
        // Priority of Animations: Poop (Not in this animator), Swipe, Movement: run, walk
        if (!isOnPoop && getPlayerProximity() <= swipeDistance)
        {
            ownerAnimator.SetBool("isNearPlayer", true);
            ownerAnimator.SetBool("isMoving", false);

            agent.isStopped = true;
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
        if (timeClock >= timeInterval && currSpeed < maxSpeed)
        {
            timeClock = 0;
            currSpeed += speedIncrement;
            agent.speed = currSpeed;
            Debug.Log("Current Speed: " + agent.speed);
        }
    }


    // returns player's speed!
    private float getPlayerProximity()
    {
        return Vector3.Distance(controller.transform.position, tracked.position);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Poop") && !isOnPoop)
        {
            Debug.Log("ah! poop!");
            StartCoroutine(activatePoopAnimation(other.gameObject));
        }

    }

    // Called by an Animation Event on the swipe clip (relayed through
    // OwnerHelperAnimationReceiver, which sits on the same object as the Animator)
    public void OnSwipeAnimationFinished()
    {
        // Only count the hit if the dog is still in range, so dodging the swipe works
        if (isOnPoop || getPlayerProximity() > swipeDistance)
        {
            agent.isStopped = false;
            return;
        }

        GameObject gameManagerObject = GameObject.FindGameObjectWithTag("GameManager");
        if (gameManagerObject != null)
        {
            gameManagerObject.GetComponent<GameManager>().EndGame();
        }
        else
        {
            Debug.LogWarning("Owner swiped the dog but no GameManager was found!");
        }
    }
}
