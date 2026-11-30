
using UnityEngine;
using TMPro;
using System;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text finishText;

    private float time = 0f;
    private bool timerRunning = true;

    void Start()
    {
        finishText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (timerRunning)
        {
            time += Time.deltaTime;

            TimeSpan timeSpan = TimeSpan.FromSeconds(time);

            timerText.text = timeSpan.ToString(@"hh\:mm\:ss");
        }
    }

    public void FinishGame()
    {
        timerRunning = false;

        TimeSpan timeSpan = TimeSpan.FromSeconds(time);

        finishText.gameObject.SetActive(true);

        finishText.text = "FINISH!\nDin tid: " +
                          timeSpan.ToString(@"hh\:mm\:ss");
    }
}
