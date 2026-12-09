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
            uiManager.updateBestScore(highScore);
        }
        OnScoreChanged?.Invoke(currentScore, highScore);
    }
    
    // Call when owner catches dog
    // Returns true if the player set a new high score
    public bool endRound()
    {
        bool isNewHighScore = currentScore > highScore;
        if (isNewHighScore)
        {
            highScore = currentScore;
            uiManager.updateBestScore(highScore);
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }
        OnScoreChanged?.Invoke(currentScore, highScore);
        return isNewHighScore;
    }
    
    // Call at the start of a new round, high score is kept
    public void resetScore()
    {
        currentScore = 0;
        OnScoreChanged?.Invoke(currentScore, highScore);
    }
}
