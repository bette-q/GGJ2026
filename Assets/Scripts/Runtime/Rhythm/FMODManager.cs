using System;
using System.Runtime.InteropServices;
using UnityEngine;
using FMOD;
using FMOD.Studio;
using FMODUnity;

public sealed class FMODManager : MonoBehaviour
{
    [SerializeField] private string eventPath = "event:/MX/Music";
    [SerializeField] private int startStage = 0;
    [SerializeField] private int startTimeMs = 0;

    public static event Action<string, int> MarkerHit;
    public static FMODManager Instance { get; private set; }

    private EventInstance _instance;
    private GCHandle _thisHandle;
    private bool _isStarted;
    private bool _isShuttingDown;

    private static readonly EVENT_CALLBACK MarkerCallback = OnMarkerCallback;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartInstance();
    }

    private void StartInstance()
    {
        if (_isStarted)
        {
            return;
        }

        _isShuttingDown = false;
        _instance = RuntimeManager.CreateInstance(eventPath);
        _thisHandle = GCHandle.Alloc(this);
        _instance.setUserData(GCHandle.ToIntPtr(_thisHandle));
        _instance.setCallback(MarkerCallback, EVENT_CALLBACK_TYPE.TIMELINE_MARKER);
        _instance.setParameterByName("Stage", startStage);
#if UNITY_EDITOR
        if (startTimeMs > 0)
        {
            _instance.setTimelinePosition(startTimeMs);
        }
#endif
        _instance.start();
        _isStarted = true;
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        ShutdownInstance();
    }

    private void OnDestroy()
    {
        ShutdownInstance();
    }

    private void ShutdownInstance()
    {
        if (!_isStarted)
        {
            return;
        }

        _isShuttingDown = true;
        _instance.setCallback(null, EVENT_CALLBACK_TYPE.TIMELINE_MARKER);
        _instance.setUserData(IntPtr.Zero);
        _instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        _instance.release();
        _instance.clearHandle();

        if (_thisHandle.IsAllocated)
        {
            _thisHandle.Free();
        }

        _isStarted = false;
    }

    private void HandleMarker(string markerName, int positionMs)
    {
        MarkerHit?.Invoke(markerName, positionMs);
    }

    public bool TryGetTimelinePositionMs(out int positionMs)
    {
        positionMs = 0;
        if (!_isStarted)
        {
            return false;
        }

        var result = _instance.getTimelinePosition(out positionMs);
        return result == FMOD.RESULT.OK;
    }

    public void TransitionToIntro()
    {
        SetStage(0);
    }

    public void TransitionToMainMx()
    {
        SetStage(1);
    }

    private void SetStage(int stageValue)
    {
        if (!_isStarted)
        {
            return;
        }

        _instance.setParameterByName("Stage", stageValue);
    }

    [AOT.MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
    private static RESULT OnMarkerCallback(EVENT_CALLBACK_TYPE type, IntPtr eventInstance, IntPtr parameters)
    {
        if (type != EVENT_CALLBACK_TYPE.TIMELINE_MARKER)
        {
            return RESULT.OK;
        }

        var props = Marshal.PtrToStructure<TIMELINE_MARKER_PROPERTIES>(parameters);
        var markerName = props.name;
        var positionMs = props.position;

        var instance = new EventInstance(eventInstance);
        instance.getUserData(out var userDataPtr);

        if (userDataPtr == IntPtr.Zero)
        {
            return RESULT.OK;
        }

        try
        {
            var handle = GCHandle.FromIntPtr(userDataPtr);
            if (handle.Target is FMODManager conductor && !conductor._isShuttingDown)
            {
                conductor.HandleMarker(markerName, positionMs);
            }
        }
        catch (ArgumentException)
        {
            return RESULT.OK;
        }

        return RESULT.OK;
    }
}
