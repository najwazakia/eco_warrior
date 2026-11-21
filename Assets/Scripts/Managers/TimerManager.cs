using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public float timeRemaining = 300f; // 300 detik = 5 menit sesuai GDD[cite: 9]
    public bool isTimerRunning = false;

    private void Start()
    {
        isTimerRunning = true;
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
        }
        else
        {
            timeRemaining = 0;
            isTimerRunning = false;
            GameManager.Instance.TriggerTimeUp();
        }
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}