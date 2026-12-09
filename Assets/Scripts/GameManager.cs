using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Food Spawning")]
    [SerializeField] private float foodSpawnInterval = 3f;

    public float timeElapsed;
    public bool gameRunning;
    public bool gamePaused;

    private FoodManager foodManager;
    private UIManager uiManager;
    private bool foodSpawning = true;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = false;
        gamePaused = false;
        Time.timeScale = 0f;
        foodManager = GameObject.FindGameObjectWithTag("FoodManager").GetComponent<FoodManager>();
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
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
        Time.timeScale = 1f;
        // Make sure no loops from a previous round are still alive
        StopAllCoroutines();
        uiManager.setTime(timeElapsed);
        StartCoroutine(SpawnFood());
        StartCoroutine(IncrementTime());
        uiManager.showStartMenu(false);
        uiManager.showStatsUI(true);
    }

    public void PauseGame()
    {
        gamePaused = true;
        uiManager.showPauseMenu(true);
        gameRunning = false;
        // Freezes physics, animations, Time.deltaTime and WaitForSeconds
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
        uiManager.setPoopMeter(0f);

        GameObject[] foods = GameObject.FindGameObjectsWithTag("Food");
        GameObject[] poops = GameObject.FindGameObjectsWithTag("Poop");
        foreach (GameObject food in foods)
        {
            Destroy(food);
        }

        foreach (GameObject poop in poops)
        {
            Destroy(poop);
        }
    }

    IEnumerator SpawnFood()
    {
        // WaitForSeconds stops counting while timeScale is 0, so these loops
        // just wait out the pause instead of exiting
        while (foodSpawning)
        {
            foodManager.SpawnFood(); 
            yield return new WaitForSeconds(foodSpawnInterval);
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
}
