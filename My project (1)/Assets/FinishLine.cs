using UnityEngine;
using Unity.Netcode;

public class FinishLine : MonoBehaviour
{
    private bool raceEnded = false;

    private void OnTriggerEnter(Collider other)
    {
        // ✅ Only the SERVER should decide the winner
        if (!NetworkManager.Singleton.IsServer) return;

        if (raceEnded) return;

        if (!other.CompareTag("Player")) return;

        raceEnded = true;

        GameManager.Instance.PlayerFinished(other.name);
    }
}
