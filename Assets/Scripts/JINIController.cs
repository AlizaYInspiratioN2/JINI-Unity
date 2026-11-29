using UnityEngine;
using System.Collections;

public class JINIController : MonoBehaviour
{
    [Header("JINI Components")]
    public Animator genieAnimator;
    public AudioSource voiceAudio;
    public AudioSource magicAudio;

    [Header("Task Timer")]
    public float taskDuration = 60f;

    private Coroutine timerRoutine;

    public void SummonJINI()
    {
        genieAnimator?.SetTrigger("Summon");
        magicAudio?.Play();
    }

    public void StartFlight()
    {
        genieAnimator?.SetTrigger("Fly");
    }

    public void LandJINI()
    {
        genieAnimator?.SetTrigger("Land");
    }

    public void StartTaskTimer()
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);

        timerRoutine = StartCoroutine(TaskCountdown());
    }

    private IEnumerator TaskCountdown()
    {
        float remaining = taskDuration;

        while (remaining > 0)
        {
            Debug.Log("JINI task time: " + remaining);
            remaining -= Time.deltaTime;
            yield return null;
        }

        Debug.Log("JINI task timer completed.");
        genieAnimator?.SetTrigger("Land");
        timerRoutine = null;
    }

    public void StopTaskTimer()
    {
        if (timerRoutine != null)
        {
            StopCoroutine(timerRoutine);
            timerRoutine = null;
        }
    }
}