using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public Text timerText;
    private ResizeLamp lamp;
    private float timer;

    private void Awake()
    {
        // Initialize lamp object and lamp time in seconds for timer
        lamp = GameObject.Find("Player").GetComponent<ResizeLamp>();
        timer = Mathf.Max(lamp.timeLeft, 0);        
    }
    void Start() {
        // Scheduled update in one second period for timer 
        InvokeRepeating("UpdateTimer", 0.0f, 1.0f);
    }

    void UpdateTimer(){
        // Time in seconds update for timer
        timer = Mathf.Max(lamp.timeLeft, 0);
        // Seconds count convertion to string in format of minutes:seconds for UI
        string minutes = Mathf.Floor(timer / 60).ToString("00");
        string seconds = (timer % 60).ToString("00");

        timerText.text = minutes + ":" + seconds;
    }
}
