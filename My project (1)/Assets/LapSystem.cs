
using UnityEngine;
using Unity.Netcode;

public class LapSystem : NetworkBehaviour
{
    public int currentLap = 0;
    public int requiredCheckpoints = 3;

    private int checkpointCount = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsOwner) return;

        // CHECKPOINT
        if (other.CompareTag("Checkpoint"))
        {
            checkpointCount++;
            Debug.Log("Checkpoint hit: " + checkpointCount);
        }

        // FINISH LINE
        if (other.CompareTag("Finish"))
        {
            if (checkpointCount >= requiredCheckpoints)
            {
                checkpointCount = 0;
                currentLap++;

                Debug.Log("Lap: " + currentLap);

                if (GameManager.Instance != null &&
                    currentLap >= GameManager.Instance.totalLaps)
                {
                    GameManager.Instance.PlayerFinished(OwnerClientId.ToString());
                }
            }
            else
            {
                Debug.Log("You missed checkpoints!");
            }
        }
    }
}