using UnityEngine;

public sealed class BPMRhythmJudge : BaseMono
{
    [SerializeField] private KeyCode maskKey0 = KeyCode.G;
    [SerializeField] private KeyCode maskKey1 = KeyCode.H;
    [SerializeField] private KeyCode maskKey2 = KeyCode.J;

    private void Update()
    {
        var pressedMaskIndex = GetPressedMaskIndex();
        if (pressedMaskIndex < 0)
        {
            return;
        }

        if (FMODManager.Instance == null || !FMODManager.Instance.TryGetTimelinePositionMs(out var positionMs))
        {
            Debug.LogWarning("Rhythm judge: FMOD conductor not ready.");
            return;
        }

        var beatIntervalMs = 60000f / Mathf.Max(1f, _gameSetting.bpm);
        var nearestBeatIndex = Mathf.RoundToInt(positionMs / beatIntervalMs);
        var nearestBeatTimeMs = nearestBeatIndex * beatIntervalMs;
        var diffMs = Mathf.Abs(positionMs - nearestBeatTimeMs);

        var isMaskMatch = pressedMaskIndex == GameManager.Instance.CurrentNpcMaskIndex;

        if (!isMaskMatch)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Miss);
            Debug.Log($"MISS (mask mismatch, pressed {pressedMaskIndex})");
        }
        else if (diffMs <= _gameSetting.perfectWindowMs)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Perfect);
            Debug.Log($"PERFECT ({positionMs:0.0}ms)");
        }
        else if (diffMs <= _gameSetting.goodWindowMs)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Good);
            Debug.Log($"GOOD ({positionMs:0.0}ms)");
        }
        else
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Miss);
            Debug.Log($"MISS ({positionMs:0.0}ms)");
        }
    }

    private int GetPressedMaskIndex()
    {
        if (Input.GetKeyDown(maskKey0))
        {
            return 0;
        }

        if (Input.GetKeyDown(maskKey1))
        {
            return 1;
        }

        if (Input.GetKeyDown(maskKey2))
        {
            return 2;
        }

        return -1;
    }
}