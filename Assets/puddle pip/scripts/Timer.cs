using UnityEngine;
using TMPro;
using System;

public class Timer : MonoBehaviour
{
    public SetUpSummary summary;
    public TMP_Text timeText;
    
    bool timerActive = false;
    float currentTime;

    void Start()
    {
        currentTime = 0;
        //TO ADD: when loading, need to grab your save time and put it here
    }

    void Update() { if (timerActive) { currentTime += Time.deltaTime; }}

    public void startTimer() { timerActive = true; }
    public void stopTimer()  { timerActive = false; }
    public void resetTimer() { currentTime = 0; }

    public void setTimeText()
    {
        TimeSpan rawTime = TimeSpan.FromSeconds(currentTime);
        
        string min = "";
        // if (rawTime.Minutes < 10) { min = "0"; }
        min += rawTime.Minutes.ToString();

        string sec = "";
        if (rawTime.Seconds < 10) { sec = "0"; }
        sec += rawTime.Seconds.ToString();

        string time = min+":"+sec;
        summary.setTime(time);
    }
}
