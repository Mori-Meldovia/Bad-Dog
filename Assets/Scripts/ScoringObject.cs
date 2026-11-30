using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on every park prefab
public class ScoringObject : MonoBehaviour
{
    [Header("Scoring")]
    [SerializeField] private string displayName = "Park object";
    [SerializeField] private int points = 10;

    [Header("Funny Messages")]
    [SerializeField] private string[] messages;

    public string DisplayName => displayName;
    public int Points => points;
    
    // Returns a random message for this object, or null if none are set
    public string getRandomMessage()
    {
        if (messages == null || messages.Length == 0)
        {
            return null;
        }
        return messages[Random.Range(0, messages.Length)];
    }
}
