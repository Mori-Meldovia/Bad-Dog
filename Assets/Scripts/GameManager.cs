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

    private FoodManager foodManager;
    private UIManager uiManager;
    private GameObject pauseMenu;
    private bool foodSpawning = true;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        foodManager = GameObject.FindGameObjectWithTag("FoodManager").GetComponent<FoodManager>();
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        pauseMenu = GameObject.FindGameObjectWithTag("PauseMenu");
        pauseMenu.SetActive(false);
        StartCoroutine(SpawnFood());
        StartCoroutine(IncrementTime());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gameRunning)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        gameRunning = false;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        gameRunning = true;
        Debug.Log("Resume Pressed");
        Time.timeScale = 1f;
    }

    IEnumerator SpawnFood()
    {
        while (gameRunning && foodSpawning)
        {
            foodManager.SpawnFood();
            yield return new WaitForSeconds(foodSpawnInterval);
        }
    }

    IEnumerator IncrementTime()
    {
        while (gameRunning)
        {
            yield return new WaitForSeconds(1f);
            timeElapsed += 1;
            uiManager.setTime(timeElapsed);
        }
    }
}
