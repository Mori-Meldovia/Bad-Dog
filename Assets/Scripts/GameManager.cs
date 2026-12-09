using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Food Spawning")]
    [SerializeField] private float foodSpawnInterval = 3f;
    [Tooltip("food will respawn if total goes below this number")]
    [SerializeField] private int maxFoodSpawned;
    [Tooltip("this number of food will spawn at the beginning of the game")]
    [SerializeField] private int initialFoodAmount;

    public float timeElapsed;
    public bool gameRunning;
    public bool gamePaused;

    private FoodManager foodManager;
    private UIManager uiManager;
    private PoopMeterController poopMeterController;
    
    // Food Spawning
    private bool foodSpawning = true;
    public int currentFoodCount;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = false;
        gamePaused = false;
        foodSpawning = false;
        Time.timeScale = 0f;
        foodManager = GameObject.FindGameObjectWithTag("FoodManager").GetComponent<FoodManager>();
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        poopMeterController = GameObject.FindGameObjectWithTag("PoopMeter").GetComponent<PoopMeterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameRunning && !gamePaused)
            {
                PauseGame();
            }
            else if (gameRunning && gamePaused)
            {
                ResumeGame();
            }
        }

        if (currentFoodCount < maxFoodSpawned)
        {
            foodSpawning = true;
        }
        else
        {
            foodSpawning = false;
        }
    }
    public void StartGame()
    {
        // Ignore extra Start clicks/submits while a round is already going,
        // otherwise each one adds another timer loop
        if (gameRunning || gamePaused)
        {
            return;
        }

        gameRunning = true;
        gamePaused = false;
        foodSpawning = false;
        Time.timeScale = 1f;
        uiManager.setTime(0);
        // Make sure no loops from a previous round are still alive
        StopAllCoroutines();
        StartCoroutine(SpawnFood());
        StartCoroutine(IncrementTime());
        
        foodManager.SpawnFood(initialFoodAmount);
        currentFoodCount = initialFoodAmount;
        
        uiManager.showStartMenu(false);
        uiManager.showStatsUI(true);
    }

    public void PauseGame()
    {
        gamePaused = true;
        uiManager.showPauseMenu(true);
        gameRunning = false;
        foodSpawning = false;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        gamePaused = false;
        uiManager.showPauseMenu(false);
        gameRunning = true;
        Time.timeScale = 1f;
        Debug.Log("Resume Pressed");
    }

    public void RestartGame()
    {
        uiManager.showPauseMenu(false);
        uiManager.showStatsUI(false);
        uiManager.showEndMenu(false);
        uiManager.showStartMenu(true);
        Time.timeScale = 0f;
        gameRunning = false;
        gamePaused = false;

        // Stop this round's timer and food loops so StartGame doesn't stack new ones on top
        StopAllCoroutines();
        timeElapsed = 0;
        uiManager.setTime(0);
        // Resets the stored score too, not just the label
        ScoreManager.Instance.resetScore();
        poopMeterController.ResetMeter();

        GameObject[] foods = GameObject.FindGameObjectsWithTag("Food");
        GameObject[] poops = GameObject.FindGameObjectsWithTag("Poop");
        foreach (GameObject food in foods)
        {
            Destroy(food);
        }

        currentFoodCount = 0;

        foreach (GameObject poop in poops)
        {
            Destroy(poop);
        }
        OwnerController owner = GameObject.FindGameObjectWithTag("Owner").GetComponent<OwnerController>();
        if (owner != null)
        {
            Debug.Log("Owner Controller Found and Restarted");
        }
        owner.Restart();
        DogController dog = GameObject.FindGameObjectWithTag("Player").GetComponent<DogController>();
        dog.Restart();
    }

    public void EndGame()
    {
        // The swipe event can fire more than once; only end a round that's actually running
        if (!gameRunning)
        {
            return;
        }

        StopAllCoroutines();
        // Saves the best score to disk
        ScoreManager.Instance.endRound();
        Time.timeScale = 0f;
        uiManager.showPauseMenu(false);
        uiManager.showStatsUI(false);
        uiManager.showEndMenu(true);
        gameRunning = false;
        gamePaused = false;
    }

    IEnumerator SpawnFood()
    {
        // EndGame/RestartGame stop this coroutine with StopAllCoroutines.
        while (true)
        {
            yield return new WaitForSeconds(foodSpawnInterval);
            if (foodSpawning)
            {
                currentFoodCount += 1;
                foodManager.SpawnFood();
            }
        }
    }

    IEnumerator IncrementTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            timeElapsed += 1;
            uiManager.setTime(timeElapsed);
        }
    }

    public void RemoveFood()
    {
        currentFoodCount -= 1;
    }
}
