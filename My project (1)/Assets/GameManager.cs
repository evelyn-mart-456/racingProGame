using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

     public override void OnNetworkSpawn()
     {
    if (IsServer)
    {
        Instance = this;
    }

    raceStarted.OnValueChanged += OnRaceStartedChanged;

    if (IsServer)
    {
        StartCoroutine(StartCountdown());
    }
}

    public static event System.Action OnRaceStart;
    public static event System.Action<string> OnRaceEnd;

    public int totalLaps = 3;

    public NetworkVariable<bool> raceStarted = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public UIManager uiManager;

    private void Awake()
    {
        // ✅ Safe singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        // ✅ Clean up event to avoid memory issues
        raceStarted.OnValueChanged -= OnRaceStartedChanged;
    }

    private void OnRaceStartedChanged(bool oldValue, bool newValue)
    {
        if (newValue)
        {
            Debug.Log("Race Started!");
            OnRaceStart?.Invoke();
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

        raceStarted.Value = true;
    }

    // ✅ Only server decides winner
    public void PlayerFinished(string playerName)
    {
        if (!IsServer) return;

        if (!raceStarted.Value) return;

        raceStarted.Value = false;

        Debug.Log(playerName + " WINS!");

        EndRaceClientRpc(playerName);
    }

    // ✅ Send winner to ALL clients
    [ClientRpc]
    private void EndRaceClientRpc(string winner)
    {
        OnRaceEnd?.Invoke(winner);
    }

    // ✅ Call this from ANY client
    public void TriggerGameOver()
    {
        if (IsServer)
        {
            GameOverClientRpc();
        }
        else
        {
            GameOverServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void GameOverServerRpc()
    {
        GameOverClientRpc();
    }

    [ClientRpc]
    private void GameOverClientRpc()
    {
        Debug.Log("Game Over triggered");

        if (uiManager != null)
        {
            uiManager.winText.gameObject.SetActive(true);
            uiManager.winText.text = "GAME OVER";
        }

        Time.timeScale = 0f;
    }
}