
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class DogController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float acceleration = 12f;

    [Header("Jumping")]
    [SerializeField] private float minimumJumpMoveSpeed = 3f;

    [Header("Footsteps")]
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip runSound;
    [SerializeField] private float walkStepInterval = 0.45f;
    [SerializeField] private float walkStartTime = 0.2f; // Seconds to skip at the start
    [SerializeField, Range(0f, 1f)] private float walkVolume = 0.4f;

    [Header("Eating")]
    [SerializeField] private float eatingDistance = 1.5f;
    [SerializeField] private float eatingInterval = 0.3f;
    [SerializeField] private float biteSize = 3.5f;

    [Header("Pooping")]
    [SerializeField] private GameObject normalPoopPrefab;
    [SerializeField] private GameObject goldenPoopPrefab;
    [SerializeField] private Transform poopSpawnPoint;
    [SerializeField] private float poopCost = 5f;

    [SerializeField] private LayerMask groundLayers;

    [SerializeField, Range(0f, 1f)]
    private float goldenPoopChance = 0.1f;

    [SerializeField]
    private Vector3 poopRotationOffset =
        new Vector3(0f, 0f, 0f);

    [SerializeField] private float poopSpawnDelay = 0.6f;

    // This should match the shortened poop animation duration.
    [SerializeField] private float poopActionDuration = 1.3f;

    [SerializeField] private float poopGroundOffset = 0.03f;

    [Header("Components")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Animator animator;
    [SerializeField] private PoopMeterController poopMeter;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip eatSound;
    [SerializeField] private AudioClip poopSound;
    [SerializeField] private AudioClip barkSound;

    [SerializeField, Range(0f, 1f)]
    private float soundVolume = 1f;

    // Animator parameter hashes.
    private static readonly int IsWalking =
        Animator.StringToHash("IsWalking");

    private static readonly int IsRunning =
        Animator.StringToHash("IsRunning");

    private static readonly int IsEating =
        Animator.StringToHash("IsEating");

    private static readonly int IsJumping =
        Animator.StringToHash("IsJumping");

    private static readonly int Poop =
        Animator.StringToHash("Poop");

    // Eating variables.
    private FoodController foodController;
    private Coroutine eatingRoutine;

    // General movement variables.
    private float verticalVelocity;
    private float currentSpeed;

    // Jump variables.
    private bool isJumping;
    private Vector3 jumpDirection;
    private float jumpSpeed;

    // Pooping variables.
    private bool isPooping;
    private Coroutine poopRoutine;

    // Footstep variables.
    private float footstepTimer;
    
    private Vector3 startingPosition;
    private Quaternion startingRotation;

    private void Start()
    {
        startingPosition = transform.position;
        startingRotation = transform.rotation;
        
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (poopMeter == null)
        {
            poopMeter = FindObjectOfType<PoopMeterController>();
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (characterController == null)
        {
            Debug.LogError("CharacterController is missing!");
        }

        if (animator == null)
        {
            Debug.LogWarning("Dog Animator is missing!");
        }

        if (poopMeter == null)
        {
            Debug.LogWarning("Poop meter is missing!");
        }

        if (audioSource == null)
        {
            Debug.LogWarning("Dog AudioSource is missing!");
        }
    }

    private void Update()
    {
        // Ignore controls while the game is paused
        if (Time.timeScale == 0f)
        {
            return;
        }

        HandleMovement();
        DetectFood();
        HandlePooping();
        HandleBarking();
    }

    // --------------------------------------------------
    // MOVEMENT AND JUMPING
    // --------------------------------------------------

    private void HandleMovement()
    {
        if (characterController == null)
        {
            return;
        }

        bool grounded = characterController.isGrounded;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // --------------------------------------------------
        // POOPING MOVEMENT LOCK
        // --------------------------------------------------

        // The dog must remain completely still while pooping.
        if (isPooping)
        {
            currentSpeed = 0f;
            footstepTimer = 0f;

            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            else if (!grounded)
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            characterController.Move(
                Vector3.up * verticalVelocity * Time.deltaTime
            );

            UpdateMovementAnimations(false, false);

            return;
        }

        // --------------------------------------------------
        // JUMP MOVEMENT LOCK
        // --------------------------------------------------

        // While in the air, use the direction and speed
        // captured at takeoff. Ignore new movement input.
        if (isJumping)
        {
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 jumpVelocity =
                jumpDirection * jumpSpeed;

            jumpVelocity.y = verticalVelocity;

            characterController.Move(
                jumpVelocity * Time.deltaTime
            );

            // Check whether the dog has landed.
            if (characterController.isGrounded &&
                verticalVelocity <= 0f)
            {
                isJumping = false;
                verticalVelocity = -2f;
                jumpSpeed = 0f;
            }

            UpdateMovementAnimations(false, false);

            if (animator != null)
            {
                animator.SetBool(IsJumping, isJumping);
            }

            return;
        }

        // --------------------------------------------------
        // NORMAL GROUND MOVEMENT
        // --------------------------------------------------

        // Only rotate when the dog is on the ground.
        if (grounded)
        {
            transform.Rotate(
                Vector3.up,
                horizontal * turnSpeed * Time.deltaTime
            );
        }

        bool isMoving = Mathf.Abs(vertical) > 0.1f;

        bool running =
            isMoving &&
            Input.GetKey(KeyCode.LeftShift);

        float targetSpeed = 0f;

        if (isMoving)
        {
            targetSpeed = running ? runSpeed : walkSpeed;
        }

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime
        );

        // Keep the dog on the ground.
        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // --------------------------------------------------
        // JUMP INPUT
        // --------------------------------------------------

        if (grounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            // Capture the direction at takeoff.
            // Pressing movement keys in midair will not
            // change this direction.
            if (isMoving)
            {
                jumpDirection =
                    transform.forward * Mathf.Sign(vertical);

                jumpSpeed = Mathf.Max(
                    currentSpeed,
                    minimumJumpMoveSpeed
                );
            }
            else
            {
                // Jumping while standing still.
                jumpDirection = Vector3.zero;
                jumpSpeed = 0f;
            }

            isJumping = true;

            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

            // Start the animation immediately.
            if (animator != null)
            {
                animator.SetBool(IsWalking, false);
                animator.SetBool(IsRunning, false);
                animator.SetBool(IsJumping, true);
            }

            footstepTimer = 0f;

            PlaySound(jumpSound);
        }

        // --------------------------------------------------
        // APPLY MOVEMENT
        // --------------------------------------------------

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            transform.forward * vertical * currentSpeed;

        velocity.y = verticalVelocity;

        characterController.Move(
            velocity * Time.deltaTime
        );

        // Update movement animations.
        UpdateMovementAnimations(
            isMoving && !running,
            running
        );

        // Play walking and running sounds.
        HandleFootsteps(isMoving, running, grounded);
    }

    private void UpdateMovementAnimations(
        bool walking,
        bool running)
    {
        if (animator == null)
        {
            return;
        }

        animator.SetBool(IsWalking, walking);
        animator.SetBool(IsRunning, running);
    }

    // --------------------------------------------------
    // FOOTSTEP SOUNDS
    // --------------------------------------------------

    private void HandleFootsteps(
        bool isMoving,
        bool running,
        bool grounded)
    {
        if (!isMoving || !grounded || isJumping || isPooping)
        {
            footstepTimer = 0f;

            if (audioSource != null &&
                audioSource.isPlaying &&
                (audioSource.clip == walkSound || audioSource.clip == runSound))
            {
                audioSource.loop = false;
                audioSource.Stop();
            }

            return;
        }

        if (running)
        {
            // Only start the panting sound if it isn't already playing
            if (audioSource != null &&
                (audioSource.clip != runSound || !audioSource.isPlaying))
            {
                PlaySound(runSound, soundVolume, 0f, true);
            }

            footstepTimer = 0f;
            return;
        }

        // Switching from running to walking: stop the panting loop immediately
        if (audioSource != null &&
            audioSource.isPlaying &&
            audioSource.clip == runSound)
        {
            audioSource.loop = false;
            audioSource.Stop();
            footstepTimer = 0f;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            PlaySound(walkSound, walkVolume, walkStartTime, false);
            footstepTimer = walkStepInterval;
        }
    }

    // --------------------------------------------------
    // EATING
    // --------------------------------------------------

    private void DetectFood()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (eatingRoutine == null &&
                !isPooping &&
                !isJumping)
            {
                Vector3 detectionCenter =
                    transform.position + Vector3.up * 0.5f;

                Collider[] hits = Physics.OverlapSphere(
                    detectionCenter,
                    eatingDistance,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Collide
                );

                foreach (Collider hit in hits)
                {
                    FoodController food =
                        hit.GetComponentInParent<FoodController>();

                    if (food != null)
                    {
                        foodController = food;
                        foodController.setEating(true);

                        eatingRoutine =
                            StartCoroutine(BiteFood());

                        break;
                    }
                }

                if (eatingRoutine == null)
                {
                    Debug.Log("No food detected nearby!");
                }
            }
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            StopEating();
        }
    }

    private IEnumerator BiteFood()
    {
        if (animator != null)
        {
            animator.SetBool(IsEating, true);
        }

        while (Input.GetKey(KeyCode.E) &&
               foodController != null &&
               foodController.gameObject.activeInHierarchy)
        {
            // Stop if the dog walked away from the food
            float distance = Vector3.Distance(
                transform.position,
                foodController.transform.position
            );

            if (distance > eatingDistance + 0.5f)
            {
                break;
            }

            foodController.eatFood(biteSize);
            PlaySound(eatSound);

            yield return new WaitForSeconds(eatingInterval);
        }

        StopEating();
    }

    private void StopEating()
    {
        if (eatingRoutine != null)
        {
            StopCoroutine(eatingRoutine);
            eatingRoutine = null;
        }

        if (foodController != null)
        {
            foodController.setEating(false);
            foodController = null;
        }

        if (animator != null)
        {
            animator.SetBool(IsEating, false);
        }

        // Cut off the eating sound immediately when eating stops
        if (audioSource != null &&
            audioSource.isPlaying &&
            audioSource.clip == eatSound)
        {
            audioSource.Stop();
        }
    }

    // --------------------------------------------------
    // POOPING
    // --------------------------------------------------

    private void HandlePooping()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TryPoop();
        }
    }

    private void TryPoop()
    {
        if (isPooping || isJumping)
        {
            return;
        }

        if (poopMeter == null)
        {
            Debug.LogWarning("Poop meter is missing!");
            return;
        }

        if (normalPoopPrefab == null)
        {
            Debug.LogWarning("Normal poop prefab is missing!");
            return;
        }

        if (poopMeter.poopMeterValue < poopCost)
        {
            Debug.Log("Not enough food eaten to poop!");
            return;
        }

        bool isGolden =
            goldenPoopPrefab != null &&
            Random.value < goldenPoopChance;

        GameObject poopPrefab = isGolden
            ? goldenPoopPrefab
            : normalPoopPrefab;

        poopRoutine = StartCoroutine(
            PoopRoutine(poopPrefab, isGolden)
        );
    }

    private IEnumerator PoopRoutine(
        GameObject poopPrefab,
        bool isGolden)
    {
        isPooping = true;

        // Stop any ongoing eating.
        StopEating();

        // Immediately stop the dog's movement.
        currentSpeed = 0f;
        footstepTimer = 0f;

        // Reset movement animations.
        if (animator != null)
        {
            animator.SetBool(IsWalking, false);
            animator.SetBool(IsRunning, false);
            animator.SetBool(IsJumping, false);

            // Play the poop animation.
            animator.SetTrigger(Poop);
        }

        // Spend the food points.
        poopMeter.decrementMeter(poopCost);

        // Wait until the correct point in the animation.
        yield return new WaitForSeconds(poopSpawnDelay);

        SpawnPoop(poopPrefab, isGolden);

        // Play the poop sound when the poop appears.
        PlaySound(poopSound);

        Debug.Log(
            isGolden
                ? "Golden poop spawned!"
                : "Normal poop spawned!"
        );

        Debug.Log(
            "Remaining food points: " +
            poopMeter.poopMeterValue
        );

        // Keep the dog locked until the animation ends.
        float remainingTime = Mathf.Max(
            0f,
            poopActionDuration - poopSpawnDelay
        );

        yield return new WaitForSeconds(remainingTime);

        isPooping = false;
        poopRoutine = null;
    }

    private void SpawnPoop(GameObject poopPrefab, bool isGolden)
    {
        if (poopPrefab == null)
        {
            Debug.LogWarning("Poop prefab is missing!");
            return;
        }

        Vector3 spawnPosition;

        if (poopSpawnPoint != null)
        {
            spawnPosition = poopSpawnPoint.position;
        }
        else
        {
            spawnPosition =
                transform.position - transform.forward * 0.7f;
        }

        // Find the ground below the spawn point.
        Vector3 rayOrigin =
            spawnPosition + Vector3.up * 2f;

        RaycastHit hit;

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out hit,
            10f,
            groundLayers,
            QueryTriggerInteraction.Ignore))
        {
            spawnPosition =
                hit.point + Vector3.up * poopGroundOffset;
        }
        else
        {
            Debug.LogWarning(
                "Could not find ground below the poop spawn point!"
            );

            return;
        }

        Quaternion spawnRotation =
            Quaternion.Euler(poopRotationOffset);

        Instantiate(
            poopPrefab,
            spawnPosition,
            spawnRotation
        );

        // Score the poop based on what it landed near.
        PoopScorer scorer = FindObjectOfType<PoopScorer>();
        if (scorer != null)
        {
            scorer.scorePoop(spawnPosition, isGolden);
        }
        else
        {
            Debug.LogWarning("No PoopScorer in the scene, poop was not scored!");
        }
    }

    // --------------------------------------------------
    // BARKING
    // --------------------------------------------------

    private void HandleBarking()
    {
        if (Input.GetKeyDown(KeyCode.B) &&
            !isPooping)
        {
            PlaySound(barkSound);
        }
    }

    // --------------------------------------------------
    // AUDIO
    // --------------------------------------------------

    private void PlaySound(
        AudioClip clip,
        float volume = -1f,
        float startTime = 0f,
        bool loop = false)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.Stop();
            audioSource.loop = loop;
            audioSource.clip = clip;
            audioSource.volume = volume >= 0f ? volume : soundVolume;
            audioSource.time = Mathf.Clamp(startTime, 0f, Mathf.Max(0f, clip.length - 0.01f));
            audioSource.Play();
        }
    }

    // --------------------------------------------------
    // CLEANUP
    // --------------------------------------------------

    private void OnDisable()
    {
        StopEating();

        if (poopRoutine != null)
        {
            StopCoroutine(poopRoutine);
            poopRoutine = null;
        }

        isPooping = false;
    }

    public void Restart()
    {
        // Stop anything the dog was in the middle of
        StopEating();
        if (poopRoutine != null)
        {
            StopCoroutine(poopRoutine);
            poopRoutine = null;
        }
        isPooping = false;
        isJumping = false;
        currentSpeed = 0f;
        verticalVelocity = 0f;

        // A CharacterController keeps its own copy of the position and overwrites
        // transform.position on its next Move(), so turn it off while teleporting
        characterController.enabled = false;
        transform.SetPositionAndRotation(startingPosition, startingRotation);
        characterController.enabled = true;
    }
}
