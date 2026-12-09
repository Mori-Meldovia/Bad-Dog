using System;
using UnityEngine;

public class PoopMeterController : MonoBehaviour
{
    public float poopMeterValue = 0f;
    public float maxPoopMeterValue = 50f;

    private UIManager uiManager;

    void Start()
    {
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
    }

    public void incrementMeter(float amount)
    {
        if (poopMeterValue < maxPoopMeterValue)
        {
            poopMeterValue = Math.Min(poopMeterValue + amount, maxPoopMeterValue);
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
