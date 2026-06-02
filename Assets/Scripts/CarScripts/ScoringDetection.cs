using UnityEngine;
using System.Collections;
using TMPro;
using Unity.Hierarchy;
using Unity.VisualScripting;

public class ScoringDetection : MonoBehaviour
{
    [Header("References")]
    public SimpleAutomaticCarController playerController;
    public TextMeshProUGUI scoreText;
    public string collisionString;

    [Header("Score")]
    public int score = 0;
    public float timeBetweenScoreCheck;

    //Internal
    float nextScoreTime = 0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(collisionString) && Time.fixedTime >= nextScoreTime)
        {
            score++;
            scoreText.text = $"Score: {score.ToString()}";
            if(score > PlayerPrefs.GetFloat("score"))
            {
                PlayerPrefs.SetFloat("score", score);
                PlayerPrefs.Save();
            }
            nextScoreTime = Time.time + timeBetweenScoreCheck;
        }
    }
}
