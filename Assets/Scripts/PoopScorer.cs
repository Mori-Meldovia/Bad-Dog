using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Scores a poop based on the park objects near where it landed
public class PoopScorer : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float scoreRadius = 2.5f;

    [Header("Fallback (no object nearby)")]
    [SerializeField] private int grassPoints = 1;
    [SerializeField] private string[] grassMessages =
    {
        "That's one way to mark your territory.",
        "The grass will recover. Probably."
    };

    [Header("Golden Poop")]
    [SerializeField] private int goldenMultiplier = 2;

    [Header("References")]
    [SerializeField] private MessagePopup messagePopup;

    [Header("Testing (Context menu: Test Score)")]
    [SerializeField] private Transform testPoopPoint;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip goldenSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;
    
    public void scorePoop(Vector3 poopPosition, bool isGolden)
    {
        // Find every scoring object near the poop and keep the most disruptive one
        Collider[] hits = Physics.OverlapSphere(poopPosition, scoreRadius, ~0, QueryTriggerInteraction.Collide);
        ScoringObject best = null;
        foreach (Collider hit in hits)
        {
            ScoringObject candidate = hit.GetComponentInParent<ScoringObject>();
            if (candidate != null && (best == null || candidate.Points > best.Points))
            {
                best = candidate;
            }
        }

        int points = best != null ? best.Points : grassPoints;
        string message = best != null ? best.getRandomMessage() : null;
        if (message == null && grassMessages.Length > 0)
        {
            message = grassMessages[Random.Range(0, grassMessages.Length)];
        }

        if (isGolden)
        {
            points *= goldenMultiplier;
        }

        ScoreManager.Instance.addPoints(points);
        AudioClip clip = (isGolden && goldenSound != null) ? goldenSound : scoreSound;
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, soundVolume);
        }
        
        if (messagePopup != null && message != null)
        {
            messagePopup.show(message, isGolden);
        }
        Debug.Log("Poop scored: " + points + " near " + (best != null ? best.DisplayName : "grass"));
    }
    
    [ContextMenu("Test Score")]
    private void testScore()
    {
        if (testPoopPoint != null)
        {
            scorePoop(testPoopPoint.position, false);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(testPoopPoint != null ? testPoopPoint.position : transform.position, scoreRadius);
    }
}
