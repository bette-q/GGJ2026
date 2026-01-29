using UnityEngine;

public sealed class BpmRhythmJudgeTest : MonoBehaviour
{
    [SerializeField] private FMODManager conductor;
    [SerializeField] private float bpm = 160f;
    [SerializeField] private float perfectWindowMs = 80f;
    [SerializeField] private float goodWindowMs = 160f;
    [SerializeField] private KeyCode judgeKey = KeyCode.Space;

    private void Update()
    {
        if (!Input.GetKeyDown(judgeKey))
        {
            return;
        }

        if (conductor == null || !conductor.TryGetTimelinePositionMs(out var positionMs))
        {
            Debug.LogWarning("Rhythm judge: FMOD conductor not ready.");
            return;
        }

        var beatIntervalMs = 60000f / Mathf.Max(1f, bpm);
        var nearestBeatIndex = Mathf.RoundToInt(positionMs / beatIntervalMs);
        var nearestBeatTimeMs = nearestBeatIndex * beatIntervalMs;
        var diffMs = Mathf.Abs(positionMs - nearestBeatTimeMs);

        if (diffMs <= perfectWindowMs)
        {
            Debug.Log($"PERFECT ({positionMs:0.0}ms)");
        }
        else if (diffMs <= goodWindowMs)
        {
            Debug.Log($"GOOD ({positionMs:0.0}ms)");
        }
        else
        {
            Debug.Log($"MISS ({positionMs:0.0}ms)");
        }
    }
}
