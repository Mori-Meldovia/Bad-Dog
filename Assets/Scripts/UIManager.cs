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

    private VisualElement poopMeter;
    private Label score;
    private Label time;
    
    private GameManager gameManager;
    private Button resumeButton;
    
    // Start is called before the first frame update
    void Start()
    {
        poopMeter = statsUIDocument.rootVisualElement.Q<VisualElement>("Filling");
        score = statsUIDocument.rootVisualElement.Q<Label>("ScoreText");
        time = statsUIDocument.rootVisualElement.Q<Label>("TimeText");
        
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        resumeButton = pauseMenuDocument.rootVisualElement.Q<Button>("Resume");
        resumeButton.clicked += gameManager.ResumeGame;

        score.text = "Score: 0";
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
        score.text = "Score: " + amount.ToString();
    }
    
    public void setTime(float elapsedTime)
    {
        if (time != null)
        {
            string formattedTime = TimeSpan.FromSeconds(elapsedTime).ToString(@"mm\:ss");
            time.text = formattedTime;
        }
    }
}
