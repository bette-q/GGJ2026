using System;
using System.Collections.Generic;
using UnityEngine;

public class Timer
{
    public string Name;
    public float Duration;
    public int Repeat;
    public bool IgnoreTimeScale;
    public Action<float> Callback;

    private float elapsed;
    private int invoked;
    private bool paused;
    private bool stopped;

    public bool IsPaused => paused;
    public bool IsStopped => stopped;

    public Timer(string timerName, float duration, int repeat, bool ignoreTimeScale, Action<float> callback)
    {
        Name = timerName;
        Duration = duration;
        Repeat = repeat;
        IgnoreTimeScale = ignoreTimeScale;
        Callback = callback;
        elapsed = 0f;
        invoked = 0;
        paused = false;
        stopped = false;
    }

    public void Update(float deltaTime)
    {
        if (paused || stopped) return;
        elapsed += deltaTime;

        while (elapsed >= Duration)
        {
            Callback?.Invoke(deltaTime);
            invoked++;
            elapsed -= Duration;

            if (Repeat > 0 && invoked >= Repeat)
            {
                stopped = true;
                break;
            }

            if (Repeat == 0)
            {
                stopped = true;
                break;
            }
        }
    }

    public void Pause() => paused = true;
    public void Resume() => paused = false;
    public void Stop() => stopped = true;
}

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }
    private readonly List<Timer> timers = new List<Timer>();
    private readonly List<Timer> timersToAdd = new List<Timer>();
    private readonly List<Timer> timersToRemove = new List<Timer>();

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        float unscaledDelta = Time.unscaledDeltaTime;

        if (timersToAdd.Count > 0)
        {
            timers.AddRange(timersToAdd);
            timersToAdd.Clear();
        }

        foreach (var t in timers)
        {
            float d = t.IgnoreTimeScale ? unscaledDelta : delta;
            t.Update(d);
            if (t.IsStopped)
                timersToRemove.Add(t);
        }

        if (timersToRemove.Count > 0)
        {
            foreach (var t in timersToRemove)
                timers.Remove(t);
            timersToRemove.Clear();
        }
    }
    
    public Timer CreateTimer(string timerName, float duration, Action<float> callback, int repeat = 1,
        bool ignoreTimeScale = false)
    {
        StopTimer(timerName);

        Timer t = new Timer(timerName, duration, repeat, ignoreTimeScale, callback);
        timersToAdd.Add(t);
        return t;
    }

    public void StopTimer(string timerName)
    {
        foreach (var t in timers)
        {
            if (t.Name == timerName)
                t.Stop();
        }

        foreach (var t in timersToAdd)
        {
            if (t.Name == timerName)
                t.Stop();
        }
    }

    public void PauseTimer(string timerName)
    {
        foreach (var t in timers)
        {
            if (t.Name == timerName)
                t.Pause();
        }

        foreach (var t in timersToAdd)
        {
            if (t.Name == timerName)
                t.Pause();
        }
    }

    public void ResumeTimer(string timerName)
    {
        foreach (var t in timers)
        {
            if (t.Name == timerName)
                t.Resume();
        }

        foreach (var t in timersToAdd)
        {
            if (t.Name == timerName)
                t.Resume();
        }
    }

    public bool HasTimer(string timerName)
    {
        foreach (var t in timers)
        {
            if (t.Name == timerName && !t.IsStopped)
                return true;
        }

        foreach (var t in timersToAdd)
        {
            if (t.Name == timerName && !t.IsStopped)
                return true;
        }

        return false;
    }
}