
using UnityEngine;

public class FoodController : MonoBehaviour
{
    [Header("Food Settings")]
    [SerializeField] private float foodAmount = 10f;

    [SerializeField] private ParticleSystem crumbsEffect;

    [Header("Food Hover")]
    [SerializeField] private float hoverAmplitude = 0.02f;
    [SerializeField] private float hoverSpeed = 1.5f;
    [SerializeField] private float rotateSpeed = 0.04f;

    [Header("Audio")]
    [SerializeField] private AudioSource foodDisappearSound;
    private PoopMeterController poopController;
    private GameManager gameManager;

    private float startTime;
    private float initialY;

    private bool eating;
    private bool foodFinished;

    private ParticleSystem crumbs = null;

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
        initialY = transform.position.y;
    }

    private void Update()
    {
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
                rotateSpeed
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
            foodFinished = true;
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
