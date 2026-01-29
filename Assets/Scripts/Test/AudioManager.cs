using UnityEngine;
using FMODUnity;       // For EventReference, RuntimeManager
using FMOD.Studio;     // For EventInstance, EVENT_CALLBACK
using System;          // For IntPtr, Action
using System.Runtime.InteropServices; // For Marshal

public class AudioManager : MonoBehaviour
{
    // Singleton for easy access from other scripts
    public static AudioManager Instance { get; private set; }

    [Header("FMOD Settings")]
    public EventReference musicEvent; 
    private EventInstance musicInstance;

    private bool markerDetected = false;
    private string lastMarkerName = "";

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }

    void Start()
    {
        // 1. Create the instance
        musicInstance = RuntimeManager.CreateInstance(musicEvent);

        // 2. Assign the Callback
        musicInstance.setCallback(new EVENT_CALLBACK(OnMarkerEvent), EVENT_CALLBACK_TYPE.TIMELINE_MARKER);

        // 3. Start the music
        musicInstance.start();
        Debug.Log("Test Started: Playing Music...");
    }

    void Update()
    {
        if (markerDetected)
        {
            markerDetected = false; // Reset flag
            Debug.Log($"[FMOD TEST] Received Marker: '{lastMarkerName}'");
        }
    }

    // 5. The FMOD Callback (Runs on Audio Thread - No Unity API allowed here!)
    [AOT.MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
    static FMOD.RESULT OnMarkerEvent(EVENT_CALLBACK_TYPE type, IntPtr instancePtr, IntPtr parameterPtr)
    {
        if (type == EVENT_CALLBACK_TYPE.TIMELINE_MARKER)
        {
            // Read the marker data
            var parameter = (TIMELINE_MARKER_PROPERTIES)Marshal.PtrToStructure(parameterPtr, typeof(TIMELINE_MARKER_PROPERTIES));

            if(Instance != null)
            {
                Instance.lastMarkerName = parameter.name;
                Instance.markerDetected = true;
            }
        }
        return FMOD.RESULT.OK;
    }

    // Clean up when scene changes
    void OnDestroy()
    {
        musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();
    }
}