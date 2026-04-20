using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public TMP_Text countdownText;
    public TMP_Text lapText;
    public TMP_Text winText;

    void Start()
    {
        winText.gameObject.SetActive(false);
    }

    public void UpdateLap(int lap, int totalLaps)
    {
        lapText.text = "Lap: " + lap + "/" + totalLaps;
    }

    public void ShowWin(string player)
    {
        winText.gameObject.SetActive(true);
        winText.text = player + " WINS!";
    }

    void OnEnable()
{
    GameManager.OnRaceStart += HandleRaceStart;
}

void OnDisable()
{
    GameManager.OnRaceStart -= HandleRaceStart;
}

void HandleRaceStart()
{
    StartCoroutine(ShowGO());
}

IEnumerator ShowGO()
{
    countdownText.text = "GO!";
    yield return new WaitForSeconds(1);
    countdownText.gameObject.SetActive(false);
}
}