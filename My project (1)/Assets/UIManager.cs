using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class UIManager : MonoBehaviour
{

public TMP_Text countdownText;
public TMP_Text lapText;
public TMP_Text winText;
    void Start()
    {
        winText.gameObject.SetActive(false);
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        countdownText.text = "3";
        yield return new WaitForSeconds(1);

        countdownText.text = "2";
        yield return new WaitForSeconds(1);

        countdownText.text = "1";
        yield return new WaitForSeconds(1);

        countdownText.text = "GO!";
        GameManager.Instance.raceStarted = true;

        yield return new WaitForSeconds(1);
        countdownText.gameObject.SetActive(false);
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
}