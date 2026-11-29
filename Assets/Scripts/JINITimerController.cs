using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class JINITimerController : MonoBehaviour
{
    [Header("Timer Display")]
    public Text timerText;

    private Coroutine timerRoutine;
    private bool isRunning;

    public void StartTimer(float duration)
    {
        StopTimer();
        timerRoutine = StartCoroutine(Countdown(duration));
    }

    private IEnumerator Countdown(float duration)
    {
        isRunning = true;
        float remaining = duration;

        while (remaining > 0f)
        {
            int seconds = Mathf.CeilToInt(remaining);

            if (timerText != null)
                timerText.text = string.Format(
                    "{0:00}:{1:00}",
                    seconds / 60,
                    seconds % 60
                );

            remaining -= Time.deltaTime;
            yield return null;
        }

        if (timerText != null)
            timerText.text = "00:00";

        isRunning = false;
        timerRoutine = null;

        Debug.Log("JINI task timer completed.");
    }

    public void StopTimer()
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = null;
        isRunning = false;
    }

    public bool IsRunning()
    {
        return isRunning;
    }
}