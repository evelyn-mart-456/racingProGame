using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public int totalLaps = 3;
    public bool raceStarted = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            StartCoroutine(StartCountdown());
        }
    }

    IEnumerator StartCountdown()
    {
        Debug.Log("3");
        yield return new WaitForSeconds(1);

        Debug.Log("2");
        yield return new WaitForSeconds(1);

        Debug.Log("1");
        yield return new WaitForSeconds(1);

        Debug.Log("GO!");
        raceStarted = true;
    }

    public void PlayerFinished(string playerName)
    {
        if (!raceStarted) return;

        raceStarted = false;
        Debug.Log(playerName + " WINS!");
    }
}
