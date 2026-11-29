using UnityEngine;
using UnityEngine.Events;

public class JINITaskManager : MonoBehaviour
{
    [Header("Task Events")]
    public UnityEvent onTaskStarted;
    public UnityEvent onTaskCompleted;
    public UnityEvent onTaskCancelled;

    public bool IsTaskRunning { get; private set; }

    public void StartTask()
    {
        if (IsTaskRunning) return;

        IsTaskRunning = true;
        Debug.Log("JINI task started.");

        onTaskStarted?.Invoke();
    }

    public void CompleteTask()
    {
        if (!IsTaskRunning) return;

        IsTaskRunning = false;
        Debug.Log("JINI task completed.");

        onTaskCompleted?.Invoke();
    }

    public void CancelTask()
    {
        if (!IsTaskRunning) return;

        IsTaskRunning = false;
        Debug.Log("JINI task cancelled.");

        onTaskCancelled?.Invoke();
    }
}