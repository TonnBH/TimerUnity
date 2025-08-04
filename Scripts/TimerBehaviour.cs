using TMPro;
using UnityEngine;

public class TimerBehaviour : MonoBehaviour
{
    public TMP_Text timerMinutes;
    public TMP_Text timerSecond;
    public TMP_Text timerHundred;

    float startTime;
    float stopTime;
    float timerTime;

    bool isRunning;
    bool isReset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TimerReset();
    }

    public void TimerStart()
    {
        if (!isRunning)
        {
            Debug.Log("Timer started called");
            isRunning = true;
            startTime = Time.time;

            if (isReset)
            {                
                timerMinutes.text = timerSecond.text = timerHundred.text = "00";
                isReset = false;
                stopTime = 0f; // Reset stopTime when starting the timer
            }           
        }
    }

    public void TimerStop()
    {
        if (isRunning)
        {
            Debug.Log("Timer stopped called");
            isRunning = false;
            stopTime =timerTime;
        }
    }
    public void TimerReset()
    {
        Debug.Log("Timer reset called");       
        timerMinutes.text = timerSecond.text = timerHundred.text = "00";
        isReset = true;
    }


    // Update is called once per frame
    void Update()
    {
        timerTime = stopTime + (Time.time - startTime);

        int minutes = (int)(timerTime / 60);
        int seconds = (int)(timerTime % 60);
        int hundreds = (int)(Mathf.Floor((timerTime - (seconds + minutes * 60)) * 100));

        if (isRunning)
        {
            timerMinutes.text =(minutes < 10) ? "0" + minutes : minutes.ToString();
            timerSecond.text =(seconds < 10) ? "0" + seconds : seconds.ToString();
            timerHundred.text = (hundreds < 10) ? "0" + hundreds : hundreds.ToString();
        }
    }
        
}
