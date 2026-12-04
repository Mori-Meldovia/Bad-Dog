using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Food Spawning")]
    [SerializeField] private float foodSpawnInterval = 3f;

    public float timeElapsed;
    public bool gameRunning;

    private FoodManager foodManager;
    private UIManager uiManager;
    private bool foodSpawning = true;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        foodManager = GameObject.FindGameObjectWithTag("FoodManager").GetComponent<FoodManager>();
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        StartCoroutine(SpawnFood());
        StartCoroutine(IncrementTime());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PauseGame()
    {
        gameRunning = false;
    }

    public void ResumeGame()
    {
        gameRunning = true;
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
            timeElapsed += 1;
            uiManager.setTime(timeElapsed);
            yield return new WaitForSeconds(1f);
        }
    }
}
