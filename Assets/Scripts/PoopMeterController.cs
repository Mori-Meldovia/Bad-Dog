using System;
using UnityEngine;

public class PoopMeterController : MonoBehaviour
{
    public float poopMeterValue = 0f;
    public float maxPoopMeterValue = 50f;

    private bool isFull = false;
    private UIManager uiManager;

    void Start()
    {
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
    }

    void Update()
    {
        if (poopMeterValue < maxPoopMeterValue)
        {
            isFull = false;
        }
        else
        {
            isFull = true;
        }
    }

    public bool IsFull()
    {
        return isFull;
    }

    public void incrementMeter(float amount)
    {
        poopMeterValue = Math.Min(poopMeterValue + amount, maxPoopMeterValue);
        if (isFull)
        {
            Debug.Log("Poop Meter is Full!");
        }

        Debug.Log("Poop meter: " + poopMeterValue);
        float percentage = poopMeterValue / maxPoopMeterValue * 100f;
        uiManager.setPoopMeter(percentage);
    }

    public void decrementMeter(float amount)
    {
        poopMeterValue -= amount;

        if (poopMeterValue < 0f)
        {
            poopMeterValue = 0f;
        }

        Debug.Log("Poop meter: " + poopMeterValue);
        float percentage = poopMeterValue / maxPoopMeterValue * 100f;
        uiManager.setPoopMeter(percentage);
    }

    public void ResetMeter()
    {
        poopMeterValue = 0f;
        uiManager.setPoopMeter(0f);
    }
}
