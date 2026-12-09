using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [Tooltip("This UIDocument should display timer, score and PoopMeter")]
    [SerializeField] private UIDocument statsUIDocument;

    [SerializeField] private UIDocument pauseMenuDocument;
    [SerializeField] private UIDocument startMenuDocument;

    [SerializeField] private UIDocument endMenuDocument;

    private VisualElement poopMeter;
    private Label score;
    private Label time;

    private GameManager gameManager;
    private Button resumeButton;
    private Button restartButton;

    private Label bestScoreMenuText;
    private Label bestScoreGameText;
    private Button startMenuButton;
    private Button endMenuButton;
    private Label endMenuScoreText;

    // Start is called before the first frame update
    void Start()
    {
        poopMeter = statsUIDocument.rootVisualElement.Q<VisualElement>("Filling");
        score = statsUIDocument.rootVisualElement.Q<Label>("ScoreText");
        time = statsUIDocument.rootVisualElement.Q<Label>("TimeText");

        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        resumeButton = pauseMenuDocument.rootVisualElement.Q<Button>("Resume");
        restartButton = pauseMenuDocument.rootVisualElement.Q<Button>("Restart");
        resumeButton.clicked += gameManager.ResumeGame;
        restartButton.clicked += gameManager.RestartGame;

        bestScoreMenuText = startMenuDocument.rootVisualElement.Q<Label>("BestScoreText");
        bestScoreGameText = statsUIDocument.rootVisualElement.Q<Label>("BestScoreText");
        startMenuButton = startMenuDocument.rootVisualElement.Q<Button>("StartButton");
        startMenuButton.clicked += gameManager.StartGame;

        endMenuButton = endMenuDocument.rootVisualElement.Q<Button>("Restart");
        endMenuScoreText = endMenuDocument.rootVisualElement.Q<Label>("ScoreText");
        endMenuButton.clicked += gameManager.RestartGame;

        showPauseMenu(false);
        showStatsUI(false);
        showStartMenu(true);
        showEndMenu(false);

        score.text = "Score: 0";

        // Show the best score loaded from PlayerPrefs (ScoreManager.Awake has already run)
        if (ScoreManager.Instance != null)
        {
            updateBestScore(ScoreManager.Instance.highScore);
        }
    }

    // Hide the menu instead of deactivating its GameObject: re-enabling a
    // UIDocument rebuilds its UI, which would drop the Resume button's click handler
    public void showPauseMenu(bool visible)
    {
        pauseMenuDocument.rootVisualElement.style.display =
            visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void showStatsUI(bool visible)
    {
        statsUIDocument.rootVisualElement.style.display =
            visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void showStartMenu(bool visible)
    {
        startMenuDocument.rootVisualElement.style.display =
            visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void showEndMenu(bool visible)
    {
        endMenuDocument.rootVisualElement.style.display =
            visible ? DisplayStyle.Flex : DisplayStyle.None;
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void setPoopMeter(float percentage)
    {
        poopMeter.style.height = Length.Percent(percentage);
    }

    public void setScore(int amount)
    {
        score.text = "Score: " + amount;
        endMenuScoreText.text = "Your Score: " + amount;
    }

    public void setTime(float elapsedTime)
    {
        if (time != null)
        {
            string formattedTime = TimeSpan.FromSeconds(elapsedTime).ToString(@"mm\:ss");
            time.text = formattedTime;
        }
    }

    public void updateBestScore(float bestScore)
    {
        bestScoreGameText.text = "Best Score: " + bestScore;
        bestScoreMenuText.text = "Best Score: " + bestScore;
    }

    public void ShowEndScreen()
    {
        showStatsUI(false);
        showEndMenu(true);
    }
}
