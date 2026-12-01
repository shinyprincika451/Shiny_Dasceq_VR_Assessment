using System;
using System.Collections;
using UnityEngine;

/// <summary>Elapsed-time clock. Raises <see cref="SecondChanged"/> only when the displayed second changes.</summary>
public class PuzzleTimer : MonoBehaviour
{
    // Cached, so a running timer allocates nothing.
    private static readonly WaitForSeconds Tick = new WaitForSeconds(0.1f);

    public event Action<int> SecondChanged;

    private Coroutine routine;
    private float startTime;
    private float stoppedElapsed;
    private int lastSecond;

    public bool IsRunning => routine != null;
    public float Elapsed => IsRunning ? Time.time - startTime : stoppedElapsed;
    public int ElapsedSeconds => Mathf.FloorToInt(Elapsed);

    /// <summary>Starts or resumes the timer. Does nothing when it is already running.</summary>
    public void StartTimer()
    {
        if (IsRunning)
            return;

        startTime = Time.time - stoppedElapsed;
        routine = StartCoroutine(Run());
    }

    public void StopTimer()
    {
        if (!IsRunning)
            return;

        stoppedElapsed = Elapsed;
        StopCoroutine(routine);
        routine = null;
        NotifyIfChanged();
    }

    public void ResetTimer()
    {
        if (IsRunning)
        {
            StopCoroutine(routine);
            routine = null;
        }

        stoppedElapsed = 0f;
        NotifyIfChanged();
    }

    private IEnumerator Run()
    {
        while (true)
        {
            yield return Tick;
            NotifyIfChanged();
        }
    }

    private void NotifyIfChanged()
    {
        int second = ElapsedSeconds;
        if (second == lastSecond)
            return;

        lastSecond = second;
        SecondChanged?.Invoke(second);
    }
}
