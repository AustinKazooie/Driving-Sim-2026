using UnityEngine;

public class RacingManager : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public TimeManager timeManager;
    public BoxCollider hitBox;

    [Header("Checkpoints")]
    public BoxCollider[] checkpoints;
    public bool[] hitCheckpoints;
    public int laps;

    [Header("Race")]
    public int lapsToFinish = 3;

    void Start()
    {
        hitCheckpoints = new bool[checkpoints.Length];
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RacingCheckpoint"))
        {
            for (int i = 0; i < checkpoints.Length; i++)
            {
                if (other == checkpoints[i])
                {
                    hitCheckpoints[i] = true;

                    Debug.Log($"Checkpoint {i} hit!");

                    if (i == 0 && AllCheckpointsHit())
                    {
                        laps++;

                        Debug.Log($"Lap {laps} completed!");

                        // Finished race
                        if (laps >= lapsToFinish)
                        {
                            timeManager.FinishRace();
                            return;
                        }

                        // Reset checkpoints
                        for (int j = 0; j < hitCheckpoints.Length; j++)
                        {
                            hitCheckpoints[j] = false;
                        }

                        hitCheckpoints[0] = true;
                    }

                    break;
                }
            }
        }
    }

    bool AllCheckpointsHit()
    {
        for (int i = 1; i < hitCheckpoints.Length; i++)
        {
            if (!hitCheckpoints[i])
                return false;
        }

        return true;
    }
}