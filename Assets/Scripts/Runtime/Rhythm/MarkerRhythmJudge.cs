using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MarkerRhythmJudge : BaseMono
{
    [SerializeField] private string beatMarkerName = "Beat";
    [SerializeField] private int maxCachedBeats = 16;

    private struct BeatRecord
    {
        public int TimeMs;
        public bool Resolved;
    }

    private readonly List<BeatRecord> _beats = new List<BeatRecord>(16);
    private int _pendingEarlyHitTimeMs = -1;
    private InputSystem_Actions _inputActions;

    private void OnEnable()
    {
        if (_inputActions == null)
        {
            _inputActions = new InputSystem_Actions();
        }

        _inputActions.P1.Enable();
        FMODManager.MarkerHit += OnMarkerHit;
    }

    private void OnDisable()
    {
        if (_inputActions != null)
        {
            _inputActions.P1.Disable();
        }

        FMODManager.MarkerHit -= OnMarkerHit;
    }

    private void Update()
    {
        if (FMODManager.Instance == null || !FMODManager.Instance.TryGetTimelinePositionMs(out var positionMs))
        {
            Debug.LogWarning("Rhythm judge: FMOD conductor not ready.");
            return;
        }

        ProcessAutoMisses(positionMs);

        var pressedMaskIndex = GetPressedMaskIndex();
        if (pressedMaskIndex < 0)
        {
            return;
        }

        if (_beats.Count == 0)
        {
            Debug.LogWarning("Rhythm judge: no beat markers received yet.");
            return;
        }

        var nearestBeatIndex = GetNearestBeatIndex(positionMs, out var nearestBeatTimeMs);
        if (nearestBeatIndex < 0)
        {
            return;
        }
        
        if (nearestBeatIndex < _beats.Count && _beats[nearestBeatIndex].Resolved)
        {
            Debug.Log($"IGNORED (beat {nearestBeatTimeMs}ms already resolved)");
            return;
        }

        var diffMs = Mathf.Abs(positionMs - nearestBeatTimeMs);
        //Debug.Log($"Rhythm judge: input {positionMs}ms vs beat {nearestBeatTimeMs}ms (diff {diffMs:0.0}ms)");
        if (nearestBeatIndex < _beats.Count)
        {
            ResolveBeat(nearestBeatIndex);
        }
        else
        {
            _pendingEarlyHitTimeMs = positionMs;
        }

        var isMaskMatch = pressedMaskIndex == GameManager.Instance.CurrentNpcMaskIndex;

        if (!isMaskMatch)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Miss);
            Debug.Log($"MISS (mask mismatch, pressed {pressedMaskIndex}, beat {nearestBeatTimeMs}ms)");
        }
        else if (diffMs <= _gameSetting.perfectWindowMs)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Perfect);
            Debug.Log($"PERFECT ({positionMs:0.0}ms, beat {nearestBeatTimeMs}ms, diff {diffMs:0.0}ms)");
        }
        else if (diffMs <= _gameSetting.goodWindowMs)
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Good);
            Debug.Log($"GOOD ({positionMs:0.0}ms, beat {nearestBeatTimeMs}ms, diff {diffMs:0.0}ms)");
        }
        else
        {
            TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Miss);
            Debug.Log($"MISS ({positionMs:0.0}ms, beat {nearestBeatTimeMs}ms, diff {diffMs:0.0}ms)");
        }
    }

    private void OnMarkerHit(string markerName, int positionMs)
    {
        if (markerName != beatMarkerName)
        {
            return;
        }

        if (_beats.Count > 0 && positionMs < _beats[_beats.Count - 1].TimeMs)
        {
            _beats.Clear();
        }

        var record = new BeatRecord { TimeMs = positionMs, Resolved = false };

        if (_pendingEarlyHitTimeMs >= 0)
        {
            var diffMs = Mathf.Abs(_pendingEarlyHitTimeMs - positionMs);
            if (diffMs <= _gameSetting.goodWindowMs)
            {
                record.Resolved = true;
                _pendingEarlyHitTimeMs = -1;
            }
        }

        _beats.Add(record);

        if (_beats.Count > maxCachedBeats)
        {
            _beats.RemoveAt(0);
        }
    }

    private int GetNearestBeatIndex(int positionMs, out int nearestBeatTimeMs)
    {
        nearestBeatTimeMs = 0;
        if (_beats.Count == 0)
        {
            return -1;
        }

        var nearestIndex = 0;
        nearestBeatTimeMs = _beats[0].TimeMs;
        var bestDiff = Mathf.Abs(positionMs - nearestBeatTimeMs);

        for (var i = 1; i < _beats.Count; i++)
        {
            var candidate = _beats[i].TimeMs;
            var diff = Mathf.Abs(positionMs - candidate);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                nearestBeatTimeMs = candidate;
                nearestIndex = i;
            }
        }

        if (_beats.Count >= 2)
        {
            var last = _beats[_beats.Count - 1].TimeMs;
            var prev = _beats[_beats.Count - 2].TimeMs;
            var interval = last - prev;
            if (interval > 0)
            {
                var predictedNext = last + interval;
                var predictedDiff = Mathf.Abs(positionMs - predictedNext);
                if (predictedDiff < bestDiff)
                {
                    nearestBeatTimeMs = predictedNext;
                    nearestIndex = _beats.Count;
                }
            }
        }

        return nearestIndex;
    }

    private int GetPressedMaskIndex()
    {
        if (_inputActions != null && _inputActions.P1.MaskSwitch1.WasPressedThisFrame())
        {
            return 0;
        }

        if (_inputActions != null && _inputActions.P1.MaskSwitch2.WasPressedThisFrame())
        {
            return 1;
        }

        if (_inputActions != null && _inputActions.P1.MaskSwitch3.WasPressedThisFrame())
        {
            return 2;
        }

        return -1;
    }

    private void ProcessAutoMisses(int positionMs)
    {
        for (var i = 0; i < _beats.Count; i++)
        {
            if (_beats[i].Resolved)
            {
                continue;
            }

            var missDeadline = _beats[i].TimeMs + _gameSetting.goodWindowMs;
            if (positionMs > missDeadline)
            {
                ResolveBeat(i);
                TriggerEvent(EventKey.MaskMatchType, MaskMatchType.Miss);
                //Debug.Log($"AUTO MISS ({_beats[i].TimeMs}ms)");
            }
        }
    }

    private void ResolveBeat(int beatIndex)
    {
        if (beatIndex < 0 || beatIndex >= _beats.Count)
        {
            _pendingEarlyHitTimeMs = -1;
            return;
        }

        var record = _beats[beatIndex];
        record.Resolved = true;
        _beats[beatIndex] = record;
    }
}
