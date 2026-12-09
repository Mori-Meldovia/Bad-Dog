
using UnityEngine;

public class FoodController : MonoBehaviour
{
    [Header("Food Settings")]
    [SerializeField] private float foodAmount = 10f;

    [SerializeField] private ParticleSystem crumbsEffect;

    [Header("Food Hover")]
    [SerializeField] private float hoverAmplitude = 0.04f;
    [SerializeField] private float hoverSpeed = 2.5f;
    [Tooltip("Degrees per second")]
    [SerializeField] private float rotateSpeed = 20f;

    [Header("Spawn Drop")]
    [SerializeField] private float dropHeight = 0.3f;
    [SerializeField] private float dropGravity = 9.8f;

    [Header("Audio")]
    [SerializeField] private AudioSource foodDisappearSound;
    private PoopMeterController poopController;
    private GameManager gameManager;

    private float startTime;
    private float initialY;

    private bool eating;

    private bool landed;
    private float fallSpeed;

    private ParticleSystem crumbs = null;

    private void Awake()
    {
        // The spawn point is where the food lands; start it up in the air.
        // Awake runs right on Instantiate, so the food never shows at the landing spot first.
        initialY = transform.position.y;
        transform.position += Vector3.up * dropHeight;
        landed = dropHeight <= 0f;
        fallSpeed = 0f;
    }

    private void Start()
    {
        poopController = FindObjectOfType<PoopMeterController>();
        gameManager = FindObjectOfType<GameManager>();

        if (poopController == null)
        {
            Debug.LogWarning(
                "Food could not find the poop meter!"
            );
        }

        startTime = Time.time;
        eating = false;
    }

    private void Update()
    {
        // Fall from the spawn height until reaching the landing point.
        if (!landed)
        {
            fallSpeed += dropGravity * Time.deltaTime;
            float y = transform.position.y - fallSpeed * Time.deltaTime;

            if (y <= initialY)
            {
                y = initialY;
                landed = true;
                // Start the hover from the landing height so there's no jump.
                startTime = Time.time;
            }

            transform.position = new Vector3(
                transform.position.x,
                y,
                transform.position.z
            );

            transform.Rotate(
                Vector3.up,
                rotateSpeed * Time.deltaTime
            );
            return;
        }

        // Hover and rotate while the dog is not eating.
        if (!eating)
        {
            float newY = initialY +
                Mathf.Sin((Time.time - startTime) * hoverSpeed)
                * hoverAmplitude;

            transform.position = new Vector3(
                transform.position.x,
                newY,
                transform.position.z
            );

            transform.Rotate(
                Vector3.up,
                rotateSpeed * Time.deltaTime
            );
        }
    }

    public void setEating(bool isEating)
    {
        eating = isEating;
    }

    public void eatFood(float amount)
    {
        if (amount <= 0f || foodAmount <= 0f)
        {
            gameManager.RemoveFood();
            foodDisappearSound.Play();
            Destroy(transform.gameObject, 0.1f);
        }

        if (crumbs == null)
        {
            crumbs = Instantiate(crumbsEffect, transform.position, Quaternion.identity);
        }

        // Only count the amount of food that actually remains.
        float amountEaten = Mathf.Min(amount, foodAmount);

        foodAmount -= amountEaten;
        
        crumbs.Play();

        // Add the actual food eaten to the poop meter.
        poopController.incrementMeter(amountEaten);

        Debug.Log("Food eaten: " + amountEaten);
        Debug.Log("Food remaining: " + foodAmount);
    }
}
