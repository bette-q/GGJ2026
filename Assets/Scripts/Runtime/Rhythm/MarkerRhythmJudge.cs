using System.Collections.Generic;
using UnityEngine;

public sealed class MarkerRhythmJudge : BaseMono
{
    [SerializeField] private KeyCode maskKey0 = KeyCode.G;
    [SerializeField] private KeyCode maskKey1 = KeyCode.H;
    [SerializeField] private KeyCode maskKey2 = KeyCode.J;
    [SerializeField] private string beatMarkerName = "Beat";
    [SerializeField] private int maxCachedBeats = 16;

    private readonly List<int> _beatTimesMs = new List<int>(16);

    private void OnEnable()
    {
        FMODManager.MarkerHit += OnMarkerHit;
    }

    private void OnDisable()
    {
        FMODManager.MarkerHit -= OnMarkerHit;
    }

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

        if (_beatTimesMs.Count == 0)
        {
            Debug.LogWarning("Rhythm judge: no beat markers received yet.");
            return;
        }

        var nearestBeatTimeMs = GetNearestBeatTimeMs(positionMs);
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

    private void OnMarkerHit(string markerName, int positionMs)
    {
        if (markerName != beatMarkerName)
        {
            return;
        }

        if (_beatTimesMs.Count > 0 && positionMs < _beatTimesMs[_beatTimesMs.Count - 1])
        {
            _beatTimesMs.Clear();
        }

        _beatTimesMs.Add(positionMs);

        if (_beatTimesMs.Count > maxCachedBeats)
        {
            _beatTimesMs.RemoveAt(0);
        }
    }

    private int GetNearestBeatTimeMs(int positionMs)
    {
        var nearestBeatTimeMs = _beatTimesMs[0];
        var bestDiff = Mathf.Abs(positionMs - nearestBeatTimeMs);

        for (var i = 1; i < _beatTimesMs.Count; i++)
        {
            var candidate = _beatTimesMs[i];
            var diff = Mathf.Abs(positionMs - candidate);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                nearestBeatTimeMs = candidate;
            }
        }

        if (_beatTimesMs.Count >= 2)
        {
            var last = _beatTimesMs[_beatTimesMs.Count - 1];
            var prev = _beatTimesMs[_beatTimesMs.Count - 2];
            var interval = last - prev;
            if (interval > 0)
            {
                var predictedNext = last + interval;
                var predictedDiff = Mathf.Abs(positionMs - predictedNext);
                if (predictedDiff < bestDiff)
                {
                    nearestBeatTimeMs = predictedNext;
                }
            }
        }

        return nearestBeatTimeMs;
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
