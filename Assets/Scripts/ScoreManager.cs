using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Holds current round score and the saved high score
public class ScoreManager : MonoBehaviour
{
    private const string HighScoreKey = "BadDogHighScore";

    public static ScoreManager Instance { get; private set; }

    public int currentScore { get; private set; }
    public int highScore { get; private set; }

    // Fires whenever the current score or high score changes
    public event Action<int, int> OnScoreChanged;

    private UIManager uiManager;

    // True once this round's score has beaten the previous best
    private bool newHighScoreThisRound;

    void Awake()
    {
        Instance = this;
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        currentScore = 0;
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
    }

    public void addPoints(int amount)
    {
        currentScore += amount;
        uiManager.setScore(currentScore);
        if (currentScore > highScore)
        {
            highScore = currentScore;
            newHighScoreThisRound = true;
            uiManager.updateBestScore(highScore);
            // Store it right away so it isn't lost if the round never "ends"
            PlayerPrefs.SetInt(HighScoreKey, highScore);
        }
        OnScoreChanged?.Invoke(currentScore, highScore);
    }

    // Call when owner catches dog
    // Returns true if the player set a new high score this round
    public bool endRound()
    {
        PlayerPrefs.Save();
        OnScoreChanged?.Invoke(currentScore, highScore);
        return newHighScoreThisRound;
    }

    // Call at the start of a new round, high score is kept
    public void resetScore()
    {
        PlayerPrefs.Save();
        currentScore = 0;
        newHighScoreThisRound = false;
        uiManager.setScore(currentScore);
        OnScoreChanged?.Invoke(currentScore, highScore);
    }

    // Write to disk when the game closes (also when you stop Play mode in the Editor)
    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
